using UnityEngine;
using UnityEngine.UI;
using TMPro;
using LoopedIn.Core;
using LoopedIn.Data;

namespace LoopedIn.UI
{
    /// <summary>
    /// Displays current sanity and updates visual feedback based on sanity level.
    /// </summary>
    public class SanityUI : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private TextMeshProUGUI _sanityText;
        [SerializeField] private Image _sanityBar;

        [Header("Colors")]
        [SerializeField] private Color _highSanityColor = GameColors.SanityHigh;
        [SerializeField] private Color _mediumSanityColor = GameColors.SanityMedium;
        [SerializeField] private Color _lowSanityColor = GameColors.SanityLow;

        private const int MAX_SANITY = 100;

        private void OnEnable()
        {
            // Subscribe in Start instead - OnEnable runs before GameManager.Awake
        }

        private void OnDisable()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnSanityChanged -= HandleSanityChanged;
            }
        }

        private void Start()
        {
            Debug.Log($"SanityUI.Start - GameManager.Instance is: {(GameManager.Instance == null ? "NULL" : "EXISTS")}");

            // Subscribe to events
            if (GameManager.Instance != null)
            {
                Debug.Log("SanityUI: Successfully subscribed to OnSanityChanged");
                GameManager.Instance.OnSanityChanged += HandleSanityChanged;

                // Initial display
                UpdateSanityDisplay(GameManager.Instance.CurrentSanity);
            }
            else
            {
                Debug.LogError("SanityUI: GameManager.Instance is NULL - cannot subscribe!");
            }
        }

        private void HandleSanityChanged(int newSanity)
        {
            Debug.Log($"SanityUI.HandleSanityChanged called with sanity: {newSanity}");
            UpdateSanityDisplay(newSanity);
        }

        private void UpdateSanityDisplay(int sanity)
        {
            // Update text
            if (_sanityText != null)
            {
                _sanityText.text = $"Sanity: {sanity}/{MAX_SANITY}";
            }

            // Update bar
            if (_sanityBar != null)
            {
                float fillAmount = (float)sanity / MAX_SANITY;
                _sanityBar.fillAmount = fillAmount;

                // Change color based on sanity level
                if (sanity >= 70)
                {
                    _sanityBar.color = _highSanityColor;
                }
                else if (sanity >= 30)
                {
                    _sanityBar.color = _mediumSanityColor;
                }
                else
                {
                    _sanityBar.color = _lowSanityColor;
                }
            }
        }
    }
}
