using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using LoopedIn.Core;

namespace LoopedIn.Horror
{
    /// <summary>
    /// Manages horror events for MVP Week 1.
    /// Triggers 2 scripted events: Day 5 flicker, Day 6 shadow figure.
    /// </summary>
    public class HorrorEventManager : MonoBehaviour
    {
        public static HorrorEventManager Instance { get; private set; }

        // Input Actions
        private InputSystem_Actions _inputActions;

        [Header("Event Settings")]
        [SerializeField] private Light _mainLight;
        [SerializeField] private GameObject _shadowFigurePrefab;
        [SerializeField] private Transform _shadowSpawnPoint;

        [Header("Audio")]
        [SerializeField] private AudioSource _horrorAudioSource;
        [SerializeField] private AudioClip _flickerSound;
        [SerializeField] private AudioClip _shadowSound;

        private bool _day5EventTriggered = false;
        private bool _day6EventTriggered = false;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);

            // Initialize input actions
            _inputActions = new InputSystem_Actions();
        }

        private void OnEnable()
        {
            if (_inputActions == null)
                _inputActions = new InputSystem_Actions();

            _inputActions.Player.DebugTriggerFlicker.performed += OnDebugTriggerFlicker;
            _inputActions.Player.DebugTriggerShadow.performed += OnDebugTriggerShadow;
            _inputActions.Player.Enable();

            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnDayChanged += HandleDayChanged;
            }
        }

        private void OnDisable()
        {
            if (_inputActions != null)
            {
                _inputActions.Player.DebugTriggerFlicker.performed -= OnDebugTriggerFlicker;
                _inputActions.Player.DebugTriggerShadow.performed -= OnDebugTriggerShadow;
                _inputActions.Player.Disable();
            }

            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnDayChanged -= HandleDayChanged;
            }
        }

        private void HandleDayChanged(int newDay)
        {
            // Check which event to trigger
            switch (newDay)
            {
                case 5:
                    if (!_day5EventTriggered)
                    {
                        StartCoroutine(TriggerLightFlickerEvent());
                        _day5EventTriggered = true;
                    }
                    break;

                case 6:
                    if (!_day6EventTriggered)
                    {
                        StartCoroutine(TriggerShadowFigureEvent());
                        _day6EventTriggered = true;
                    }
                    break;
            }
        }

        #region Day 5: Light Flicker Event

        /// <summary>
        /// Day 5 Event: Lights flicker rapidly, player loses 10 sanity.
        /// </summary>
        private IEnumerator TriggerLightFlickerEvent()
        {
            Debug.Log("Horror Event: Light Flicker");

            // Wait a few seconds into the day
            yield return new WaitForSeconds(3f);

            // Play sound
            if (_horrorAudioSource != null && _flickerSound != null)
            {
                _horrorAudioSource.PlayOneShot(_flickerSound);
            }

            // Flicker lights
            if (_mainLight != null)
            {
                float originalIntensity = _mainLight.intensity;

                for (int i = 0; i < 8; i++)
                {
                    _mainLight.intensity = originalIntensity * 0.1f;
                    yield return new WaitForSeconds(0.1f);
                    _mainLight.intensity = originalIntensity;
                    yield return new WaitForSeconds(0.15f);
                }

                // Ensure light is back to normal
                _mainLight.intensity = originalIntensity;
            }

            // Sanity penalty
            GameManager.Instance.ModifySanity(-10);

            Debug.Log("Light flicker event complete - 10 sanity lost");
        }

        #endregion

        #region Day 6: Shadow Figure Event

        /// <summary>
        /// Day 6 Event: Shadow figure appears briefly in corner, player loses 15 sanity.
        /// </summary>
        private IEnumerator TriggerShadowFigureEvent()
        {
            Debug.Log("Horror Event: Shadow Figure");

            // Wait a few seconds into the day
            yield return new WaitForSeconds(5f);

            // Play sound
            if (_horrorAudioSource != null && _shadowSound != null)
            {
                _horrorAudioSource.PlayOneShot(_shadowSound);
            }

            // Spawn shadow figure
            GameObject shadowFigure = null;

            if (_shadowFigurePrefab != null && _shadowSpawnPoint != null)
            {
                shadowFigure = Instantiate(_shadowFigurePrefab, _shadowSpawnPoint.position, _shadowSpawnPoint.rotation);

                // Fade in
                StartCoroutine(FadeShadowFigure(shadowFigure, 0f, 1f, 1f));
            }

            // Wait for player to notice
            yield return new WaitForSeconds(3f);

            // Fade out
            if (shadowFigure != null)
            {
                StartCoroutine(FadeShadowFigure(shadowFigure, 1f, 0f, 1f));
                yield return new WaitForSeconds(1f);
                Destroy(shadowFigure);
            }

            // Sanity penalty
            GameManager.Instance.ModifySanity(-15);

            Debug.Log("Shadow figure event complete - 15 sanity lost");
        }

        private IEnumerator FadeShadowFigure(GameObject shadowFigure, float startAlpha, float endAlpha, float duration)
        {
            if (shadowFigure == null)
                yield break;

            Renderer renderer = shadowFigure.GetComponent<Renderer>();
            if (renderer == null)
                yield break;

            Material material = renderer.material;
            Color startColor = material.color;
            startColor.a = startAlpha;

            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;

                Color newColor = material.color;
                newColor.a = Mathf.Lerp(startAlpha, endAlpha, t);
                material.color = newColor;

                yield return null;
            }

            // Ensure final alpha is set
            Color finalColor = material.color;
            finalColor.a = endAlpha;
            material.color = finalColor;
        }

        #endregion

        #region Debug Controls

        private void OnDebugTriggerFlicker(InputAction.CallbackContext context)
        {
            Debug.Log("F5: Trigger light flicker");
            StartCoroutine(TriggerLightFlickerEvent());
        }

        private void OnDebugTriggerShadow(InputAction.CallbackContext context)
        {
            Debug.Log("F6: Trigger shadow figure");
            StartCoroutine(TriggerShadowFigureEvent());
        }

        #endregion
    }
}
