using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SaveAndQuitTMP : MonoBehaviour
{
    [Header("Основные элементы")]
    [SerializeField] private Button SaveAndQuitButton; // Основная кнопка New Game
    [SerializeField] private GameObject confirmationPanel; // Панель подтверждения

    [Header("Элементы панели")]
    [SerializeField] private TMP_Text messageText; // Текст сообщения
    [SerializeField] private Button yesButton; // Кнопка Да
    [SerializeField] private Button noButton; // Кнопка Нет

    void Start()
    {
        // Скрываем панель при старте
        if (confirmationPanel != null)
            confirmationPanel.SetActive(false);

        // Назначаем обработчики событий
        if (SaveAndQuitButton != null)
            SaveAndQuitButton.onClick.AddListener(ShowConfirmationPanel);

        if (yesButton != null)
            yesButton.onClick.AddListener(OnYesClicked);

        if (noButton != null)
            noButton.onClick.AddListener(OnNoClicked);

        // Устанавливаем текст сообщения
        if (messageText != null)
            messageText.text = "Вы хотите сохранить и выйти?";
    }

    private void ShowConfirmationPanel()
    {
        if (confirmationPanel != null)
            confirmationPanel.SetActive(true);
    }

    private void OnYesClicked()
    {
        Debug.Log("Новая игра начата!");
        if (confirmationPanel != null)
            confirmationPanel.SetActive(false);

        CurrentSave.Save(); // Сохраняем кросс-сохранение
        CrossSave.Save(); // Сохраняем кросс-сохранение

        Application.Quit();
        Debug.Log("Exit");
    }

    private void OnNoClicked()
    {
        if (confirmationPanel != null)
            confirmationPanel.SetActive(false);
    }
}