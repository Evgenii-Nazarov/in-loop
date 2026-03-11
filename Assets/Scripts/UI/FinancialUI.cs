using UnityEngine;
using TMPro;
using LoopedIn.Core;

namespace LoopedIn.UI
{
    /// <summary>
    /// Displays current balance and updates when balance changes.
    /// </summary>
    public class FinancialUI : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private TextMeshProUGUI _balanceText;
        [SerializeField] private TextMeshProUGUI _targetText;

        [Header("Colors")]
        [SerializeField] private Color _normalColor = Color.white;
        [SerializeField] private Color _targetReachedColor = Color.green;

        private const float TARGET_BALANCE = 700f;

        private void OnEnable()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnBalanceChanged += HandleBalanceChanged;
            }
        }

        private void OnDisable()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnBalanceChanged -= HandleBalanceChanged;
            }
        }

        private void Start()
        {
            // Initial display
            if (GameManager.Instance != null)
            {
                UpdateBalanceDisplay(GameManager.Instance.CurrentBalance);
            }

            // Set target display
            if (_targetText != null)
            {
                _targetText.text = $"Target: £{TARGET_BALANCE:F0}";
            }
        }

        private void HandleBalanceChanged(float newBalance)
        {
            UpdateBalanceDisplay(newBalance);
        }

        private void UpdateBalanceDisplay(float balance)
        {
            if (_balanceText == null)
                return;

            _balanceText.text = $"£{balance:F2}";

            // Change color when target reached
            _balanceText.color = balance >= TARGET_BALANCE ? _targetReachedColor : _normalColor;
        }
    }
}
