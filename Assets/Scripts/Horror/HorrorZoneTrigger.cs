using UnityEngine;
using LoopedIn.Data;
using LoopedIn.Execution;

namespace LoopedIn.Horror
{
    /// <summary>
    /// Trigger zone placed between interactables that fires horror effects when the player walks through.
    /// Arm it immediately or after a specific activity completes.
    /// Requires a BoxCollider with Is Trigger checked on the same GameObject.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class HorrorZoneTrigger : MonoBehaviour
    {
        [Header("Arming")]
        [Tooltip("If true, zone is armed from Start and does not wait for an activity.")]
        [SerializeField] private bool _armImmediately = false;

        [Tooltip("Zone arms when this activity completes. Ignored if _armImmediately is true.")]
        [SerializeField] private ActivityType _armAfterActivity = ActivityType.None;

        [Header("Behaviour")]
        [Tooltip("If true, zone disarms after firing once. If false, fires every time the player enters while armed.")]
        [SerializeField] private bool _disarmAfterFire = true;

        [Header("Side Effects")]
        [SerializeField] private ActivitySideEffect[] _sideEffects = new ActivitySideEffect[0];

        private bool _isArmed = false;

        private void Start()
        {
            if (_armImmediately)
            {
                _isArmed = true;
            }
            else if (ActivityExecutor.Instance != null)
            {
                ActivityExecutor.Instance.OnActivityCompleted += HandleActivityCompleted;
            }
        }

        private void OnDestroy()
        {
            if (ActivityExecutor.Instance != null)
                ActivityExecutor.Instance.OnActivityCompleted -= HandleActivityCompleted;
        }

        private void HandleActivityCompleted(Activity activity)
        {
            if (_isArmed) return;
            if (_armAfterActivity == ActivityType.None) return;

            Activity target = ActivityLibrary.GetByType(_armAfterActivity);
            if (target != null && activity.activityID == target.activityID)
                _isArmed = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!_isArmed) return;
            if (!other.TryGetComponent<CharacterController>(out _)) return;

            Fire();
        }

        private void Fire()
        {
            if (_disarmAfterFire)
                _isArmed = false;

            if (_sideEffects == null) return;

            foreach (var effect in _sideEffects)
            {
                if (effect.conditions != null)
                {
                    bool pass = EvaluateConditions(effect.conditions);
                    if (!pass) continue;
                }

                if (UnityEngine.Random.value <= effect.triggerChance)
                    HorrorEffectRunner.Execute(effect, this);
            }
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

#if UNITY_EDITOR
        private void OnDrawGizmos()
        {
            Collider col = GetComponent<Collider>();
            if (col == null) return;

            Gizmos.color = _isArmed ? Color.yellow : Color.red;
            Gizmos.matrix = transform.localToWorldMatrix;

            if (col is BoxCollider box)
                Gizmos.DrawWireCube(box.center, box.size);
            else
                Gizmos.DrawWireCube(Vector3.zero, Vector3.one);
        }
#endif
    }
}
