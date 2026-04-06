using System.Collections;
using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    [Header("Prefabs")]
    public GameObject orbPrefab; // Orb prefab reference

    [Header("UI")]
    public TMP_Text hpText; // UI text for displaying orb HP
    public TMP_Text scoreText; // UI text for displaying player score

    [Header("Game Stats")]
    public int score = 0; // Player score
    public int clickPower = 1; // Damage per click
    public float critChance = 0.04f; // 4% base crit chance
    public float critMultiplier = 2f; // 2x damage on crits
    public int orbLevel = 1; // Current orb level, starts at 1

    [Header("Auto Clicker")]
    public int autoClickDamage = 0; // Damage dealt by auto clicker per hit
    public float autoClickRate = 1f; // Hits per second for auto clicker
    public Orb currentOrb; // Reference to the current orb in play

    void Start()
    {
        UpdateUI(); // Initialize score UI
        SpawnOrb(); // Spawn the first orb
        StartCoroutine(AutoClicker()); // Start the auto clicker coroutine
    }

    IEnumerator AutoClicker() // Coroutine for handling auto clicker damage over time
    {
        while (true)
        {
            yield return new WaitForSeconds(1f / autoClickRate); // Wait based on the auto click rate
            if (currentOrb != null && autoClickDamage > 0) // Check if there is a current orb and auto click damage is greater than 0
            {
                currentOrb.TakeDamage(autoClickDamage, false);
            }
        }
    }

    public void SpawnOrb() // Method to spawn a new orb with HP based on the current orb level
    {
        GameObject orb = Instantiate(orbPrefab, Vector3.zero, Quaternion.identity); // Spawn orb at the center of the scene

        Orb orbScript = orb.GetComponent<Orb>(); // Get the Orb script component from the spawned orb

        orbScript.maxHP = GetOrbHP(); // Set the orb's max HP based on the current orb level
        orbScript.hpText = hpText; // Set the reference to the HP text UI in the orb script
        orbScript.gameManager = this; // Set the reference to this GameManager in the orb script
    }

    int GetOrbHP() // Calculate the HP of the orb based on its level using an exponential growth formula
    {
        return Mathf.RoundToInt(10 * Mathf.Pow(1.2f, orbLevel - 1));
    }

    public void OnOrbDestroyed() // Method called when an orb is destroyed to increase the orb level and spawn a new orb after a delay
    {
        orbLevel++;
        StartCoroutine(SpawnDelay());
    }

    IEnumerator SpawnDelay() // Coroutine to delay the spawning of a new orb after one is destroyed
    {
        yield return new WaitForSeconds(2f);
        SpawnOrb();
    }

    public void AddScore(int amount) // Method to add score to the player and update the UI
    {
        score += amount;
        UpdateUI(); // Update the score UI after adding score
    }

    public bool SpendScore(int amount) // Method to attempt to spend score for upgrades, returns true if successful and updates the UI
    {
        if (score >= amount) // Check if the player has enough score to spend
        {
            score -= amount; // Deduct the amount from the player's score
            UpdateUI(); // Update the score UI after spending score
            return true; // Return true to indicate the score was successfully spent
        }
        return false; // Return false if the player does not have enough score to spend
    }

    void UpdateUI() // Method to update the score UI text with the current score
    {
        if (scoreText != null) 
            scoreText.text = "Gold: " + score;
    }
}