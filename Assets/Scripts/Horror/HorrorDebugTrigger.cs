using UnityEngine;
using UnityEngine.InputSystem;
using LoopedIn.Data;

namespace LoopedIn.Horror
{
    /// <summary>
    /// Debug-only component for testing horror effects in Play mode without needing a full activity.
    /// Remove or disable before shipping.
    /// Uses the new Input System via keyboard polling.
    /// </summary>
    public class HorrorDebugTrigger : MonoBehaviour
    {
        [Header("Test Key (new Input System)")]
        [SerializeField] private Key _triggerKey = Key.H;

        [Header("Effect to Test")]
        [SerializeField] private ActivitySideEffect _testEffect = new ActivitySideEffect();

        private bool _wasPressed = false;
        private bool _invalidKeyWarned = false;

        private void Update()
        {
            if (Keyboard.current == null) return;

            // Guard against stale serialized KeyCode values that are out of range for Key enum
            if ((int)_triggerKey <= 0 || (int)_triggerKey >= (int)Key.OEM1)
            {
                if (!_invalidKeyWarned)
                {
                    Debug.LogWarning($"[HorrorDebugTrigger] Invalid key value {(int)_triggerKey}. Reset Trigger Key in Inspector.");
                    _invalidKeyWarned = true;
                }
                return;
            }

            bool pressed = Keyboard.current[_triggerKey].isPressed;

            if (pressed && !_wasPressed)
            {
                Debug.Log($"[HorrorDebugTrigger] Firing test effect: {_testEffect.type}");
                HorrorEffectRunner.Execute(_testEffect, this);
            }

            _wasPressed = pressed;
        }

        private void OnGUI()
        {
            GUI.Label(new Rect(10, 10, 300, 25), $"[Horror Debug] Press {_triggerKey} to fire: {_testEffect.type}");
        }
    }
}
