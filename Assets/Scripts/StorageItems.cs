using UnityEngine;
using TMPro;

public class ItemManager_TMP : MonoBehaviour
{
    [SerializeField] private ItemUI_TMP itemUIPrefab;
    [SerializeField] private Transform itemsParent;

    void Start()
    {
        // Создаем тестовые данные
        Item[] items = new Item[]
        {
            new Item(Resources.Load<Sprite>("Icons/Apple"), "Яблоко", 50),
            new Item(Resources.Load<Sprite>("Icons/Sword"), "Стальной меч", 200)
        };

        // Создаем UI элементы
        foreach (Item item in items)
        {
            ItemUI_TMP itemUI = Instantiate(itemUIPrefab, itemsParent);
            itemUI.Setup(item);
        }
    }
}