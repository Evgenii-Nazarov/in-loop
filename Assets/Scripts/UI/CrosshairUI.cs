using UnityEngine;
using UnityEngine.UI;
using LoopedIn.Core;
using LoopedIn.Execution;
using LoopedIn.Interaction;

namespace LoopedIn.UI
{
    public class CrosshairUI : MonoBehaviour
    {
        [SerializeField] private Image _dot;
        [SerializeField] private Color _defaultColor = new Color(1f, 1f, 1f, 0.7f);
        [SerializeField] private Color _targetColor  = new Color(0.4f, 1f, 0.4f, 0.9f);

        private InteractionManager _interactionManager;
        private bool _gameEnded;

        private void Start()
        {
            _interactionManager = FindFirstObjectByType<InteractionManager>();

            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnGameWon  += OnGameEnded;
                GameManager.Instance.OnGameLost += OnGameEnded;
            }
        }

        private void OnDestroy()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnGameWon  -= OnGameEnded;
                GameManager.Instance.OnGameLost -= OnGameEnded;
            }
        }

        private void OnGameEnded() => _gameEnded = true;

        private void Update()
        {
            bool executing = ActivityExecutor.Instance != null && ActivityExecutor.Instance.IsExecuting;
            bool show = !_gameEnded && !ActivityGuideUI.IsOpen && !executing;

            _dot.enabled = show;

            if (show)
            {
                bool onTarget = _interactionManager != null && _interactionManager.IsLookingAtInteractable;
                _dot.color = onTarget ? _targetColor : _defaultColor;
            }
        }
    }
}
