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

    private string[] forbiddenScenes = { "StartMenuScene"}; // Сцены, где пауза запрещена

    private void Start()
    {
        pauseMenu.SetActive(false);
        SceneManager.sceneLoaded += OnSceneLoaded; // Подписываемся на событие загрузки сцены
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded; // Отписываемся при уничтожении
    }

    // Вызывается при загрузке новой сцены
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Если загрузилась запрещённая сцена — уничтожаем меню паузы
        if (IsForbiddenScene(scene.name))
        {
            Resumegame(); // Сбрасываем паузу
            Destroy(gameObject); // Уничтожаем объект
        }
    }

    // Проверяем, запрещена ли пауза в текущей сцене
    private bool IsForbiddenScene(string sceneName)
    {
        foreach (var forbiddenScene in forbiddenScenes)
        {
            if (sceneName == forbiddenScene) return true;
        }
        return false;
    }

    private void Awake()
    {
        // Если уже есть PauseController, уничтожаем новый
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
        // Если текущая сцена запрещена — игнорируем паузу
        if (IsForbiddenScene(SceneManager.GetActiveScene().name))
        {
            return;
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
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
        Input.ResetInputAxes();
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

    // Новый метод для кнопки "В главное меню"
    public void ReturnToMainMenu()
    {
        Resumegame(); // Сбрасываем паузу
        SceneManager.LoadScene("StartMenuScene"); // Загружаем главное меню
        // Объект PauseController уничтожится автоматически в OnSceneLoaded
    }
}