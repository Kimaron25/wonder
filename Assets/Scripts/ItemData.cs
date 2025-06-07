using UnityEngine;

[System.Serializable]
public class Item
{
    public Sprite Icon;
    public string Name;
    public int Price;

    // Конструктор для удобства
    public Item(Sprite icon, string name, int price)
    {
        Icon = icon;
        Name = name;
        Price = price;
    }
}