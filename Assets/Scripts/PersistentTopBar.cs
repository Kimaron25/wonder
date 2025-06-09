using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PersistentTopBar : MonoBehaviour
{
    public static PersistentTopBar Instance { get; private set; }

    [Header("HP Settings")]
    [Tooltip("Текущее HP (изменяется ползунком)")]
    [Range(0, 100)]
    [SerializeField] private int currentHp = 100;
    private const int maxHp = 100;

    [Header("Mana Settings")]
    [Tooltip("Значение маны (вводить вручную)")]
    [SerializeField] private int manaValue = 50;

    [Header("UI References")]
    [Tooltip("Полоска HP с Fill Method = Horizontal")]
    [SerializeField] private Image hpBarImage;
    [Tooltip("Текст, показывающий HP в формате current/max")]
    [SerializeField] private TMP_Text hpBarText;
    [Tooltip("Текст для отображения маны")]
    [SerializeField] private TMP_Text manaText;

    void Awake()
    {
        // Singleton + DontDestroyOnLoad
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        UpdateUI();
    }

    void OnValidate()
    {
        // При изменениях в Inspector сразу апдейтим UI
        UpdateUI();
    }

    /// <summary>
    /// В рантайме можно менять HP из кода
    /// </summary>
    public void SetCurrentHp(int hp)
    {
        currentHp = Mathf.Clamp(hp, 0, maxHp);
        UpdateUI();
    }

    /// <summary>
    /// В рантайме можно менять ману из кода
    /// </summary>
    public void SetMana(int m)
    {
        manaValue = Mathf.Max(0, m);
        UpdateUI();
    }

    private void UpdateUI()
    {
        if (hpBarImage != null)
            hpBarImage.fillAmount = (float)currentHp / maxHp;

        if (hpBarText != null)
            hpBarText.text = $"{currentHp}/{maxHp}";

        if (manaText != null)
            manaText.text = manaValue.ToString();
    }
}
