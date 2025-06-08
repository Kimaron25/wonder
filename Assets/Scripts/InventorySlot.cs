using UnityEngine;
using UnityEngine.UI;

public class InventorySlot : MonoBehaviour
{
    public Image itemImage;
    public Item item;

    public void SetItem(Item newItem)
    {
        item = newItem;
        itemImage.sprite = item?.icon;
        itemImage.enabled = item != null;
    }

    public void Clear()
    {
        item = null;
        itemImage.sprite = null;
        itemImage.enabled = false;
    }

    public bool HasItem() => item != null;
}