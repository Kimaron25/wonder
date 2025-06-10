using UnityEngine;

[System.Serializable]
public class ItemData
{
    public Sprite Icon;
    public string Name;
    public int Price;

    // Конструктор для удобства
    public ItemData(Sprite icon, string name, int price)
    {
        Icon = icon;
        Name = name;
        Price = price;
    }
}