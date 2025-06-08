using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerSettingsApplier : MonoBehaviour
{
    [Header("Input Fields")]
    public TMP_InputField hpInputField;
    public TMP_InputField maxHpInputField;
    public TMP_InputField manaInputField;
    public TMP_InputField moneyInputField;
    // Добавьте остальные поля по аналогии

    [Header("Apply Button")]
    public Button applyButton;


    private void Start()
    {
        // Подписываемся на нажатие кнопки
        applyButton.onClick.AddListener(ApplySettings);

        // Опционально: устанавливаем текущие значения игрока в поля ввода
        LoadCurrentValues();
    }

    private void LoadCurrentValues()
    {
        hpInputField.text = Player.instance.getCurrentHp().ToString();
        maxHpInputField.text = Player.instance.getMaxHp().ToString();
        manaInputField.text = Player.instance.getMana().ToString();
        moneyInputField.text = Player.instance.getMoney().ToString();
    }

    public void ApplySettings()
    {
        // Применяем значения из InputField к Player
        if (int.TryParse(hpInputField.text, out int hp))
            Player.instance.setCurrentHp(hp);

        if (int.TryParse(maxHpInputField.text, out int maxHp))
            Player.instance.setMaxHp(maxHp);

        if (int.TryParse(manaInputField.text, out int mana))
            Player.instance.setMana(mana);

        if (int.TryParse(moneyInputField.text, out int money))
            Player.instance.setMoney(money);

        Debug.Log("Player settings applied!");

        // Выводим обновленные значения для проверки
        Debug.Log($"New values - HP: {Player.instance.getCurrentHp()}, " +
                 $"Mana: {Player.instance.getMana()}, " +
                 $"Money: {Player.instance.getMoney()}");
    }
}