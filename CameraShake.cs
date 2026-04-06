using System.Collections;
using UnityEngine;

public class CameraShake : MonoBehaviour
{
    public static CameraShake instance; // Singleton instance

    private Vector3 originalPos; // Original position of the camera

    void Awake() // Set up singleton instance
    {
        instance = this;
    }

    void Start() // Store the original position of the camera
    {
        originalPos = transform.localPosition;
    }

    public void Shake(float duration, float magnitude) // Public method to start the shake effect
    {
        StartCoroutine(ShakeCoroutine(duration, magnitude));
    }

    IEnumerator ShakeCoroutine(float duration, float magnitude)
    {
        float elapsed = 0f; // Elapsed time since the shake started

        while (elapsed < duration) // Loop until the shake duration has passed
        {
            float x = Random.Range(-1f, 1f) * magnitude;
            float y = Random.Range(-1f, 1f) * magnitude; // Generate random x and y offsets within the specified magnitude

            transform.localPosition = originalPos + new Vector3(x, y, 0); // Move the camera to a random position within the shake magnitude

            elapsed += Time.deltaTime; // Increment elapsed time by the time since the last frame
            yield return null; // Wait for the next frame before continuing the loop
        }

        transform.localPosition = originalPos; // Reset camera position after shaking
    }
}