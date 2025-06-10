using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ItemUI_TMP : MonoBehaviour
{
    [Header("UI Components")]
    [SerializeField] private Image iconImage;
    [SerializeField] private TMP_Text nameText;  // Изменили на TMP_Text
    [SerializeField] private TMP_Text priceText; // Изменили на TMP_Text

    public void Setup(ItemData item)
    {
        if (iconImage != null) iconImage.sprite = item.Icon;
        if (nameText != null) nameText.text = item.Name;
        if (priceText != null) priceText.text = item.Price.ToString();
    }
}