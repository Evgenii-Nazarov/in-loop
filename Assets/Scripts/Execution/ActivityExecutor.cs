using System;
using System.Collections;
using System.Linq;
using UnityEngine;
using LoopedIn.Data;
using LoopedIn.Horror;

namespace LoopedIn.Execution
{
    /// <summary>
    /// Singleton MonoBehaviour that runs timed activity execution.
    /// Add this component to the GameManagers GameObject in the scene.
    /// </summary>
    public class ActivityExecutor : MonoBehaviour
    {
        public static ActivityExecutor Instance { get; private set; }

        [SerializeField] private float _secondsPerGameMinute = 0.25f;

        public bool IsExecuting { get; private set; }

        public event Action<Activity, float> OnActivityStarted;
        public event Action<float> OnActivityProgress;
        public event Action<Activity> OnActivityCompleted;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        public void BeginActivity(Activity activity, ActivitySideEffect[] sideEffects)
        {
            if (IsExecuting)
            {
                Debug.LogWarning("ActivityExecutor: Already executing an activity. Ignoring request.");
                return;
            }

            StartCoroutine(ExecuteActivity(activity, sideEffects));
        }

        private IEnumerator ExecuteActivity(Activity activity, ActivitySideEffect[] sideEffects)
        {
            IsExecuting = true;

            float duration = activity.timeMinutes * _secondsPerGameMinute;

            // Instant complete for zero-duration activities (e.g. GoToBed)
            if (duration <= 0f)
            {
                ApplyActivityEffects(activity);
                OnActivityCompleted?.Invoke(activity);
                IsExecuting = false;
                yield break;
            }

            OnActivityStarted?.Invoke(activity, duration);

            // Sort side effects by trigger progress so we can iterate efficiently
            var sorted = sideEffects != null
                ? sideEffects.OrderBy(s => s.triggerAtProgress).ToArray()
                : Array.Empty<ActivitySideEffect>();

            bool[] triggered = new bool[sorted.Length];

            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float progress = Mathf.Clamp01(elapsed / duration);

                OnActivityProgress?.Invoke(progress);

                // Fire any side effects whose threshold has been reached
                for (int i = 0; i < sorted.Length; i++)
                {
                    if (!triggered[i] && progress >= sorted[i].triggerAtProgress)
                    {
                        triggered[i] = true;
                        if (!EvaluateConditions(sorted[i].conditions)) continue;
                        if (UnityEngine.Random.value <= sorted[i].triggerChance)
                            HorrorEffectRunner.Execute(sorted[i], this);
                    }
                }

                yield return null;
            }

            // Ensure final progress event fires at exactly 1.0
            OnActivityProgress?.Invoke(1f);

            ApplyActivityEffects(activity);
            OnActivityCompleted?.Invoke(activity);
            IsExecuting = false;
        }

        private void ApplyActivityEffects(Activity activity)
        {
            var gm = Core.GameManager.Instance;
            if (gm == null) return;

            if (activity.cost > 0) gm.DeductCost(activity.cost);
            if (activity.income > 0) gm.AddIncome(activity.income);
            if (activity.sanityDelta != 0) gm.ModifySanity(activity.sanityDelta);
            gm.CompleteActivity(activity);
        }

        private bool EvaluateConditions(SideEffectCondition[] conditions)
        {
            if (conditions == null || conditions.Length == 0) return true;

            var gm = Core.GameManager.Instance;
            if (gm == null) return true;

            foreach (var c in conditions)
            {
                bool pass = c.type switch
                {
                    ConditionType.OnDay => gm.CurrentDay == (int)c.value,
                    ConditionType.DayAtLeast => gm.CurrentDay >= (int)c.value,
                    ConditionType.DayAtMost => gm.CurrentDay <= (int)c.value,
                    ConditionType.SanityBelow => gm.CurrentSanity < (int)c.value,
                    ConditionType.SanityAbove => gm.CurrentSanity > (int)c.value,
                    ConditionType.BalanceBelow => gm.CurrentBalance < c.value,
                    ConditionType.BalanceAbove => gm.CurrentBalance > c.value,
                    ConditionType.ActivityCompletedAtLeast => GetCompletionCount(c) >= (int)c.value,
                    ConditionType.ActivityCompletedAtMost => GetCompletionCount(c) <= (int)c.value,
                    _ => true
                };
                if (!pass) return false;
            }
            return true;
        }

        private int GetCompletionCount(SideEffectCondition condition)
        {
            var activity = ActivityLibrary.GetByType(condition.trackedActivity);
            if (activity == null) return 0;
            return Core.GameManager.Instance != null
                ? Core.GameManager.Instance.GetActivityCompletionCount(activity.activityID)
                : 0;
        }

    }
}
