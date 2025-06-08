using UnityEngine;
using UnityEngine.UI;

public class DragAndDropController : MonoBehaviour
{
    public static DragAndDropController Instance;
    public Image dragImage;

    private InventorySlot sourceSlot;

    void Awake()
    {
        Instance = this;
        dragImage.enabled = false;
        dragImage.raycastTarget = false;
    }

    public void BeginDrag(InventorySlot slot)
    {
        if (!slot.HasItem()) return;

        sourceSlot = slot;
        dragImage.sprite = slot.item.icon;
        dragImage.enabled = true;
    }

    public void Drag(Vector2 position)
    {
        dragImage.transform.position = position;
    }

    public void EndDrag(InventorySlot targetSlot)
    {
        dragImage.enabled = false;

        if (targetSlot == null || targetSlot == sourceSlot) return;

        var tempItem = targetSlot.item;
        targetSlot.SetItem(sourceSlot.item);
        sourceSlot.SetItem(tempItem);
    }
}