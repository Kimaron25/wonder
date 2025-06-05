using UnityEngine;
using TMPro; // Добавьте этот неймспейс!

public class InputHandler : MonoBehaviour
{
    [SerializeField] private TMP_InputField tmpInputField; // Используем TMP-версию

    public void OnButtonClick()
    {
        if (int.TryParse(tmpInputField.text, out int result))
        {
            Debug.Log($"Сохранено число: {result}");
        }
        else
        {
            Debug.LogError("Некорректный ввод! Введите целое число.");
        }
    }
}