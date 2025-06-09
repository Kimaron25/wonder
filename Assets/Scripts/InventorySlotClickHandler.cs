using UnityEngine;
using UnityEngine.EventSystems;

public class InventorySlotClickHandler : MonoBehaviour, IPointerClickHandler
{
    private InventorySlot slot;

    private void Awake()
    {
        slot = GetComponent<InventorySlot>();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        // œ Ã
        if (eventData.button == PointerEventData.InputButton.Right)
        {
            if (slot.HasItem())
                ItemInfoUI.Instance.ShowItemInfo(slot.item);
        }
    }
}
