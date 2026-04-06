using UnityEngine;

public class Coin : MonoBehaviour
{
    public bool isRare = false; // flag for rare coins
    public int value = 4; // how much score the coin gives
    public AudioClip coinSound; // sound when coin is collected
    public AudioClip rareSound; // sound for rare coin
    public GameManager gameManager; // reference from Orb
    private AudioSource audioSource; // reference for playing sound
    public GameObject collectParticlePrefab; // particle effect on collect
    private Rigidbody2D rb; // for physics movement

    void Start()
    {
        //Give rigidbody for physics and audio source for sound
        rb = GetComponent<Rigidbody2D>();
        audioSource = Camera.main.GetComponent<AudioSource>();

        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (isRare)
        {
            sr.color = Color.cyan * 1.5f; // Change color for rare coins
            transform.localScale *=1.4f; // Make rare coins bigger
        }

        // Give the coin a random velocity on spawn
        float angle = Random.Range(0f, 360f) * Mathf.Deg2Rad;
        float speed = Random.Range(0.5f, 1.5f);
        rb.velocity = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * speed;
        rb.angularVelocity = Random.Range(-200f, 200f);

        // Auto-destroy after 5 seconds if not collected
        Destroy(gameObject, 5f);
    }

    void OnMouseDown()
    {
        // Play coin sound
        if (isRare && rareSound != null)
        {
            audioSource.PlayOneShot(rareSound);
        }
        else if (coinSound != null)
        {
            audioSource.PlayOneShot(coinSound);
        }

        GameObject collectParticle = Instantiate(collectParticlePrefab, transform.position, Quaternion.identity);
        var ps = collectParticle.GetComponent<ParticleSystem>();
        if (ps != null)
        {
            var main = ps.main;
            main.startColor = isRare ? Color.cyan : Color.yellow;
            main.startSize = isRare ? 0.5f : 0.2f;
        }

        // Add to score using the passed GameManager reference
        if (gameManager != null)
            gameManager.AddScore(value);
        
        // Kill the coin
        Destroy(gameObject);
    }
}