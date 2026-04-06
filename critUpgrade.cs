using UnityEngine;
using TMPro;

public class CritUpgrade : MonoBehaviour
{
    public GameManager gameManager;
    public TMP_Text critText;
    public AudioClip purchaseSound;
    public AudioClip errorSound;
    private AudioSource audioSource;

    [Header("Upgrade Settings")]
    public int baseCost = 3;
    public float costMultiplier = 1.5f;
    private int critLevel = 0;

    void Start()
    {
        audioSource = Camera.main.GetComponent<AudioSource>();
        CRITUI();
    }

    public void critUpgrade()
    {
        int cost = GetCritCost();

        if (gameManager.SpendScore(cost))
        {   
            if (purchaseSound != null){
                audioSource.PlayOneShot(purchaseSound);
            }
            critLevel++;
            gameManager.critChance += 0.02f; // +2% crit chance
            CRITUI();
        }
        else
        {
            if (errorSound != null){
                audioSource.PlayOneShot(errorSound);
            }
        }
    }

    int GetCritCost()
    {
        return Mathf.RoundToInt(baseCost * Mathf.Pow(costMultiplier, critLevel));
    }

    void CRITUI()
    {
        if (critText != null)
        {
            critText.text =
                "Crit Rate: " + (100 * gameManager.critChance) + "%" +
                "\nCost: " + GetCritCost();
        }
    }
}