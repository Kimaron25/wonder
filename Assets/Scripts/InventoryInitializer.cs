using UnityEngine;

public class InventoryInitializer : MonoBehaviour
{
    public InventorySlot[] slots;
    public Item[] items;

    void Start()
    {
        for (int i = 0; i < slots.Length && i < items.Length; i++)
        {
            slots[i].SetItem(items[i]);
        }
    }
}
