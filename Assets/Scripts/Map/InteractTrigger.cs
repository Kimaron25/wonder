using UnityEngine;
using UnityEngine.SceneManagement;

public class InteractTrigger2D : MonoBehaviour
{
    [Header("UI Prompt")]
    [Tooltip("GameObject с вашим окном УЌажмите EФ")]
    [SerializeField] private GameObject promptUI;

    [Header("Scene Loading")]
    [Tooltip("»м€ сцены, которую нужно загрузить")]
    [SerializeField] private string sceneName;

    [Tooltip("“рансформ вашего персонажа на карте")]
    public Transform playerTransform;

    private bool playerInRange = false;

    void Awake()
    {
        if (promptUI != null)
            promptUI.SetActive(false);
        else
            Debug.LogWarning("InteractTrigger2D: promptUI не назначен!", this);
    }

    void Update()
    {
        // ≈сли игрок в зоне и нажал E Ч грузим сцену
        if (playerInRange && Input.GetKeyDown(KeyCode.E))
        {
            if (!string.IsNullOrEmpty(sceneName))
            {
                Player.setXcoords(Mathf.RoundToInt(playerTransform.position.x));
                Player.setYcoords(Mathf.RoundToInt(playerTransform.position.y));
                SceneManager.LoadScene(sceneName);
            }
            else
                Debug.LogError("InteractTrigger2D: не задано им€ сцены дл€ загрузки!", this);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            if (promptUI != null)
                promptUI.SetActive(true);
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            if (promptUI != null)
                promptUI.SetActive(false);
        }
    }
}
