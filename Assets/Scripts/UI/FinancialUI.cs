using UnityEngine;
using TMPro;
using LoopedIn.Core;
using LoopedIn.Data;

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
        [SerializeField] private Color _normalColor = GameColors.BalanceNormal;
        [SerializeField] private Color _targetReachedColor = GameColors.BalanceTargetReached;

        private const float TARGET_BALANCE = 700f;

        private void OnEnable()
        {
            // Subscribe in Start instead - OnEnable runs before GameManager.Awake
        }

        private void Start()
        {
            Debug.Log($"FinancialUI.Start - GameManager.Instance is: {(GameManager.Instance == null ? "NULL" : "EXISTS")}");

            // Subscribe to events
            if (GameManager.Instance != null)
            {
                Debug.Log("FinancialUI: Successfully subscribed to OnBalanceChanged");
                GameManager.Instance.OnBalanceChanged += HandleBalanceChanged;

                // Initial display
                UpdateBalanceDisplay(GameManager.Instance.CurrentBalance);
            }
            else
            {
                Debug.LogError("FinancialUI: GameManager.Instance is NULL - cannot subscribe!");
            }

            // Set target display
            if (_targetText != null)
            {
                _targetText.text = $"Target: £{TARGET_BALANCE:F0}";
            }
        }

        private void HandleBalanceChanged(float newBalance)
        {
            Debug.Log($"FinancialUI.HandleBalanceChanged called with balance: {newBalance}");
            UpdateBalanceDisplay(newBalance);
        }

        private void UpdateBalanceDisplay(float balance)
        {
            if (_balanceText == null)
                return;

            _balanceText.text = $"Balance: £{balance:F2}";

            // Change color when target reached
            _balanceText.color = balance >= TARGET_BALANCE ? _targetReachedColor : _normalColor;
        }
    }
}
