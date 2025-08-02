// TEB1043 - OBJECT ORIENTED & PROGRAMMING
// Amirah Nailofar Muhamad Hafidz, 24007510, Computer Science
// Siti Ainna Zahid, 22011144, Information Technology

using UnityEngine;

public class ConfettiController : MonoBehaviour
{
    [Header("Confetti Settings")]
    public ParticleSystem confettiParticles;
    public float confettiDuration = 3f;
    public AudioSource celebrationSound;
    
    [Header("Confetti Colors")]
    public Color[] confettiColors = {
        Color.red,
        Color.blue,
        Color.green,
        Color.yellow,
        Color.magenta,
        Color.cyan
    };
    
    void Start()
    {
        if (confettiParticles == null)
            confettiParticles = GetComponent<ParticleSystem>();
            
        SetupConfettiEffect();
    }
    
    void SetupConfettiEffect()
    {
        if (confettiParticles != null)
        {
            var main = confettiParticles.main;
            main.startLifetime = 2f;
            main.startSpeed = 8f;
            main.maxParticles = 100;
            main.startSize = 0.1f;
            
            var emission = confettiParticles.emission;
            emission.rateOverTime = 50f;
            
            var shape = confettiParticles.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 25f;
            
            var velocityOverLifetime = confettiParticles.velocityOverLifetime;
            velocityOverLifetime.enabled = true;
            velocityOverLifetime.space = ParticleSystemSimulationSpace.Local;
            AnimationCurve curve = new AnimationCurve();
            curve.AddKey(0f, 1f);
            curve.AddKey(1f, 0f);
            velocityOverLifetime.y = new ParticleSystem.MinMaxCurve(1f, curve);
            
            var colorOverLifetime = confettiParticles.colorOverLifetime;
            colorOverLifetime.enabled = true;
            Gradient gradient = new Gradient();
            GradientColorKey[] colorKeys = new GradientColorKey[confettiColors.Length];
            GradientAlphaKey[] alphaKeys = new GradientAlphaKey[2];
            
            for (int i = 0; i < confettiColors.Length; i++)
            {
                colorKeys[i] = new GradientColorKey(confettiColors[i], (float)i / (confettiColors.Length - 1));
            }
            
            alphaKeys[0] = new GradientAlphaKey(1f, 0f);
            alphaKeys[1] = new GradientAlphaKey(0f, 1f);
            
            gradient.SetKeys(colorKeys, alphaKeys);
            colorOverLifetime.color = gradient;
        }
    }
    
    public void PlayConfetti()
    {
        if (confettiParticles != null)
        {
            confettiParticles.Play();
            
            if (celebrationSound != null)
                celebrationSound.Play();
                
            Invoke("StopConfetti", confettiDuration);
        }
    }
    
    void StopConfetti()
    {
        if (confettiParticles != null)
            confettiParticles.Stop();
    }
}