using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections.Generic;

public class InventorySlotDragHandler : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    private InventorySlot slot;

    void Awake()
    {
        slot = GetComponent<InventorySlot>();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        DragAndDropController.Instance.BeginDrag(slot);
    }

    public void OnDrag(PointerEventData eventData)
    {
        DragAndDropController.Instance.Drag(eventData.position);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        var results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(eventData, results);

        InventorySlot targetSlot = null;

        foreach (var result in results)
        {
            targetSlot = result.gameObject.GetComponent<InventorySlot>();
            if (targetSlot != null)
                break;
        }

        DragAndDropController.Instance.EndDrag(targetSlot);
    }
}