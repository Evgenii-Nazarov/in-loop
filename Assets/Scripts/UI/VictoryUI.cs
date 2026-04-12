using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using TMPro;
using Cinemachine;
using StarterAssets;
using LoopedIn.Core;

namespace LoopedIn.UI
{
    public class VictoryUI : MonoBehaviour
    {
        [Header("Panel")]
        [SerializeField] private CanvasGroup _panel;
        [SerializeField] private float _fadeInDuration = 2.0f;

        [Header("Text Lines")]
        [SerializeField] private TextMeshProUGUI[] _lineTexts;
        [SerializeField]
        private string[] _lineStrings =
        {
            "You survived the week.",
            "\u00A3700 earned. Rent is paid.",
            "But the room still whispers."
        };
        [SerializeField] private float _typingSpeed = 0.05f;
        [SerializeField] private float _lineDelay = 1.0f;

        [Header("Audio")]
        [SerializeField] private AudioSource _musicSource;
        [SerializeField] private AudioClip _victoryMusic;

        [Header("Camera")]
        [SerializeField] private CinemachineVirtualCamera _victoryCam;
        [SerializeField] private float _cameraBlendDelay = 0.3f;

        [Header("Player")]
        [SerializeField] private FirstPersonController _playerController;

        [Header("Button")]
        [SerializeField] private Button _continueButton;

        private bool _triggered;
        private bool _sequenceComplete;
        private int _originalCamPriority;

        private void Start()
        {
            if (_panel != null)
            {
                _panel.alpha = 0f;
                _panel.interactable = false;
                _panel.blocksRaycasts = false;
            }

            if (_lineTexts != null)
            {
                foreach (TextMeshProUGUI label in _lineTexts)
                {
                    if (label != null)
                        label.text = string.Empty;
                }
            }

            if (_victoryCam != null)
                _originalCamPriority = _victoryCam.Priority;

            if (_continueButton != null)
            {
                _continueButton.gameObject.SetActive(false);
                _continueButton.onClick.AddListener(OnContinueClicked);
            }

            if (GameManager.Instance != null)
                GameManager.Instance.OnGameWon += HandleGameWon;
            else
                Debug.LogError("VictoryUI: GameManager.Instance is NULL in Start!");
        }

        private void Update()
        {
            if (_sequenceComplete)
            {
                var kb = Keyboard.current;
                if (kb != null && (kb.enterKey.wasPressedThisFrame || kb.spaceKey.wasPressedThisFrame))
                    OnContinueClicked();
            }
        }

        private void OnDestroy()
        {
            if (GameManager.Instance != null)
                GameManager.Instance.OnGameWon -= HandleGameWon;

            if (_continueButton != null)
                _continueButton.onClick.RemoveListener(OnContinueClicked);
        }

        private void HandleGameWon()
        {
            if (_triggered) return;
            _triggered = true;
            StartCoroutine(VictorySequence());
        }

        private IEnumerator VictorySequence()
        {
            if (_playerController != null)
            {
                _playerController.MovementLocked = true;
                _playerController.LookLocked = true;
                _playerController.enabled = false;
            }

            if (_victoryCam != null)
                _victoryCam.Priority = 20;

            yield return new WaitForSecondsRealtime(_cameraBlendDelay);

            if (_musicSource != null && _victoryMusic != null)
            {
                _musicSource.clip = _victoryMusic;
                _musicSource.loop = false;
                _musicSource.Play();
            }

            if (_panel != null)
            {
                _panel.blocksRaycasts = true;
                float elapsed = 0f;
                while (elapsed < _fadeInDuration)
                {
                    elapsed += Time.unscaledDeltaTime;
                    _panel.alpha = Mathf.Clamp01(elapsed / _fadeInDuration);
                    yield return null;
                }
                _panel.alpha = 1f;
            }

            int count = Mathf.Min(
                _lineTexts != null ? _lineTexts.Length : 0,
                _lineStrings != null ? _lineStrings.Length : 0);

            for (int i = 0; i < count; i++)
            {
                if (_lineTexts[i] == null) continue;
                yield return StartCoroutine(CleanTypewriter(_lineTexts[i], _lineStrings[i]));
                yield return new WaitForSecondsRealtime(_lineDelay);
            }

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            _sequenceComplete = true;
            if (_continueButton != null)
            {
                if (_panel != null)
                    _panel.interactable = true;

                _continueButton.gameObject.SetActive(true);
            }
        }

        private IEnumerator CleanTypewriter(TextMeshProUGUI label, string line)
        {
            label.text = string.Empty;
            foreach (char c in line)
            {
                label.text += c;
                yield return new WaitForSecondsRealtime(_typingSpeed);
            }
        }

        private void OnContinueClicked()
        {
            if (_victoryCam != null)
                _victoryCam.Priority = _originalCamPriority;

            if (GameManager.Instance != null)
                GameManager.Instance.ResetGameState();

            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}