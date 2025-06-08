using UnityEngine;
using TMPro; // �������� ���� ���������!

public class InputHandler : MonoBehaviour
{
    [SerializeField] private TMP_InputField tmpInputField; // ���������� TMP-������

    public void OnButtonClick()
    {
        if (int.TryParse(tmpInputField.text, out int result))
        {
            Debug.Log($"��������� �����: {result}");
        }
        else
        {
            Debug.LogError("������������ ����! ������� ����� �����.");
        }
    }
}