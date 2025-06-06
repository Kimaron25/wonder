using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PauseController : MonoBehaviour
{
    public GameObject pauseMenu;
    public TextMeshProUGUI pauseTextTMP;
    public Button myButton;
    public bool isPaused;

    private void Start()
    {
        pauseMenu.SetActive(false);
    }

    private void Awake()
    {
        // Если уже есть PauseManager, уничтожаем новый
        if (FindObjectsOfType<PauseController>().Length > 1)
        {
            Destroy(gameObject);
        }
        else
        {
            DontDestroyOnLoad(gameObject);
        }
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) || Input.GetButtonDown("PauseButton"))
        {
            if (SceneManager.GetActiveScene().buildIndex == 1)
            {
                pauseTextTMP.text = "Пауза";
            }
            else
            {
                pauseTextTMP.text = "Пауза";
            }
            if (isPaused)
            {
                Resumegame();
                BlockAllInputExceptPause();
            }
            else
            {
                Pausegame();
            }
        }
    }

    private void BlockAllInputExceptPause()
    {
        // Сбрасываем все введённые команды (кроме ESC, который уже обработан)
        Input.ResetInputAxes();

        // ЛКМ всё ещё будет работать для UI кнопок
        // (но не будет влиять на игровые объекты)
    }
    public void Pausegame()
    {
        pauseMenu.SetActive(true); 
        Time.timeScale = 0f;
        isPaused = true;
    }

    public void Resumegame()
    {
        pauseMenu.SetActive(false);
        Time.timeScale = 1f;
        isPaused = false;
    }

}