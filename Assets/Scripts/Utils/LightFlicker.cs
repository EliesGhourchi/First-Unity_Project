using UnityEngine;

// Fait vaciller doucement l'intensité d'une lumière, comme une flamme.
[RequireComponent(typeof(Light))]
public class LightFlicker : MonoBehaviour
{
    [SerializeField] private float amount = 0.15f; // variation de ±15 % autour de l'intensité de départ
    [SerializeField] private float speed = 3f;

    private Light lightSource;
    private float baseIntensity;
    private float seed;

    void Awake()
    {
        lightSource = GetComponent<Light>();
        baseIntensity = lightSource.intensity;
        seed = Random.value * 100f; // chaque lumière vacille différemment
    }

    void Update()
    {
        float noise = Mathf.PerlinNoise(seed, Time.time * speed); // valeur douce entre 0 et 1
        lightSource.intensity = baseIntensity * (1f + (noise - 0.5f) * 2f * amount);
    }
}
