using UnityEngine;
using TMPro;

public class AutoUpgrade : MonoBehaviour
{
    public GameManager gameManager; // Game manager reference
    public AudioClip purchaseSound; // Purchase sound effect
    public AudioClip errorSound; // Error sound effect
    private AudioSource audioSource; // Audio source reference
    public TMP_Text autText; // UI text for auto upgrade

    [Header("Upgrade Settings")] 
    public int baseCost = 3; // Base cost for the first upgrade
    public float costMultiplier = 1.25f; // Cost multiplier for each subsequent upgrade

    private int autLevel = 0; // Current auto upgrade level

    void Start()
    {
        audioSource = Camera.main.GetComponent<AudioSource>(); // Get audio source from main camera
        AUTUI(); // Initialize UI
    }

    public void autoUpgrade()
    {
        int cost = GetAutCost(); // Calculate current upgrade cost

        if (gameManager.SpendScore(cost)) // Attempt to spend score for the upgrade
        {
            if (purchaseSound != null){ // Play purchase sound if assigned
                audioSource.PlayOneShot(purchaseSound);
            }
            autLevel++; // Increase auto upgrade level
            gameManager.autoClickDamage += 2; // Increase auto click damage by 2 for each upgrade
            AUTUI(); // Update UI after purchase
        }
        else // If not enough score, play error sound if assigned
        {
            if (errorSound != null){
                audioSource.PlayOneShot(errorSound);
            }
        }
    }

    int GetAutCost() // Calculate the cost of the next auto upgrade based on current level
    {
        return Mathf.RoundToInt(baseCost * Mathf.Pow(costMultiplier, autLevel));
    }

    void AUTUI() // Update the auto upgrade UI text with current level and cost
    {
        if (autText != null)
        {
            autText.text =
                "Auto Power Lv." + gameManager.autoClickDamage +
                "\nCost: " + GetAutCost();
        }
    }
}