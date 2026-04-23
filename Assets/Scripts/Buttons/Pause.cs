using UnityEngine;

public class Pause : MonoBehaviour
{
    [SerializeField] private GameObject pauseMenu;
    [SerializeField] private GameManager manager;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && !manager.isGameOver)
        {
            PauseGame();
        }
    }

    public void PauseGame()
    {
        Time.timeScale = 0f;
        pauseMenu.SetActive(true);
    }

    void OnApplicationPause(bool paused)
    {
        if (paused && !manager.isGameOver)
        {
            PauseGame();
        }
    }
}
