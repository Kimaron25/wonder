using UnityEngine;
using UnityEngine.UI;

public class ButtonTogglePanels : MonoBehaviour
{
    [Header("Кнопки для скрытия")]
    public Button[] buttonsToHide; // Кнопки, которые нужно скрыть

    [Header("Панели для показа")]
    public GameObject[] ButtonsToShow; // Кнопки, которые нужно показать

    [Header("Настройки")]
    public bool hideButtonsOnStart = false; // Скрыть ли кнопки сразу при старте?
    public bool showPanelsOnStart = false; // Показать ли кнопки сразу при старте?

    private void Start()
    {
        // Назначаем обработчик нажатия на кнопку
        GetComponent<Button>().onClick.AddListener(OnClick);

        // Инициализация видимости
        SetButtonsVisible(!hideButtonsOnStart);
        SetPanelsVisible(showPanelsOnStart);
    }

    private void OnClick()
    {
        // Скрываем все указанные кнопки
        SetButtonsVisible(false);

        // Показываем все указанные панели
        SetPanelsVisible(true);
    }

    // Управление видимостью кнопок
    private void SetButtonsVisible(bool isVisible)
    {
        foreach (Button button in buttonsToHide)
        {
            if (button != null) // Не скрываем саму кнопку
            {
                button.gameObject.SetActive(isVisible);
            }
        }
    }

    // Управление видимостью панелей
    private void SetPanelsVisible(bool isVisible)
    {
        foreach (GameObject panel in ButtonsToShow)
        {
            if (panel != null)
            {
                panel.SetActive(isVisible);
            }
        }
    }
}