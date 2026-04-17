using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using LoopedIn.Data;

namespace LoopedIn.Interaction
{
    /// <summary>
    /// Manages player interactions with objects.
    /// Handles raycasting, E key detection, and prompt UI.
    /// </summary>
    public class InteractionManager : MonoBehaviour
    {
        // Input Actions
        private InputSystem_Actions _inputActions;

        [Header("Raycast Settings")]
        [SerializeField] private Camera _playerCamera;
        [SerializeField] private float _interactionDistance = 3f;
        [SerializeField] private LayerMask _interactableLayer;

        [Header("UI References")]
        [SerializeField] private GameObject _promptPanel;
        [SerializeField] private TextMeshProUGUI _promptText;

        private InteractableObject _currentInteractable;

        public bool IsLookingAtInteractable => _currentInteractable != null;

        private bool TryResolvePlayerCamera()
        {
            if (_playerCamera != null)
                return true;

            _playerCamera = Camera.main;
            if (_playerCamera != null)
                return true;

            GameObject mainCameraObject = GameObject.Find("Main Camera");
            if (mainCameraObject != null)
            {
                _playerCamera = mainCameraObject.GetComponent<Camera>();
                if (_playerCamera != null)
                    return true;
            }

            _playerCamera = FindFirstObjectByType<Camera>();
            return _playerCamera != null;
        }

        private void Awake()
        {
            // Initialize input actions
            _inputActions = new InputSystem_Actions();
        }

        private void OnEnable()
        {
            if (_inputActions == null)
                _inputActions = new InputSystem_Actions();

            _inputActions.Player.Interact.performed += OnInteract;
            _inputActions.Player.Enable();
        }

        private void OnDisable()
        {
            if (_inputActions != null)
            {
                _inputActions.Player.Interact.performed -= OnInteract;
                _inputActions.Player.Disable();
            }
        }

        private void Start()
        {
            // Auto-assign main camera if not set
            if (_playerCamera == null)
            {
                TryResolvePlayerCamera();
            }

            Debug.Log($"InteractionManager initialized. Camera: {(_playerCamera != null ? _playerCamera.name : "NULL")}, Layer: {_interactableLayer.value}");

            // Hide prompt initially
            if (_promptPanel != null)
            {
                _promptPanel.SetActive(false);
            }
        }

        private void Update()
        {
            // Suppress interaction while Activity Guide is open
            if (LoopedIn.UI.ActivityGuideUI.IsOpen)
            {
                if (_currentInteractable != null)
                {
                    _currentInteractable.SetHighlighted(false);
                    _currentInteractable = null;
                    HidePrompt();
                }
                return;
            }

            // Suppress interaction while an activity is executing
            if (Execution.ActivityExecutor.Instance != null && Execution.ActivityExecutor.Instance.IsExecuting)
            {
                if (_currentInteractable != null)
                {
                    _currentInteractable.SetHighlighted(false);
                    _currentInteractable = null;
                    HidePrompt();
                }
                return;
            }

            CheckForInteractable();
        }

        private void CheckForInteractable()
        {
            if (!TryResolvePlayerCamera())
            {
                Debug.LogWarning("InteractionManager: Player Camera is null!");
                return;
            }

            // Raycast from center of screen
            Ray ray = _playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
            RaycastHit hit;

            // DEBUG: Draw visible raycast in Scene view (green if hit, red if miss)
            bool raycastHit = Physics.Raycast(ray, out hit, _interactionDistance, _interactableLayer);
            if (raycastHit)
            {
                Debug.DrawLine(ray.origin, hit.point, Color.green);
            }
            else
            {
                Debug.DrawRay(ray.origin, ray.direction * _interactionDistance, Color.red);
            }

            InteractableObject newInteractable = null;

            if (raycastHit)
            {
                newInteractable = hit.collider.GetComponent<InteractableObject>();

                if (newInteractable != null)
                {
                    // Debug.Log($"Found InteractableObject on {newInteractable.gameObject.name}, CanInteract: {newInteractable.CanInteract()}");
                }

                // Check if this is a valid interaction target
                if (newInteractable != null && !newInteractable.CanInteract())
                {
                    newInteractable = null; // Invalid target
                }
            }

            // Update current interactable
            if (newInteractable != _currentInteractable)
            {
                // Clear previous highlight
                if (_currentInteractable != null)
                {
                    _currentInteractable.SetHighlighted(false);
                }

                _currentInteractable = newInteractable;

                // Apply new highlight
                if (_currentInteractable != null)
                {
                    _currentInteractable.SetHighlighted(true);
                    ShowPrompt(_currentInteractable.InteractionPrompt);
                }
                else
                {
                    HidePrompt();
                }
            }
        }

        private void OnInteract(InputAction.CallbackContext context)
        {
            if (_currentInteractable != null)
            {
                _currentInteractable.Interact();

                // Clear interactable after interaction (forces new raycast)
                _currentInteractable.SetHighlighted(false);
                _currentInteractable = null;
                HidePrompt();
            }
        }

        private void ShowPrompt(string message)
        {
            if (_promptPanel == null || _promptText == null)
                return;

            _promptPanel.SetActive(true);
            _promptText.text = message;
        }

        private void HidePrompt()
        {
            if (_promptPanel == null)
                return;

            _promptPanel.SetActive(false);
        }

        // Optional: Visual debug in editor
        private void OnDrawGizmos()
        {
            if (_playerCamera == null)
                return;

            Ray ray = _playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
            Gizmos.color = _currentInteractable != null ? Color.green : Color.red;
            Gizmos.DrawRay(ray.origin, ray.direction * _interactionDistance);
        }
    }
}
