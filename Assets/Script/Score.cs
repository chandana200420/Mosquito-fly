using UnityEngine;
using TMPro;
public class Score : MonoBehaviour
{
    public static Score instance;
    public TextMeshProUGUI CurrentScore;
    public TextMeshProUGUI HighScore;

    // numeric score fields
    public int currentScore = 0;
    public int highScore = 0;
    public int score
    {
        get { return currentScore; }
        set
        {
            currentScore = value;
            CurrentScore.text = currentScore.ToString();
            if (currentScore > highScore)
            {
                highScore = currentScore;
                HighScore.text = highScore.ToString();
                PlayerPrefs.SetInt("HighScore", highScore);
                PlayerPrefs.Save();
            }
        }
    }
    public void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else if (instance != this)
        {
            Destroy(gameObject);
            return;
        }
    }

    void Start()
    {

        //old user
        if (!PlayerPrefs.HasKey("IsOldUser"))
        {
            PlayerPrefs.SetInt("IsOldUser", 1);
            PlayerPrefs.SetInt("HighScore", 0);
            PlayerPrefs.Save();

            Debug.Log("NEW USER");
        }
        else
        {
            Debug.Log("OLD USER");
        }

        highScore = PlayerPrefs.GetInt("HighScore", 0);

        CurrentScore.text = currentScore.ToString();
        HighScore.text = highScore.ToString();
    }
    public void UpdateHighScore()
    {
        if (score > PlayerPrefs.GetInt("HighScore",0))
        {
            PlayerPrefs.SetInt("HighScore", score);
            PlayerPrefs.Save();
            highScore = score;
            HighScore.text =score.ToString();
        }
    }
    public void UpdateScore()
    {
        score++;
        CurrentScore.text = score.ToString(); 
        UpdateHighScore();
    }
}
