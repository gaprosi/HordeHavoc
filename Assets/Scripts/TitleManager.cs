
using UnityEngine;

public class TitleManager : MonoBehaviour
{
    public GameObject titlePanel;

    private bool gameStarted = false;

    void Start()
    {
        titlePanel.SetActive(true);

        Time.timeScale = 0f;
    }

    void Update()
    {
        if (!gameStarted &&
            Input.GetKeyDown(KeyCode.Space))
        {
            StartGame();
        }
    }

    void StartGame()
    {
        gameStarted = true;

        titlePanel.SetActive(false);

        Time.timeScale = 1f;
    }
}
