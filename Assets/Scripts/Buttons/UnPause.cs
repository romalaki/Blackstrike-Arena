using UnityEngine;

public class UnPause : MonoBehaviour
{
    [SerializeField] private GameObject PauseMenu;
    [SerializeField] private GameManager manager;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && !manager.isGameOver)
        {
            UnPauseGame();
        }
    }

    public void UnPauseGame()
    {
        Time.timeScale = 1f;
        PauseMenu.SetActive(false);
    }
}
