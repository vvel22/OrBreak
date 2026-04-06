using UnityEngine;
using TMPro;

public class AttackUpgrade : MonoBehaviour
{
    public GameManager gameManager; // Game manager reference
    public AudioClip purchaseSound; // Purchase sound effect
    public AudioClip errorSound; // Error sound effect
    private AudioSource audioSource; // Audio source reference
    public TMP_Text atkText; // UI text for attack upgrade

    [Header("Upgrade Settings")]
    public int baseCost = 3; // Base cost for the first upgrade
    public float costMultiplier = 1.1f; // Cost multiplier for each subsequent upgrade

    private int atkLevel = 0; // Current attack upgrade level

    void Start()
    {
        audioSource = Camera.main.GetComponent<AudioSource>(); // Get audio source from main camera
        ATKUI(); // Initialize UI
    }

    public void attackUpgrade()
    {
        int cost = GetAtkCost(); // Calculate current upgrade cost

        if (gameManager.SpendScore(cost)) // Attempt to spend score for the upgrade
        {
            if (purchaseSound != null){ // Play purchase sound if assigned
                audioSource.PlayOneShot(purchaseSound);
            }
            atkLevel++; // Increase attack level
            gameManager.clickPower += 2; // Increase click power by 2 for each upgrade
            ATKUI(); // Update UI after purchase
        }
        else // If not enough score, play error sound if assigned
        {
            if (errorSound != null){
                audioSource.PlayOneShot(errorSound);
            }
        }
    }

    int GetAtkCost() // Calculate the cost of the next attack upgrade based on current level
    {
        return Mathf.RoundToInt(baseCost * Mathf.Pow(costMultiplier, atkLevel));
    }

    void ATKUI() // Update the attack upgrade UI text with current level and cost
    {
        if (atkText != null)
        {
            atkText.text =
                "Click Power Lv." + atkLevel +
                "\nCost: " + GetAtkCost();
        }
    }
}