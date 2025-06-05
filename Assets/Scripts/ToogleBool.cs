using UnityEngine;

public class ToggleBool : MonoBehaviour
{
    private bool myBool = false; // Начальное значение

    public void ToggleValue()
    {
        myBool = !myBool; // Инвертируем значение
        Debug.Log("Значение переменной: " + myBool);
    }
}