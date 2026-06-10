using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;


public class GameManager : MonoBehaviour
{
    public GameObject losePanel;
    public GameObject victoryPanel;
    private PlayerControls controls;
    void Awake()
    {
        controls = new PlayerControls();
    }
    void Start()
    {
        losePanel.SetActive(false);
        victoryPanel.SetActive(false);

        Time.timeScale = 1f;
    }

    public void LoseGame()
    {
        losePanel.SetActive(true);
        Cursor.lockState = CursorLockMode.Confined;
        Cursor.visible = true;
        controls.Player.Disable();

        Time.timeScale = 0f;
    }

    public void WinGame()
    {
        victoryPanel.SetActive(true);
        Cursor.lockState = CursorLockMode.Confined;
        Cursor.visible = true;
        controls.Player.Disable();
        Time.timeScale = 0f;
    }

    public void Replay()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void MainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}