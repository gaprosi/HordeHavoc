
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class SurvivalManager : MonoBehaviour
{
    public float survivalTime = 180f;

    public PlayerHealth playerHealth;
    public TMP_Text timerText;
    public GameObject victoryPanel;

    private float elapsedTime = 0f;

    private bool victory = false;
    private bool endlessMode = false;

    void Start()
    {
        victoryPanel.SetActive(false);
        UpdateTimer();
    }

    void Update()
    {
        if (playerHealth.health <= 0)
            return;

        if (victory)
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                ContinuePlaying();
            }
            else if (Input.GetKeyDown(KeyCode.R))
            {
                RestartGame();
            }

            return;
        }

        if (Time.timeScale == 0f)
            return;

        elapsedTime += Time.deltaTime;

        if (!endlessMode && elapsedTime >= survivalTime)
        {
            elapsedTime = survivalTime;
            WinGame();
        }

        UpdateTimer();
    }

    void UpdateTimer()
    {
        int seconds;

        if (endlessMode)
        {
            seconds = Mathf.FloorToInt(elapsedTime);
        }
        else
        {
            seconds = Mathf.CeilToInt(
                Mathf.Max(0, survivalTime - elapsedTime));
        }

        int minutes = seconds / 60;
        int remainingSeconds = seconds % 60;

        string time = minutes.ToString("00") + ":" +
            remainingSeconds.ToString("00");

        if (endlessMode)
        {
            timerText.text = "ENDLESS MODE\n" + time;
        }
        else
        {
            timerText.text = "Time Remaining\n" + time;
        }
    }

    void WinGame()
    {
        victory = true;

        victoryPanel.SetActive(true);

        Time.timeScale = 0f;
    }

    void ContinuePlaying()
    {
        victory = false;
        endlessMode = true;

        victoryPanel.SetActive(false);

        Time.timeScale = 1f;

        UpdateTimer();
    }

    void RestartGame()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name);
    }
}
