using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Gerencia a barra de vida na UI
/// </summary>
public class HealthBar : MonoBehaviour
{
    [SerializeField] private Health healthComponent;
    [SerializeField] private Image healthFill;
    [SerializeField] private TextMeshProUGUI healthText;
    [SerializeField] private bool showPercentage = true;

    private void Start()
    {
        if (healthComponent == null)
        {
            healthComponent = GetComponentInParent<Health>();
        }

        if (healthComponent != null)
        {
            healthComponent.OnHealthChanged += UpdateHealthBar;
            UpdateHealthBar(healthComponent.CurrentHealth);
        }
    }

    /// <summary>
    /// Atualiza a barra de vida
    /// </summary>
    private void UpdateHealthBar(float currentHealth)
    {
        if (healthFill != null)
        {
            float fillAmount = currentHealth / healthComponent.MaxHealth;
            healthFill.fillAmount = fillAmount;
        }

        if (healthText != null)
        {
            if (showPercentage)
            {
                float percentage = (currentHealth / healthComponent.MaxHealth) * 100f;
                healthText.text = $"{percentage:F0}%";
            }
            else
            {
                healthText.text = $"{currentHealth:F0}/{healthComponent.MaxHealth:F0}";
            }
        }
    }

    private void OnDestroy()
    {
        if (healthComponent != null)
        {
            healthComponent.OnHealthChanged -= UpdateHealthBar;
        }
    }
}
