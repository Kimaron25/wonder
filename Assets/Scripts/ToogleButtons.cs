using UnityEngine;
using UnityEngine.UI;

public class ButtonTogglePanels : MonoBehaviour
{
    [Header("Кнопки для скрытия")]
    public Button[] buttonsToHide;

    [Header("Панели для показа")]
    public GameObject[] panelsToShow;

    [Header("Изображения для управления")]
    public GameObject[] imagesToToggle;

    [Header("Настройки")]
    public bool hideButtonsOnStart = false;
    public bool showPanelsOnStart = false;
    public bool showImagesOnStart = false;

    private void Start()
    {
        // Назначаем обработчик нажатия на эту кнопку
        GetComponent<Button>().onClick.AddListener(OnClick);

        // Начальная инициализация
        SetObjectsVisible(buttonsToHide, !hideButtonsOnStart);
        SetObjectsVisible(panelsToShow, showPanelsOnStart);
        SetObjectsVisible(imagesToToggle, showImagesOnStart);
    }

    private void OnClick()
    {
        // Скрыть кнопки
        SetObjectsVisible(buttonsToHide, false);

        // Показать панели
        SetObjectsVisible(panelsToShow, true);

        // Показать изображения
        SetObjectsVisible(imagesToToggle, true);


    }

    // Универсальный метод управления видимостью
    private void SetObjectsVisible(Object[] objects, bool isVisible)
    {
        foreach (Object obj in objects)
        {
            GameObject target = null;

            if (obj is GameObject g)
            {
                target = g;
            }
            else if (obj is Component comp)
            {
                target = comp.gameObject;
            }

            if (target != null)
            {
                if (isVisible)
                {
                    BuyItemButton buyCheck = target.GetComponent<BuyItemButton>();
                    if (buyCheck != null && buyCheck.IsBought())
                        continue;
                }

                target.SetActive(isVisible);
            }
        }
    }

}
