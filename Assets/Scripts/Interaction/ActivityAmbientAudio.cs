using UnityEngine;
using LoopedIn.Data;

namespace LoopedIn.Interaction
{
    /// <summary>
    /// Plays a looping audio clip for the duration of a specific activity.
    /// Add alongside InteractableObject. Configure _targetActivity in Inspector.
    /// </summary>
    public class ActivityAmbientAudio : MonoBehaviour
    {
        [SerializeField] private ActivityType _targetActivity;
        [SerializeField] private AudioSource _audioSource;
        [SerializeField] private AudioClip _loopingClip;

        private int _targetActivityID = -1;

        private void Start()
        {
            var target = ActivityLibrary.GetByType(_targetActivity);
            if (target != null) _targetActivityID = target.activityID;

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
            if (_audioSource == null || _loopingClip == null) return;

            _audioSource.clip = _loopingClip;
            _audioSource.loop = true;
            _audioSource.Play();
        }

        private void OnActivityCompleted(Activity activity)
        {
            if (activity.activityID != _targetActivityID) return;
            if (_audioSource != null) _audioSource.Stop();
        }
    }
}
