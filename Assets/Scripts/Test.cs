using UnityEngine;

public class Test : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        var ps = GetComponent<ParticleSystem>();

        ParticleSystem.Particle[] particles = new ParticleSystem.Particle[5];
        var t = ps.GetParticles(particles, 5);

        ps.Play();
        
        Debug.Log(ps.particleCount);
    
    }

    
}
