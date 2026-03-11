using UnityEngine;
using LoopedIn.Data;

namespace LoopedIn.Interaction
{
    /// <summary>
    /// Component attached to interactable objects in the scene (tap, coffee maker, fridge, laptop, TV, sofa).
    /// Defines which slot type this object completes and what activity it performs.
    /// </summary>
    public class InteractableObject : MonoBehaviour
    {
        [Header("Interaction Config")]
        [SerializeField] private SlotType _slotType;
        [SerializeField] private string _interactionPrompt = "Press E to interact";
        [SerializeField] private float _interactionRadius = 2f;

        [Header("Visual Feedback")]
        [SerializeField] private Renderer _highlightRenderer;
        [SerializeField] private Color _highlightColor = Color.yellow;
        private Color _originalColor;
        private Material _highlightMaterial;

        private bool _isHighlighted = false;

        public SlotType SlotType => _slotType;
        public string InteractionPrompt => _interactionPrompt;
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

        /// <summary>
        /// Called when player can interact with this object.
        /// Returns true if interaction is valid for current game state.
        /// </summary>
        public bool CanInteract()
        {
            if (Core.GameManager.Instance == null)
                return false;

            // Get current slot from GameManager
            UI.TodoSlot currentSlot = FindFirstObjectByType<UI.TodoListUI>()?.GetCurrentSlot();

            if (currentSlot == null)
                return false;

            // Check if this object matches the current slot type
            return currentSlot.GetSlotType() == _slotType;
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

            // Get current activity
            UI.TodoSlot currentSlot = FindFirstObjectByType<UI.TodoListUI>()?.GetCurrentSlot();
            Activity activity = currentSlot?.GetActivity();

            if (activity == null)
            {
                Debug.LogError("No activity found for current slot!");
                return;
            }

            Debug.Log($"Interacting with {gameObject.name}: {activity.name}");

            // Process activity effects
            ProcessActivity(activity);

            // Mark slot as complete
            Core.GameManager.Instance.CompleteCurrentSlot();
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
