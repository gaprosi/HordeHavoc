
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 100;
    public int health;

    public float damageCooldown = 0.5f;

    public Slider healthBar;
    public GameObject gameOverText;

    private float nextDamageTime;
    private bool dead = false;

    void Start()
    {
        Time.timeScale = 1f;

        health = maxHealth;

        healthBar.maxValue = maxHealth;
        healthBar.value = health;

        gameOverText.SetActive(false);
    }

    void Update()
    {
        if (dead && Input.GetKeyDown(KeyCode.R))
        {
            Time.timeScale = 1f;

            SceneManager.LoadScene(
                SceneManager.GetActiveScene().name);
        }
    }

    public void TakeDamage(int damage)
    {
        if (dead || Time.time < nextDamageTime)
            return;

        health -= damage;
        health = Mathf.Max(health, 0);

        healthBar.value = health;

        nextDamageTime = Time.time + damageCooldown;

        if (health <= 0)
        {
            GameOver();
        }
    }

    void GameOver()
    {
        dead = true;

        gameOverText.SetActive(true);

        GetComponent<Player>().enabled = false;

        Time.timeScale = 0f;
    }
}
