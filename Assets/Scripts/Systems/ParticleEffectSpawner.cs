using UnityEngine;

/// <summary>
/// Gerencia efeitos de partículas
/// </summary>
public class ParticleEffectSpawner : MonoBehaviour
{
    [SerializeField] private ParticleSystem damageEffectPrefab;
    [SerializeField] private ParticleSystem healEffectPrefab;
    [SerializeField] private ParticleSystem deathEffectPrefab;

    public static ParticleEffectSpawner Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    /// <summary>
    /// Spawna efeito de dano
    /// </summary>
    public void SpawnDamageEffect(Vector3 position)
    {
        if (damageEffectPrefab != null)
        {
            ParticleSystem effect = Instantiate(damageEffectPrefab, position, Quaternion.identity);
            effect.Play();
            Destroy(effect.gameObject, effect.main.duration);
        }
    }

    /// <summary>
    /// Spawna efeito de cura
    /// </summary>
    public void SpawnHealEffect(Vector3 position)
    {
        if (healEffectPrefab != null)
        {
            ParticleSystem effect = Instantiate(healEffectPrefab, position, Quaternion.identity);
            effect.Play();
            Destroy(effect.gameObject, effect.main.duration);
        }
    }

    /// <summary>
    /// Spawna efeito de morte
    /// </summary>
    public void SpawnDeathEffect(Vector3 position)
    {
        if (deathEffectPrefab != null)
        {
            ParticleSystem effect = Instantiate(deathEffectPrefab, position, Quaternion.identity);
            effect.Play();
            Destroy(effect.gameObject, effect.main.duration);
        }
    }
}
