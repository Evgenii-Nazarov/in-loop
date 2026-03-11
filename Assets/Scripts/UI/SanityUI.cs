using UnityEngine;
using UnityEngine.UI;
using TMPro;
using LoopedIn.Core;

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
        [SerializeField] private Color _highSanityColor = Color.green;
        [SerializeField] private Color _mediumSanityColor = Color.yellow;
        [SerializeField] private Color _lowSanityColor = Color.red;

        private const int MAX_SANITY = 100;

        private void OnEnable()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnSanityChanged += HandleSanityChanged;
            }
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
            // Initial display
            if (GameManager.Instance != null)
            {
                UpdateSanityDisplay(GameManager.Instance.CurrentSanity);
            }
        }

        private void HandleSanityChanged(int newSanity)
        {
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
