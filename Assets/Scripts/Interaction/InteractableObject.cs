using UnityEngine;
using LoopedIn.Data;
using System.Linq;

namespace LoopedIn.Interaction
{
    /// <summary>
    /// Component attached to interactable objects in the scene (tap, coffee maker, fridge, laptop, TV, sofa).
    /// Defines which slot type this object completes and what activity it performs.
    /// Visibility is driven by the current day config and the active slot.
    /// </summary>
    public class InteractableObject : MonoBehaviour
    {
        [Header("Interaction Config")]
        [SerializeField] private SlotType _slotType;
        [SerializeField] private ActivityType _activityType;  // Dropdown - pick the activity this object performs
        [SerializeField] private string _interactionPrompt = "Press E to interact";
        [SerializeField] private float _interactionRadius = 2f;

        [Header("Visibility")]
        [Tooltip("If true, this object stays visible at all times regardless of the active slot (e.g. laptop, sofa).")]
        [SerializeField] private bool _alwaysVisible = false;

        [Header("Side Effects During Activity")]
        [SerializeField] private Data.ActivitySideEffect[] _sideEffects = new Data.ActivitySideEffect[0];

        [Header("Visual Feedback")]
        [SerializeField] private Renderer _highlightRenderer;
        [SerializeField] private Color _highlightColor = Color.yellow;
        private Color _originalColor;
        private Material _highlightMaterial;

        private bool _isHighlighted = false;

        private System.Action<int> _onDayChanged;
        private System.Action<int> _onSlotUnlocked;

        public SlotType SlotType => _slotType;
        public string InteractionPrompt => GetDetailedPrompt();
        public float InteractionRadius => _interactionRadius;

        private void Awake()
        {
            // Setup highlight material if renderer exists
            if (_highlightRenderer != null)
            {
                _highlightMaterial = _highlightRenderer.material;
                _originalColor = _highlightMaterial.color;
            }
        }

        private void Start()
        {
            _onDayChanged = _ => RefreshVisibility();
            _onSlotUnlocked = _ => RefreshVisibility();

            if (Core.GameManager.Instance != null)
            {
                Core.GameManager.Instance.OnDayChanged += _onDayChanged;
                Core.GameManager.Instance.OnSlotUnlocked += _onSlotUnlocked;
            }

            // Set initial visibility
            RefreshVisibility();
        }

        private void OnDestroy()
        {
            if (Core.GameManager.Instance != null)
            {
                Core.GameManager.Instance.OnDayChanged -= _onDayChanged;
                Core.GameManager.Instance.OnSlotUnlocked -= _onSlotUnlocked;
            }
        }

        /// <summary>
        /// Shows or hides this object based on:
        /// 1. Whether its activity appears in today's day config (day-based availability).
        /// 2. Whether the active slot type matches this object's slot type (slot-based focus),
        ///    unless _alwaysVisible is true.
        /// </summary>
        private void RefreshVisibility()
        {
            if (this == null) return;

            var gm = Core.GameManager.Instance;
            if (gm == null) return;

            DayConfig today = gm.CurrentDayConfig;
            if (today == null) return;

            Activity myActivity = Data.ActivityLibrary.GetByType(_activityType);
            if (myActivity == null) { gameObject.SetActive(false); return; }

            if (gm.CurrentDayMode == DayMode.FreeForm)
            {
                // FreeForm: visible if in today's available pool
                bool inPool = today.availableActivities != null &&
                              today.availableActivities.Any(a => a.activityID == myActivity.activityID);
                gameObject.SetActive(inPool);
                return;
            }

            // Tutorial: existing slot-based logic
            bool availableToday = today.slots != null && today.slots.Any(slot =>
                slot.availableActivities.Any(a => a.name == myActivity.name));

            if (!availableToday)
            {
                gameObject.SetActive(false);
                return;
            }

            if (_alwaysVisible)
            {
                gameObject.SetActive(true);
                return;
            }

            SlotConfig activeSlot = today.slots.Length > gm.CurrentSlot
                ? today.slots[gm.CurrentSlot]
                : null;

            bool slotMatches = activeSlot != null && activeSlot.slotType == _slotType;
            gameObject.SetActive(slotMatches);
        }

        private string GetDetailedPrompt()
        {
            // Look up THIS object's own activity by enum type
            Activity activity = Data.ActivityLibrary.GetByType(_activityType);

            // Fall back to static prompt if no activity data available
            if (activity == null)
                return _interactionPrompt;

            // Line 1: activity name
            string prompt = $"<b>[E] {activity.name}</b>\n";

            // Line 2: balance change
            if (activity.income > 0)
                prompt += $"<color={GameColors.Positive}>+£{activity.income:F2}</color>";
            else if (activity.cost > 0)
                prompt += $"<color={GameColors.Negative}>-£{activity.cost:F2}</color>";
            else
                prompt += $"<color={GameColors.Neutral}>£0.00</color>";

            // Sanity change
            if (activity.sanityDelta > 0)
                prompt += $"  |  <color={GameColors.Positive}>Sanity +{activity.sanityDelta}</color>";
            else if (activity.sanityDelta < 0)
                prompt += $"  |  <color={GameColors.Negative}>Sanity {activity.sanityDelta}</color>";

            // In FreeForm mode: show time cost and remaining budget
            var gm = Core.GameManager.Instance;
            if (gm != null && gm.IsFreeModeDay && activity.timeMinutes > 0)
            {
                prompt += $"\n<size=12>Takes {activity.timeMinutes} min  |  {gm.TimeRemainingMinutes:F0} min remaining</size>";
            }

            return prompt;
        }

        /// <summary>
        /// Called when player can interact with this object.
        /// Returns true if interaction is valid for current game state.
        /// </summary>
        public bool CanInteract()
        {
            var gm = Core.GameManager.Instance;
            if (gm == null) return false;

            Activity activity = Data.ActivityLibrary.GetByType(_activityType);
            if (activity == null) return false;

            DayConfig today = gm.CurrentDayConfig;
            if (today == null) return false;

            if (gm.CurrentDayMode == DayMode.FreeForm)
            {
                bool inPool = today.availableActivities != null &&
                              today.availableActivities.Any(a => a.activityID == activity.activityID);
                if (!inPool) return false;

                if (Execution.ActivityExecutor.Instance != null && Execution.ActivityExecutor.Instance.IsExecuting)
                    return false;

                // Use shared helper for availability (time, balance, day gates)
                var status = Data.ActivityStatusHelper.GetStatus(activity);
                return status == Data.ActivityStatus.Available || status == Data.ActivityStatus.LastDay;
            }

            // Tutorial
            if (today.slots == null || gm.CurrentSlot >= today.slots.Length) return false;

            if (Execution.ActivityExecutor.Instance != null && Execution.ActivityExecutor.Instance.IsExecuting)
                return false;

            return today.slots[gm.CurrentSlot].slotType == _slotType;
        }

        /// <summary>
        /// Executes the interaction - processes activity effects.
        /// </summary>
        public void Interact()
        {
            if (!CanInteract())
            {
                Debug.LogWarning($"Cannot interact with {gameObject.name} - wrong slot type or no active slot");
                return;
            }

            // Use THIS object's own activity (set via Inspector dropdown)
            Activity activity = Data.ActivityLibrary.GetByType(_activityType);

            if (activity == null)
            {
                Debug.LogError($"No activity found for {gameObject.name} - did you set _activityType in the Inspector?");
                return;
            }

            Debug.Log($"Interacting with {gameObject.name}: {activity.name}");

            Execution.ActivityExecutor.Instance.BeginActivity(activity, _sideEffects);
        }

        private void ProcessActivity(Activity activity)
        {
            var gm = Core.GameManager.Instance;

            // Deduct cost
            if (activity.cost > 0)
            {
                gm.DeductCost(activity.cost);
            }

            // Add income
            if (activity.income > 0)
            {
                gm.AddIncome(activity.income);
            }

            // Modify sanity
            if (activity.sanityDelta != 0)
            {
                gm.ModifySanity(activity.sanityDelta);
            }

            Debug.Log($"Activity '{activity.name}' completed: Cost £{activity.cost:F2}, Income £{activity.income:F2}, Sanity {activity.sanityDelta}");
        }

        public void SetHighlighted(bool highlighted)
        {
            _isHighlighted = highlighted;

            if (_highlightMaterial != null)
            {
                _highlightMaterial.color = highlighted ? _highlightColor : _originalColor;
            }
        }

        private void OnDrawGizmosSelected()
        {
            // Draw interaction radius in editor
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, _interactionRadius);
        }
    }
}
