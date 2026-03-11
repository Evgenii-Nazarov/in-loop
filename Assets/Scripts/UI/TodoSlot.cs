using UnityEngine;
using UnityEngine.UI;
using TMPro;
using LoopedIn.Data;
using System.Linq;

namespace LoopedIn.UI
{
    /// <summary>
    /// Manages a single todo slot in the UI.
    /// Shows activity name, cost, income, sanity effect, and completion status.
    /// </summary>
    public class TodoSlot : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private TextMeshProUGUI _slotTitleText;
        [SerializeField] private TextMeshProUGUI _activityNameText;
        [SerializeField] private TextMeshProUGUI _detailsText;
        [SerializeField] private GameObject _completionCheckmark;
        [SerializeField] private CanvasGroup _canvasGroup;

        [Header("Colors")]
        [SerializeField] private Color _lockedColor = new Color(0.5f, 0.5f, 0.5f, 0.5f);
        [SerializeField] private Color _unlockedColor = Color.white;
        [SerializeField] private Color _completedColor = new Color(0.3f, 1f, 0.3f, 1f);

        private SlotConfig _slotConfig;
        private int _slotIndex;
        private bool _isCompleted = false;

        public void Initialize(SlotConfig slotConfig, int slotIndex)
        {
            _slotConfig = slotConfig;
            _slotIndex = slotIndex;
            _isCompleted = false;

            UpdateDisplay();
        }

        private void UpdateDisplay()
        {
            // Set slot title
            _slotTitleText.text = $"{_slotConfig.slotType}";

            // Get activity (assume single activity for MVP)
            Activity activity = _slotConfig.availableActivities.FirstOrDefault();

            if (activity == null)
            {
                _activityNameText.text = "No activity";
                _detailsText.text = "";
                return;
            }

            // Set activity name
            _activityNameText.text = activity.name;

            // Build details string
            string details = "";

            if (activity.cost > 0)
            {
                details += $"Cost: £{activity.cost:F2}\n";
            }

            if (activity.income > 0)
            {
                details += $"Income: +£{activity.income:F0}\n";
            }

            if (activity.sanityDelta != 0)
            {
                string sign = activity.sanityDelta > 0 ? "+" : "";
                details += $"Sanity: {sign}{activity.sanityDelta}\n";
            }

            details += $"Time: {activity.timeMinutes}min";

            _detailsText.text = details;

            // Update visual state
            UpdateVisualState();
        }

        public void SetLocked()
        {
            _canvasGroup.alpha = 0.5f;
            _canvasGroup.interactable = false;
            _completionCheckmark.SetActive(false);
            _activityNameText.color = _lockedColor;
        }

        public void SetUnlocked()
        {
            _canvasGroup.alpha = 1f;
            _canvasGroup.interactable = true;
            _completionCheckmark.SetActive(false);
            _activityNameText.color = _unlockedColor;
        }

        public void SetCompleted()
        {
            Debug.Log($"SetCompleted called on slot {_slotIndex}. Checkmark: {(_completionCheckmark != null ? "Assigned" : "NULL")}");
            _isCompleted = true;
            _canvasGroup.alpha = 1f;
            _canvasGroup.interactable = false;
            if (_completionCheckmark != null)
            {
                _completionCheckmark.SetActive(true);
                Debug.Log($"Checkmark SetActive(true) called. Active state: {_completionCheckmark.activeSelf}");
            }
            _activityNameText.color = _completedColor;
        }

        private void UpdateVisualState()
        {
            if (_isCompleted)
            {
                SetCompleted();
            }
            else if (Core.GameManager.Instance.IsSlotUnlocked(_slotIndex))
            {
                SetUnlocked();
            }
            else
            {
                SetLocked();
            }
        }

        public Activity GetActivity()
        {
            return _slotConfig.availableActivities.FirstOrDefault();
        }

        public SlotType GetSlotType()
        {
            return _slotConfig.slotType;
        }
    }
}
