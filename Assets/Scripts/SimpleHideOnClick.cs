using UnityEngine;
using UnityEngine.UI;

public class HideButtonOnClick : MonoBehaviour
{
    private void Start()
    {
        // Получаем кнопку и добавляем обработчик
        Button button = GetComponent<Button>();

        if (button != null)
        {
            button.onClick.AddListener(HideButton);
        }
        else
        {
            Debug.LogError("Требуется компонент Button!");
        }
    }

    private void HideButton()
    {
        // Просто скрываем кнопку
        gameObject.SetActive(false);
    }
}