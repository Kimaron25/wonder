// MapManager.cs Ч скрипт на вашей карте, который спавнит/инициализирует игрока
using UnityEngine;

public class MapManager : MonoBehaviour
{
    [Tooltip("“рансформ вашего персонажа на карте")]
    public Transform playerTransform;

    void Start()
    {
        if (Player.Instance == null)
        {
            Debug.LogError("Player.instance ещЄ не проинициализирован!");
            return;
        }
        // 1) ѕолучаем ранее сохранЄнные координаты
        int x = Player.getXcoords();
        int y = Player.getYcoords();

        // 2) ѕеремещаем персонажа туда, сохран€€ Z
        var pos = playerTransform.position;
        playerTransform.position = new Vector3(x, y, pos.z);
    }
}
