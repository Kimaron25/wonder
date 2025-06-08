using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TalkLineButton : MonoBehaviour
{
    [Header("Текст для отображения")]
    [TextArea(2, 5)]
    public string dialogueText;

    [Header("Ссылка на TMP Text")]
    public TextMeshProUGUI dialogueTextField;

    private void Start()
    {
        GetComponent<Button>().onClick.AddListener(OnClick);
    }

    private void OnClick()
    {
        if (dialogueTextField != null)
        {
            dialogueTextField.text = dialogueText;
        }
        else
        {
            Debug.LogWarning("Text field is not assigned in TalkLineButton.");
        }
    }
}
