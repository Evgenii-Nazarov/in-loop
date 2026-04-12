using System.Collections;
using System.Text;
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
    public class GameOverUI : MonoBehaviour
    {
        [Header("Panel")]
        [SerializeField] private CanvasGroup _panel;
        [SerializeField] private float _fadeInDuration = 1.5f;

        [Header("Text Lines")]
        [SerializeField] private TextMeshProUGUI[] _lineTexts;
        [SerializeField]
        private string[] _lineStrings =
        {
            "The shadows consumed you.",
            "Reality fractured.",
            "You couldn't take it anymore."
        };
        [SerializeField] private float _typingSpeed = 0.04f;
        [SerializeField] private float _lineDelay = 0.8f;
        [SerializeField] private int _glitchIterations = 4;

        [Header("Audio")]
        [SerializeField] private AudioSource _musicSource;
        [SerializeField] private AudioClip _gameOverMusic;

        [Header("Camera Shake")]
        [SerializeField] private CinemachineImpulseSource _impulseSource;
        [SerializeField] private float _impulseForce = 1.5f;

        [Header("Screamer")]
        [SerializeField] private GameObject _screamerPrefab;
        [SerializeField] private float _screamerDelay = 0.2f;
        [SerializeField] private float _screamerDuration = 1.0f;

        [Header("Player")]
        [SerializeField] private FirstPersonController _playerController;

        [Header("Button")]
        [SerializeField] private Button _restartButton;

        private bool _triggered;
        private bool _sequenceComplete;

        private static readonly char[] GlitchChars =
            "!@#$%^&*<>?/\\|[]{}~`0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz"
            .ToCharArray();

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

            if (_restartButton != null)
            {
                _restartButton.gameObject.SetActive(false);
                _restartButton.onClick.AddListener(OnRestartClicked);
            }

            if (GameManager.Instance != null)
                GameManager.Instance.OnGameLost += HandleGameLost;
            else
                Debug.LogError("GameOverUI: GameManager.Instance is NULL in Start!");
        }

        private void Update()
        {
            if (_sequenceComplete)
            {
                var kb = Keyboard.current;
                if (kb != null && (kb.enterKey.wasPressedThisFrame || kb.spaceKey.wasPressedThisFrame))
                    OnRestartClicked();
            }
        }

        private void OnDestroy()
        {
            if (GameManager.Instance != null)
                GameManager.Instance.OnGameLost -= HandleGameLost;

            if (_restartButton != null)
                _restartButton.onClick.RemoveListener(OnRestartClicked);
        }

        private void HandleGameLost()
        {
            if (_triggered) return;
            _triggered = true;
            StartCoroutine(GameOverSequence());
        }

        private IEnumerator GameOverSequence()
        {
            if (_playerController != null)
            {
                _playerController.MovementLocked = true;
                _playerController.LookLocked = true;
                _playerController.enabled = false;
            }

            if (_screamerPrefab != null)
            {
                yield return new WaitForSecondsRealtime(_screamerDelay);
                GameObject screamer = Instantiate(_screamerPrefab);
                yield return new WaitForSecondsRealtime(_screamerDuration);
                Destroy(screamer);
            }
            else
            {
                yield return new WaitForSecondsRealtime(_screamerDelay);
            }

            if (_impulseSource != null)
                _impulseSource.GenerateImpulseWithForce(_impulseForce);

            if (_musicSource != null && _gameOverMusic != null)
            {
                _musicSource.clip = _gameOverMusic;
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
                yield return StartCoroutine(GlitchTypewriter(_lineTexts[i], _lineStrings[i]));
                yield return new WaitForSecondsRealtime(_lineDelay);
            }

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            _sequenceComplete = true;
            if (_restartButton != null)
            {
                if (_panel != null)
                    _panel.interactable = true;

                _restartButton.gameObject.SetActive(true);
            }
        }

        private IEnumerator GlitchTypewriter(TextMeshProUGUI label, string line)
        {
            StringBuilder sb = new StringBuilder();
            label.text = string.Empty;

            foreach (char c in line)
            {
                if (char.IsWhiteSpace(c))
                {
                    sb.Append(c);
                    label.text = sb.ToString();
                    continue;
                }

                for (int g = 0; g < _glitchIterations; g++)
                {
                    label.text = sb.ToString() + GlitchChars[Random.Range(0, GlitchChars.Length)];
                    yield return new WaitForSecondsRealtime(_typingSpeed * 0.35f);
                }

                sb.Append(c);
                label.text = sb.ToString();
                yield return new WaitForSecondsRealtime(_typingSpeed);
            }
        }

        private void OnRestartClicked()
        {
            if (GameManager.Instance != null)
                GameManager.Instance.ResetGameState();

            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}