using UnityEngine;

public class AutoDestroyParticle : MonoBehaviour
{
    void Start()
    {
        ParticleSystem ps = GetComponent<ParticleSystem>(); // Get the ParticleSystem component attached to this GameObject
        if (ps != null) // If a ParticleSystem is found, calculate the total lifetime of the particles and schedule the destruction of this GameObject after that time
        {
            Destroy(gameObject, ps.main.duration + ps.main.startLifetime.constantMax); // Destroy the GameObject after the duration of the particle system plus the maximum start lifetime of the particles to ensure all particles have finished before destroying the GameObject
        }
    }
}
