using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using Unity.VisualScripting;

public class NewGameMenuTMP : MonoBehaviour
{
    [Header("Основные элементы")]
    [SerializeField] private Button newGameButton; // Основная кнопка New Game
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
        if (newGameButton != null)
            newGameButton.onClick.AddListener(ShowConfirmationPanel);

        if (yesButton != null)
            yesButton.onClick.AddListener(OnYesClicked);

        if (noButton != null)
            noButton.onClick.AddListener(OnNoClicked);

        // Устанавливаем текст сообщения
        if (messageText != null)
            messageText.text = "Если вы сбросите прогресс, то все ваши открытия в мире «wonder game» обнуляться. Все знания исчезнут. Хотите продолжить?";
    }

    private void ShowConfirmationPanel()
    {
        if (confirmationPanel != null)
            confirmationPanel.SetActive(true);
    }

    //Внутрь этого скрипта запихивать все, что требуется при зашрузке новой игры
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