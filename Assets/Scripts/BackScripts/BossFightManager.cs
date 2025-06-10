using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class BossFightManager : MonoBehaviour
{
    public static BossFightManager Instance; // Для доступа из других скриптов (если нужно)

    [Header("Босс и игрок")]
    public BossTemplate boss;
    public GameObject bossObject; // Для движения и анимации
    public Transform bossAttackPosition;
    public Transform bossOriginalPosition;

    [Header("UI и эффекты")]
    public Button extrasButton;
    public Button[] spellButtons;
    public GameObject[] playerAttackEffects; // Текстуры спеллов игрока
    public GameObject bossAttackEffect;

    [Header("Настройки")]
    public float bossMoveDuration = 1f;

    [Header("Confirm Dialog")]
    public GameObject confirmPanel;  // ваша панель с вопросом
    public Button yesButton;


    private bool isPlayerTurn = false;

    public int bossId = 1;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        bossOriginalPosition.position = bossObject.transform.position;

        confirmPanel.SetActive(true);
        yesButton.onClick.AddListener(OnConfirmYes);

        // Отцепляем эффект от босса, чтобы он не «прилипал»
        if (bossAttackEffect != null)
        {
            bossAttackEffect.transform.SetParent(null);
            bossAttackEffect.SetActive(false);
        }

    }

    private void OnConfirmYes()
    {
        // Скрываем панель
        confirmPanel.SetActive(false);

        // Инициализируем босса и запускаем его ход
        if (world.allBosses.TryGetValue(bossId, out boss))
        {
            boss.OnStartBossScript();
            StartCoroutine(BossTurn());
        }
        else
        {
            Debug.LogError($"Босс с ID {bossId} не найден!");
        }
    }

    public void StartFight()
    {
        boss.OnStartBossScript();
        StartCoroutine(BossTurn());
    }

    private IEnumerator BossTurn()
    {
        isPlayerTurn = false;

        // Подведение босса
        yield return MoveBoss(bossObject.transform.position, bossAttackPosition.position, bossMoveDuration);

        // Эффект атаки
        if (bossAttackEffect != null)
        {
            // Сохраняем Z босса
            float z = bossObject.transform.position.z;
            var effectPos = new Vector3(
                bossAttackPosition.position.x,
                bossAttackPosition.position.y,
                z
            );
            bossAttackEffect.transform.position = effectPos;

            if (bossAttackEffect == null)
            {
                Debug.LogError("bossAttackEffect == null! Ссылка не назначена в инспекторе.");
            }
            else
            {
                Debug.Log($"[DEBUG] effect.activeInHierarchy: {bossAttackEffect.activeInHierarchy}; parent: {bossAttackEffect.transform.parent?.name}; pos: {bossAttackEffect.transform.position}; layer: {bossAttackEffect.layer}");
                var sr = bossAttackEffect.GetComponent<SpriteRenderer>();
                if (sr != null)
                    Debug.Log($"[DEBUG] SpriteRenderer.sprite: {sr.sprite?.name}; orderInLayer: {sr.sortingOrder}; sortingLayer: {sr.sortingLayerName}");
                else if (bossAttackEffect.GetComponent<Image>() != null)
                    Debug.Log("[DEBUG] Это UI-Image, нужно ставить его в Canvas!");
            }

            bossAttackEffect.SetActive(true);
            yield return new WaitForSeconds(1f);
            bossAttackEffect.SetActive(false);
        }

        // Атака
        boss.Attack();

        // Проверка смерти игрока
        if (Player.getCurrentHp() <= 0)
        {
            TriggerDefeat();
            yield break;
        }

        // Возврат на позицию
        yield return MoveBoss(bossAttackPosition.position, bossOriginalPosition.position, bossMoveDuration);

        StartCoroutine(PlayerTurn());
    }

    private IEnumerator PlayerTurn()
    {
        isPlayerTurn = true;

        // Разблокировать кнопки с кд = 0 (здесь упростим)
        foreach (var btn in spellButtons)
            btn.interactable = true;

        extrasButton.interactable = true;

        yield return null; // Ожидаем действий игрока
    }

    public void OnPlayerSpellClick(int spellIndex)
    {
        if (!isPlayerTurn)
            return;

        // Блок кнопок
        foreach (var btn in spellButtons)
            btn.interactable = false;
        extrasButton.interactable = false;

        StartCoroutine(ExecutePlayerAttack(spellIndex));
    }

    private IEnumerator ExecutePlayerAttack(int index)
    {
        // Показать текстуру спелла
        if (playerAttackEffects.Length > index && playerAttackEffects[index] != null)
        {
            playerAttackEffects[index].SetActive(true);
            yield return new WaitForSeconds(1f);
            playerAttackEffects[index].SetActive(false);
        }

        // Наносим урон (в примере — 10)
        boss.TakeDamage(10);

        if (!boss.isAlive)
        {
            TriggerVictory();
            yield break;
        }

        // Ход переходит боссу
        StartCoroutine(BossTurn());
    }

    public void OnExtrasClick()
    {
        // Ничего не делаем — игрок может повторно использовать кнопку
    }

    private void TriggerVictory()
    {
        boss.OnPlayerVictory();
        Debug.Log("Игрок победил босса!");
        // Добавить скрипт выхода из боя, пассивки и т.д.
    }

    private void TriggerDefeat()
    {
        Debug.Log("Игрок проиграл.");
        // Добавить скрипт проигрыша (например, экран поражения)
    }

    private IEnumerator MoveBoss(Vector3 from, Vector3 to, float duration)
    {
        float elapsed = 0f;
        // Сохраняем исходное Z
        float z = from.z;
        Vector3 start = from;
        // Двигаемся только по X,Y, Z остаётся прежним
        Vector3 end = new Vector3(to.x, to.y, z);

        while (elapsed < duration)
        {
            bossObject.transform.position = Vector3.Lerp(start, end, elapsed / duration);
            elapsed += Time.deltaTime;
            yield return null;
        }
        bossObject.transform.position = end;
    }


}
