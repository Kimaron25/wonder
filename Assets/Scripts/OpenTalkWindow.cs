using UnityEngine;
using UnityEngine.UI;

public class OpenTalkWindowButton : MonoBehaviour
{
    [Header("Кнопки для скрытия")]
    public GameObject[] buttonsToHide;

    [Header("Панели для показа")]
    public GameObject[] panelsToShow;

    [Header("Окно диалога")]
    public GameObject talkWindow;

    [Header("Настройки начального состояния")]
    public bool hideButtonsOnStart = false;
    public bool showPanelsOnStart = false;
    public bool showTalkWindowOnStart = false;

    private void Start()
    {
        // Применяем начальное состояние
        SetObjectsVisible(buttonsToHide, !hideButtonsOnStart);
        SetObjectsVisible(panelsToShow, showPanelsOnStart);

        if (talkWindow != null)
            talkWindow.SetActive(showTalkWindowOnStart);

        // Добавляем обработчик кнопки
        GetComponent<Button>().onClick.AddListener(OnClick);
    }

    private void OnClick()
    {
        SetObjectsVisible(buttonsToHide, false);
        SetObjectsVisible(panelsToShow, true);

        if (talkWindow != null)
        {
            Debug.Log("Showing TalkWindow");
            talkWindow.SetActive(true);
        }
    }

    private void SetObjectsVisible(GameObject[] objects, bool visible)
    {
        foreach (var obj in objects)
        {
            if (obj != null)
                obj.SetActive(visible);
        }
    }
}
