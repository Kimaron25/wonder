using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class NewGameplusMenuTMP : MonoBehaviour
{
    [Header("Основные элементы")]
    [SerializeField] private Button newGamePlusButton; // Основная кнопка New Game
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
        if (newGamePlusButton != null)
            newGamePlusButton.onClick.AddListener(ShowConfirmationPanel);

        if (yesButton != null)
            yesButton.onClick.AddListener(OnYesClicked);

        if (noButton != null)
            noButton.onClick.AddListener(OnNoClicked);

        // Устанавливаем текст сообщения
        if (messageText != null)
            messageText.text = "Начнем этот путь еще раз?";
    }

    private void ShowConfirmationPanel()
    {
        if (confirmationPanel != null)
            confirmationPanel.SetActive(true);
    }

    //Сюда пихать все, что требуется при нажатии New game plus
    private void OnYesClicked()
    {
        Debug.Log("Новая игра начата!");
        if (confirmationPanel != null)
            confirmationPanel.SetActive(false);

        CrossSave.Load();
        CurrentSave.Load();


        SceneManager.LoadScene(0);
    }

    private void OnNoClicked()
    {
        if (confirmationPanel != null)
            confirmationPanel.SetActive(false);
    }
}