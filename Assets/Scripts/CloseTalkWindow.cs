using UnityEngine;
using UnityEngine.UI;

public class CloseTalkWindow : MonoBehaviour
{
    public GameObject[] buttonsToShow;
    public GameObject[] panelsToHide;
    public GameObject talkWindow;

    private void Start()
    {
        GetComponent<Button>().onClick.AddListener(OnClick);
    }

    private void OnClick()
    {
        foreach (var btn in buttonsToShow)
            if (btn != null) btn.SetActive(true);

        foreach (var pnl in panelsToHide)
            if (pnl != null) pnl.SetActive(false);

        if (talkWindow != null)
        {
            Debug.Log("Hiding TalkWindow");
            talkWindow.SetActive(false);
        }
    }
}
