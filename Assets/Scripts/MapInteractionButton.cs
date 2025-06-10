using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MapInteraction : MonoBehaviour
{
    [Header("Player Reference")]
    [Tooltip("Transform персонажа на карте")]
    public Transform playerTransform;

    [Header("Boss Fight")]
    [Tooltip("Имя сцены с босс-файтом")]
    public string bossSceneName = "TradersMenu";

    [Header("UI")]
    [Tooltip("Кнопка на Canvas, текст на ней — TMP")]
    public Button bossButton;

    void Start()
    {
        // Подписываемся на UI-клик
        if (bossButton != null)
            bossButton.onClick.AddListener(OnEnterBossFight);
        else
            Debug.LogWarning("MapInteraction: не назначена bossButton!");
    }

    /// <summary>
    /// Универсальный метод: сохраняет координаты, грузит сцену.
    /// </summary>
    private void OnEnterBossFight()
    {
        if (playerTransform == null)
        {
            Debug.LogError("MapInteraction: не назначен playerTransform!");
            return;
        }

        // Сохраняем координаты в SO Player
        Player.setXcoords(Mathf.RoundToInt(playerTransform.position.x));
        Player.setYcoords(Mathf.RoundToInt(playerTransform.position.y));

        // Переходим в сцену боя
        SceneManager.LoadScene(bossSceneName);
    }

}
