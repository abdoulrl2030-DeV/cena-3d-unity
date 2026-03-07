using UnityEngine;

/// <summary>
/// Gerencia efeitos de luz dinâmica
/// </summary>
public class DynamicLight : MonoBehaviour
{
    [SerializeField] private Light2D lightComponent;
    [SerializeField] private float minIntensity = 0.5f;
    [SerializeField] private float maxIntensity = 1f;
    [SerializeField] private float flickerSpeed = 5f;
    [SerializeField] private bool useFlicker = false;

    private float baseIntensity;

    private void Start()
    {
        if (lightComponent == null)
        {
            lightComponent = GetComponent<Light2D>();
        }

        if (lightComponent != null)
        {
            baseIntensity = lightComponent.intensity;
        }
    }

    private void Update()
    {
        if (useFlicker && lightComponent != null)
        {
            float flicker = Mathf.Sin(Time.time * flickerSpeed);
            flicker = Mathf.Lerp(minIntensity, maxIntensity, (flicker + 1f) * 0.5f);
            lightComponent.intensity = flicker;
        }
    }

    /// <summary>
    /// Ativa/desativa o efeito de flicker
    /// </summary>
    public void SetFlicker(bool enabled)
    {
        useFlicker = enabled;
    }

    /// <summary>
    /// Define a intensidade da luz
    /// </summary>
    public void SetIntensity(float intensity)
    {
        if (lightComponent != null)
        {
            lightComponent.intensity = intensity;
        }
    }
}
