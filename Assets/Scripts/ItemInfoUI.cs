using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ItemInfoUI : MonoBehaviour
{
    public GameObject panel;
    public TextMeshProUGUI nameText;
    public Image iconImage;
    public TextMeshProUGUI descriptionText;

    public static ItemInfoUI Instance;

    private void Awake()
    {
        Instance = this;
        panel.SetActive(false);
    }

    public void ShowItemInfo(Item item)
    {
        if (item == null)
        {
            panel.SetActive(false);
            return;
        }

        nameText.text = item.itemName;
        iconImage.sprite = item.icon;
        descriptionText.text = item.description;

        panel.SetActive(true);
    }
}
