using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public GameObject gameoverCanvas;
    private bool isGameover = false;

    private void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
        Time.timeScale = 1f;
    }
    private void OnEnable()
    {
        Debug.Log("GameManager Enabled");
    }

    public void GameOver()
    {
        if (isGameover) return;
        isGameover = true;
        if(Score.instance != null)
        {
            Score.instance.UpdateHighScore();
        }
        
        gameoverCanvas.SetActive(true);
        Time.timeScale = 0f;
    }
    public void RestartGame()
    {
        Debug.Log("Restart Button Pressed");
        Time.timeScale = 0f;
        
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
