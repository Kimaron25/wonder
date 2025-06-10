using UnityEngine;
using UnityEngine.UI;

public class BuyItemButton : MonoBehaviour
{
    private bool wasBought = false;

    private void Start()
    {
        GetComponent<Button>().onClick.AddListener(OnBuy);
    }

    private void OnBuy()
    {
        // Тут можно добавлять логику покупки
        wasBought = true;
        gameObject.SetActive(false);
    }

    public bool IsBought()
    {
        return wasBought;
    }
}
