using System.Collections;
using UnityEngine;
using UnityEngine.Video;
using StarterAssets;
using LoopedIn.Data;

namespace LoopedIn.Interaction
{
    /// <summary>
    /// Cinematic sequence for any sit-down activity.
    /// Start: rotates player toward object, lowers camera (sit), optionally starts VideoPlayer.
    /// End:   optionally stops VideoPlayer, raises camera back (stand).
    /// Look is locked during transitions only; free while seated.
    /// Add alongside any InteractableObject and set _targetActivity in the Inspector.
    /// </summary>
    public class ActivityCinematic : MonoBehaviour
    {
        [Header("Activity")]
        [SerializeField] private ActivityType _targetActivity = ActivityType.WatchTV;

        [Header("Player References")]
        [Tooltip("Player root GameObject (has CharacterController + FirstPersonController)")]
        [SerializeField] private Transform _playerRoot;
        [Tooltip("CinemachineCameraTarget child object inside the Player")]
        [SerializeField] private Transform _cameraTarget;

        [Header("Sit Cinematic")]
        [Tooltip("How much to lower the camera target (negative = down). Tune to match sofa height.")]
        [SerializeField] private float _sitHeightOffset = -0.8f;
        [SerializeField] private float _transitionDuration = 0.6f;
        [Tooltip("Optional: a Transform on the TV screen to aim the camera at. Leave empty to skip pitch adjustment.")]
        [SerializeField] private Transform _screenTarget;

        [Header("Sofa Position")]
        [Tooltip("Optional: teleport player here when sitting down. Rotate this transform to face AWAY from the TV — used for the stand-up exit direction too.")]
        [SerializeField] private Transform _sofaTransform;

        [Header("Exit Position")]
        [Tooltip("Optional: teleport player here when standing up after the activity. Rotate this transform to set the facing direction on exit.")]
        [SerializeField] private Transform _exitTransform;

        [Header("TV Playback")]
        [SerializeField] private VideoPlayer _videoPlayer;

        [Header("TV Ambient Audio (optional)")]
        [SerializeField] private AudioSource _audioSource;
        [SerializeField] private AudioClip _tvAmbientSound;

        private FirstPersonController _fpc;
        private Vector3 _cameraOriginalLocalPos;
        private int _targetActivityID = -1;
        private bool _isActive;
        private float _startPitch;

        private void Start()
        {
            _fpc = _playerRoot != null ? _playerRoot.GetComponent<FirstPersonController>() : null;

            if (_cameraTarget != null)
                _cameraOriginalLocalPos = _cameraTarget.localPosition;

            var activity = ActivityLibrary.GetByType(_targetActivity);
            if (activity != null) _targetActivityID = activity.activityID;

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
            if (activity.activityID != _targetActivityID) return;
            _isActive = true;
            StartCoroutine(SitDown());
        }

        private void OnActivityCompleted(Activity activity)
        {
            if (!_isActive) return;
            if (activity.activityID != _targetActivityID) return;
            _isActive = false;
            StartCoroutine(StandUp());
        }

        private IEnumerator SitDown()
        {
            // Teleport player to sofa before the rotation/lower animation
            if (_sofaTransform != null)
            {
                var cc = _playerRoot.GetComponent<CharacterController>();
                if (cc != null) cc.enabled = false;
                _playerRoot.position = _sofaTransform.position;
                if (cc != null) cc.enabled = true;
            }

            // Lock look for the automated rotation/lower
            if (_fpc != null) _fpc.LookLocked = true;

            // Save current pitch so we can restore it on stand-up
            _startPitch = _fpc != null ? _fpc.CinemachineTargetPitch : 0f;

            // Target: face the TV (yaw only, ignore height difference)
            Vector3 dir = transform.position - _playerRoot.position;
            dir.y = 0f;
            Quaternion targetRotation = Quaternion.LookRotation(dir.normalized);

            Quaternion startRotation = _playerRoot.rotation;
            Quaternion startCamRotation = _cameraTarget.localRotation;
            Vector3 startCamPos = _cameraTarget.localPosition;
            Vector3 targetCamPos = _cameraOriginalLocalPos + new Vector3(0f, _sitHeightOffset, 0f);

            // Calculate target pitch toward the screen point
            float targetPitch = _startPitch;
            if (_screenTarget != null)
            {
                Vector3 camWorldPos = _playerRoot.TransformPoint(targetCamPos);
                Vector3 toScreen = _screenTarget.position - camWorldPos;
                float horizontal = new Vector2(toScreen.x, toScreen.z).magnitude;
                targetPitch = -Mathf.Atan2(toScreen.y, horizontal) * Mathf.Rad2Deg;
                targetPitch = Mathf.Clamp(targetPitch, -90f, 90f);
            }
            Quaternion targetCamRotation = Quaternion.Euler(targetPitch, 0f, 0f);

            float elapsed = 0f;
            while (elapsed < _transitionDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.SmoothStep(0f, 1f, elapsed / _transitionDuration);

                _playerRoot.rotation = Quaternion.Slerp(startRotation, targetRotation, t);
                _cameraTarget.localPosition = Vector3.Lerp(startCamPos, targetCamPos, t);
                _cameraTarget.localRotation = Quaternion.Slerp(startCamRotation, targetCamRotation, t);

                yield return null;
            }

            _playerRoot.rotation = targetRotation;
            _cameraTarget.localPosition = targetCamPos;
            _cameraTarget.localRotation = targetCamRotation;

            // Sync FPC's internal pitch so mouse look doesn't snap on first move
            if (_fpc != null) _fpc.CinemachineTargetPitch = targetPitch;

            // Unlock look — player can freely look around while watching
            if (_fpc != null) _fpc.LookLocked = false;

            // Start playback
            if (_videoPlayer != null) _videoPlayer.Play();
            if (_audioSource != null && _tvAmbientSound != null)
            {
                _audioSource.clip = _tvAmbientSound;
                _audioSource.loop = true;
                _audioSource.Play();
            }
        }

        private IEnumerator StandUp()
        {
            // Stop TV immediately
            if (_videoPlayer != null) _videoPlayer.Stop();
            if (_audioSource != null) _audioSource.Stop();

            // Lock look during stand-up
            if (_fpc != null) _fpc.LookLocked = true;

            Vector3 startCamPos = _cameraTarget.localPosition;
            Vector3 startRootPos = _playerRoot.position;
            Quaternion startRootRot = _playerRoot.rotation;

            // Determine exit position and facing
            Transform exitRef = _exitTransform != null ? _exitTransform : _sofaTransform;
            Vector3 targetRootPos = exitRef != null ? exitRef.position : startRootPos;
            Quaternion targetRootRot = exitRef != null
                ? Quaternion.Euler(0f, exitRef.eulerAngles.y, 0f)
                : startRootRot;

            // Disable CharacterController so we can smoothly move the root transform
            var cc = _playerRoot.GetComponent<CharacterController>();
            if (cc != null) cc.enabled = false;

            float elapsed = 0f;
            while (elapsed < _transitionDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.SmoothStep(0f, 1f, elapsed / _transitionDuration);

                _cameraTarget.localPosition = Vector3.Lerp(startCamPos, _cameraOriginalLocalPos, t);
                _playerRoot.position = Vector3.Lerp(startRootPos, targetRootPos, t);
                _playerRoot.rotation = Quaternion.Slerp(startRootRot, targetRootRot, t);

                yield return null;
            }

            _cameraTarget.localPosition = _cameraOriginalLocalPos;
            _playerRoot.position = targetRootPos;
            _playerRoot.rotation = targetRootRot;

            if (cc != null) cc.enabled = true;

            // Reset pitch so camera faces straight ahead
            if (_fpc != null) _fpc.CinemachineTargetPitch = 0f;
            _cameraTarget.localRotation = Quaternion.identity;

            // Unlock look — full control restored (movement re-enabled by PlayerMovementLocker)
            if (_fpc != null) _fpc.LookLocked = false;
        }
    }
}
