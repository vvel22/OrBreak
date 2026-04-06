using System.Collections;
using UnityEngine;
using TMPro;

public class Orb : MonoBehaviour
{
    [Header("HP")]
    public int maxHP = 10; // Base HP for the orb, will be scaled by GameManager based on orb level
    private int currentHP; // Current HP of the orb
    public TMP_Text hpText; // Reference to the UI text component for displaying the orb's HP and level

    [Header("Audio")]

    public AudioClip hitSound; // Sound played when the orb is hit 
    public AudioClip breakSound; // Sound played when the orb breaks
    public AudioClip critSound; // Sound played when a critical hit occurs 

    private AudioSource audioSource; // Reference to the audio source component for playing sounds

    [Header("Particles")]

    public GameObject hitParticlePrefab; // Particle effect prefab for when the orb is hit, can be assigned in the Unity editor
    public GameObject breakParticlePrefab; // Particle effect prefab for when the orb breaks, can be assigned in the Unity editor

    [Header("Coins")]
    public GameObject coinPrefab; // Coin prefab reference for spawning coins when the orb breaks, can be assigned in the Unity editor

    [Header("Reference")]
    public GameManager gameManager; // Reference to the GameManager script to access game stats and methods

    void Start()
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>(); // Set random color for the orb on start
        if (sr != null)
        {
            sr.color = new Color(Random.value, Random.value, Random.value); // Random color
        }
        currentHP = maxHP; // Initialize current HP to max HP at the start
        audioSource = Camera.main.GetComponent<AudioSource>(); // Get audio source from main camera
        gameManager.currentOrb = this; // Set reference in GameManager
        UpdateUI();
    }

    void OnMouseDown() // Handle mouse click on the orb to take damage based on the player's click power and allow for critical hits
    {
        TakeDamage(gameManager.clickPower, true);
    }

    public void TakeDamage(int damage, bool allowCrit = true) // Method to apply damage to the orb, with an option to allow critical hits that deal increased damage and trigger stronger effects
{
    bool isCrit = allowCrit && Random.value < gameManager.critChance; // Crit check

    int finalDamage = isCrit ? Mathf.RoundToInt(damage * gameManager.critMultiplier) : damage; // Calculate final damage with crit multiplier if it's a crit
    currentHP -= finalDamage; // Reduce current HP by the final damage amount
    UpdateUI(); // Update the HP UI after taking damage

    // Camera shake stronger for crit
    float shakeAmount = isCrit ? 0.3f : 0.1f;
    float shakeDuration = isCrit ? 0.25f : 0.1f;
    CameraShake.instance.Shake(shakeAmount, shakeDuration);

    // Particle color/intensity for crit
    if (hitParticlePrefab != null)
    {
        GameObject hitParticle = Instantiate(hitParticlePrefab, transform.position, Quaternion.identity);
        var ps = hitParticle.GetComponent<ParticleSystem>();
        if (ps != null)
        {
            var main = ps.main;
            main.startColor = isCrit ? Color.red : Color.white;
            main.startSize = isCrit ? 1f : 0.5f;
        }
    }

    // Audio
    audioSource.pitch = Random.Range(0.5f, 2.5f);
    audioSource.PlayOneShot(isCrit ? critSound : hitSound); // Crit sound if crit
    audioSource.pitch = 1f; // Reset

    StartCoroutine(HitEffect()); // Visual feedback for hit

    if (currentHP <= 0) // Check if the orb is destroyed after taking damage
    {
        BreakOrb(isCrit); // Pass crit info
    }
}

    void UpdateUI() // Method to update the HP UI text with the current HP and orb level
    {
        if (hpText != null) // Update the HP text to show the current HP and orb level
            hpText.text = "Lvl:" + gameManager.orbLevel + "\nHP: " + currentHP;
    }

    IEnumerator HitEffect() // Coroutine to create a brief scaling effect on the orb when it is hit, making it briefly larger to provide visual feedback of the hit, with a stronger effect if it was a critical hit
    {
        Vector3 original = Vector3.one * 4f;
        Vector3 hit = original * 1.2f;
        transform.localScale = hit;
        yield return new WaitForSeconds(0.05f);
        transform.localScale = original;
    }

    void BreakOrb(bool wasCrit) // Method to handle the breaking of the orb, spawning coins based on the current orb level, playing a break sound, and showing a break particle effect that is more intense if the orb was destroyed by a critical hit
    {
        int coinsToSpawn = Mathf.RoundToInt(3 + gameManager.orbLevel * 0.5f); // Calculate coins to spawn based on orb level

        if (breakParticlePrefab != null) // Spawn break particle effect, with stronger visuals for crits
        {
            GameObject explosion = Instantiate(breakParticlePrefab, transform.position, Quaternion.identity); // Spawn explosion effect at the orb's position
            explosion.transform.localScale = Vector3.one * (wasCrit ? 2f : 1.5f); // Bigger for crit
            var ps = explosion.GetComponent<ParticleSystem>(); // Color particles based on whether it was a crit or not
            if (ps != null) // Red for crit, yellow for normal break
            {
                var main = ps.main;
                main.startColor = wasCrit ? Color.red : Color.yellow;
            }
        }

        if (audioSource != null && breakSound != null) // Play break sound effect when the orb is destroyed
            audioSource.PlayOneShot(breakSound);

        // Spawn coins (same as before)
        float rareChance = 0.1f; // 10% chance for a coin to be rare, can be adjusted as needed
        for (int i = 0; i < coinsToSpawn; i++) // Spawn the calculated number of coins when the orb breaks
        {
            GameObject coin = Instantiate(coinPrefab, transform.position, Quaternion.identity); // Spawn coin at the orb's position

            Coin coinScript = coin.GetComponent<Coin>(); // Get the Coin script component from the spawned coin
            coinScript.gameManager = gameManager; // Pass the GameManager reference to the coin so it can add score when collected

            if (Random.value < rareChance) // Randomly determine if this coin should be a rare coin based on the defined rare chance
            {
                coinScript.isRare = true; // Mark as rare
                coinScript.value *= 2; // Double value for rare coins
            }

            Rigidbody2D rb = coin.GetComponent<Rigidbody2D>(); // Give the coin a random velocity on spawn, same as before
            if (rb != null)
            {
                float angle = Random.Range(0f, 360f) * Mathf.Deg2Rad; // Random angle in radians
                float speed = Random.Range(0f, 2f); // Random speed for the coin's movement
                Vector2 velocity = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * speed; // Calculate velocity vector based on angle and speed
                rb.velocity = velocity; // Apply velocity to the coin's Rigidbody2D component
                rb.angularVelocity = Random.Range(-200f, 200f); // Random angular velocity for spinning effect
            }
        }

        Destroy(gameObject); // Destroy the orb game object after it breaks
        gameManager.OnOrbDestroyed(); // Notify the GameManager that the orb has been destroyed so it can handle spawning the next orb and increasing the orb level
    }
}