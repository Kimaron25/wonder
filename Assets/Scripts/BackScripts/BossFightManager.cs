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

    [Header("End Fight Panels")]
    public GameObject victoryPanel;    // Панель победы
    public Button victoryButton;       // Кнопка продолжить
    public GameObject defeatPanel;     // Панель поражения
    public Button defeatButton;        // Кнопка выйти в меню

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

        // Выключаем End Fight панели
        victoryPanel.SetActive(false);
        defeatPanel.SetActive(false);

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

        if (!boss.isAlive || boss.countHp <= 0)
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
        StopAllCoroutines();         // Останавливаем все корутины боя
        DisableFightUI();
        victoryPanel.SetActive(true);
        victoryButton.onClick.RemoveAllListeners();
        victoryButton.onClick.AddListener(() =>
        {
            // Вернуться на карту
            SceneManager.LoadScene("map_scene");
        });
        Debug.Log("Игрок победил босса!");
    }

    private void TriggerDefeat()
    {
        StopAllCoroutines();
        DisableFightUI();
        defeatPanel.SetActive(true);
        defeatButton.onClick.RemoveAllListeners();
        defeatButton.onClick.AddListener(() =>
        {
            // Выйти в главное меню или карту
            SceneManager.LoadScene("StartMenuScene");
        });
        Debug.Log("Игрок проиграл.");
    }
    public void DisableFightUI()
    {
        // Отключаем все интерактивные элементы боя
        extrasButton.interactable = false;
        foreach (var btn in spellButtons)
            btn.interactable = false;
        // При необходимости — скрыть спрайты эффектов, босс-объект и т.п.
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
