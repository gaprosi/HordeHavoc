
using UnityEngine;
using TMPro;

public class UpgradeManager : MonoBehaviour
{
    public Player player;
    public PlayerHealth playerHealth;

    public TMP_Text xpText;
    public GameObject upgradePanel;

    public int level = 1;
    public int xp = 0;
    public int xpNeeded = 5;

    private bool choosingUpgrade = false;

    void Start()
    {
        upgradePanel.SetActive(false);
        UpdateText();
    }

    void Update()
    {
        if (playerHealth.health <= 0)
        {
            upgradePanel.SetActive(false);
            return;
        }

        if (choosingUpgrade)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1))
                SelectUpgrade(1);

            else if (Input.GetKeyDown(KeyCode.Alpha2))
                SelectUpgrade(2);

            else if (Input.GetKeyDown(KeyCode.Alpha3))
                SelectUpgrade(3);

            else if (Input.GetKeyDown(KeyCode.Alpha4))
                SelectUpgrade(4);
        }
    }

    public void AddXP(int amount)
    {
        if (playerHealth.health <= 0)
            return;

        xp += amount;

        CheckLevelUp();
        UpdateText();
    }

    void CheckLevelUp()
    {
        if (xp >= xpNeeded && !choosingUpgrade)
        {
            xp -= xpNeeded;
            level++;
            xpNeeded += 3;

            choosingUpgrade = true;
            upgradePanel.SetActive(true);

            Time.timeScale = 0f;
        }
    }

    void SelectUpgrade(int choice)
    {
        switch (choice)
        {
            case 1:
                player.damage += 1;
                break;

            case 2:
                player.fireRate += 1f;
                break;

            case 3:
                player.speed += 0.5f;
                break;

            case 4:
                playerHealth.maxHealth += 20;

                playerHealth.health = Mathf.Min(
                    playerHealth.health + 30,
                    playerHealth.maxHealth);

                playerHealth.healthBar.maxValue =
                    playerHealth.maxHealth;

                playerHealth.healthBar.value =
                    playerHealth.health;
                break;
        }

        choosingUpgrade = false;
        upgradePanel.SetActive(false);

        Time.timeScale = 1f;

        CheckLevelUp();
        UpdateText();
    }

    void UpdateText()
    {
        xpText.text = "Level: " + level +
            "\nXP: " + xp + " / " + xpNeeded;
    }
}
