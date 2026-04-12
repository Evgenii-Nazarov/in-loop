using UnityEngine;
using StarterAssets;
using LoopedIn.Data;

namespace LoopedIn.Interaction
{
    /// <summary>
    /// Locks player horizontal movement for the duration of any activity execution.
    /// Add to the Player GameObject alongside FirstPersonController.
    /// Gravity still applies while locked (player won't float).
    /// </summary>
    public class PlayerMovementLocker : MonoBehaviour
    {
        private FirstPersonController _fpc;

        private void Start()
        {
            _fpc = GetComponent<FirstPersonController>();

            var executor = Execution.ActivityExecutor.Instance;
            if (executor != null)
            {
                executor.OnActivityStarted += OnActivityStarted;
                executor.OnActivityCompleted += OnActivityCompleted;
            }
        }

        private void OnDestroy()
        {
            var executor = Execution.ActivityExecutor.Instance;
            if (executor != null)
            {
                executor.OnActivityStarted -= OnActivityStarted;
                executor.OnActivityCompleted -= OnActivityCompleted;
            }
        }

        private void OnActivityStarted(Activity activity, float duration)
        {
            if (_fpc != null) _fpc.MovementLocked = true;
        }

        private void OnActivityCompleted(Activity activity)
        {
            if (_fpc != null) _fpc.MovementLocked = false;
        }
    }
}
