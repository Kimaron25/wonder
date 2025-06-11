using UnityEngine;
using TMPro; // Важно: используем TextMeshPro

public class PlayerHUD : MonoBehaviour
{
    [Header("Health")]
    public TMP_Text healthText;  // TMP вместо обычного Text

    [Header("Mana")]
    public TMP_Text manaText;

    [Header("Keys")]
    public TMP_Text keysText;

    [Header("Money")]
    public TMP_Text moneyText;

    private void Start()
    {
        // Подписываемся на события игрока
        Player.Instance.OnHpChanged += UpdateHealth;
        Player.Instance.OnManaChanged += UpdateMana;
        Player.Instance.OnKeysChanged += UpdateKeys;
        Player.Instance.OnMoneyChanged += UpdateMoney;

        // Обновляем UI начальными значениями
        UpdateHealth(Player.getCurrentHp());
        UpdateMana(Player.getMana());
        UpdateKeys(Player.getCountKey());
        UpdateMoney(Player.getMoney());
    }

    private void OnDestroy()
    {
        // Отписываемся при уничтожении объекта
        if (Player.Instance != null)
        {
            Player.Instance.OnHpChanged -= UpdateHealth;
            Player.Instance.OnManaChanged -= UpdateMana;
            Player.Instance.OnKeysChanged -= UpdateKeys;
            Player.Instance.OnMoneyChanged -= UpdateMoney;
        }
    }

    private void UpdateHealth(int value)
    {
        if (healthText != null)
            healthText.text = $" {value}/{Player.getMaxHp()}";
    }

    private void UpdateMana(int value)
    {
        if (manaText != null)
            manaText.text = $" {value}";
    }

    private void UpdateKeys(int value)
    {
        if (keysText != null)
            keysText.text = $" {value}";
    }

    private void UpdateMoney(int value)
    {
        if (moneyText != null)
            moneyText.text = $" {value}";
    }
}