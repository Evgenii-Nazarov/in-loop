using System.Collections;
using UnityEngine;
using TMPro;
using StarterAssets;
using LoopedIn.Core;

namespace LoopedIn.UI
{
    public class DayTransitionUI : MonoBehaviour
    {
        [Header("Panel")]
        [SerializeField] private CanvasGroup _panel;

        [Header("Text")]
        [SerializeField] private TextMeshProUGUI _dayText;

        [Header("Timing")]
        [SerializeField] private float _typingSpeed = 0.06f;
        [SerializeField] private float _holdDuration = 1.5f;
        [SerializeField] private float _fadeOutDuration = 1.0f;

        [Header("Audio")]
        [SerializeField] private AudioSource _audioSource;
        [SerializeField] private AudioClip _transitionSound;

        [Header("Player")]
        [SerializeField] private FirstPersonController _playerController;

        private bool _isPlaying;

        private void Start()
        {
            if (_panel != null)
            {
                _panel.alpha = 0f;
                _panel.interactable = false;
                _panel.blocksRaycasts = false;
            }

            if (_dayText != null)
                _dayText.text = string.Empty;

            if (GameManager.Instance != null)
                GameManager.Instance.OnDayTransitionStarted += HandleDayTransitionStarted;
            else
                Debug.LogError("DayTransitionUI: GameManager.Instance is NULL in Start!");
        }

        private void OnDestroy()
        {
            if (GameManager.Instance != null)
                GameManager.Instance.OnDayTransitionStarted -= HandleDayTransitionStarted;
        }

        private void HandleDayTransitionStarted(int newDay)
        {
            if (_isPlaying) return;
            _isPlaying = true;
            StartCoroutine(TransitionSequence(newDay));
        }

        private IEnumerator TransitionSequence(int newDay)
        {
            // Lock player
            if (_playerController != null)
            {
                _playerController.MovementLocked = true;
                _playerController.LookLocked = true;
            }

            // Instant black — before first yield so it happens in the same call frame as AdvanceDay
            if (_panel != null)
            {
                _panel.alpha = 1f;
                _panel.blocksRaycasts = true;
            }

            if (_dayText != null)
                _dayText.text = string.Empty;

            // Let the engine flush state changes (OnDayChanged, TodoList refresh, etc.) behind the black screen
            yield return null;

            // Optional transition sound
            if (_audioSource != null && _transitionSound != null)
                _audioSource.PlayOneShot(_transitionSound);

            // Typewrite "Day X"
            if (_dayText != null)
                yield return StartCoroutine(Typewrite(_dayText, $"Day {newDay}"));

            // Hold
            yield return new WaitForSecondsRealtime(_holdDuration);

            // Fade out
            if (_panel != null)
            {
                float elapsed = 0f;
                while (elapsed < _fadeOutDuration)
                {
                    elapsed += Time.unscaledDeltaTime;
                    _panel.alpha = Mathf.Clamp01(1f - elapsed / _fadeOutDuration);
                    yield return null;
                }
                _panel.alpha = 0f;
                _panel.blocksRaycasts = false;
            }

            // Unlock player
            if (_playerController != null)
            {
                _playerController.MovementLocked = false;
                _playerController.LookLocked = false;
            }

            _isPlaying = false;
        }

        private IEnumerator Typewrite(TextMeshProUGUI label, string text)
        {
            label.text = string.Empty;
            foreach (char c in text)
            {
                label.text += c;
                yield return new WaitForSecondsRealtime(_typingSpeed);
            }
        }
    }
}
