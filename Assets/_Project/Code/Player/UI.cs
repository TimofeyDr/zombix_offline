using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Player
{
    public class UI : MonoBehaviour
    {
        [SerializeField] private Stats playerStats;

        [SerializeField] private Image healthBar;
        [SerializeField] private TMP_Text healthText;

        private void Start()
        {
            playerStats.OnHealthChanged += UpdateHealthUI;
            playerStats.OnDamage += OnDamageTaken;
            playerStats.OnHeal += OnHealReceived;

            playerStats.Initialize();
        }

        private void OnDestroy()
        {
            playerStats.OnHealthChanged -= UpdateHealthUI;
            playerStats.OnDamage -= OnDamageTaken;
            playerStats.OnHeal -= OnHealReceived;
        }

        private void UpdateHealthUI(int current, int max)
        {
            if (healthBar != null)
                healthBar.fillAmount = (float)current / max;

            if (healthText != null)
                healthText.text = $"{current}";
        }

        private void OnDamageTaken(int damage, int currentHealth)
        {
            Debug.Log($"Take damage {damage}");
        }

        private void OnHealReceived(int healAmount, int currentHealth)
        {
            Debug.Log($"Healed {healAmount}");
        }
    }
}
