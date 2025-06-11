using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Unity.VisualScripting;

public class Health : MonoBehaviour
{
    public Image FillImage;
    public TextMeshProUGUI textMeshProUGUI;
    public TMP_InputField inputField;
    public Button applyButton;

    public float hp;

    private void Start()
    {
        if (applyButton != null)
        {
            applyButton.onClick.AddListener(OnApplyButtonClicked);
        }

        UpdateHp();
    }

    public void UpdateHp()
    {
        FillImage.fillAmount = world.allBosses[1].getHp() / 100;

        if (textMeshProUGUI != null)
        {
            int hepe = world.allBosses[1].getHp();
            textMeshProUGUI.text = $"{hepe:0} / 100";

        }
        
    }

    private void OnApplyButtonClicked()
    {
        if (inputField != null && float.TryParse(inputField.text, out float value))
        {
            hp = Mathf.Clamp(value, 0, 100);
            UpdateHp();
        }
    }
}