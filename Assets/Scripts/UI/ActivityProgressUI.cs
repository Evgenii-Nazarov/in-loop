using UnityEngine;
using UnityEngine.UI;
using TMPro;
using LoopedIn.Data;
using LoopedIn.Execution;

namespace LoopedIn.UI
{
    /// <summary>
    /// Displays activity progress bar UI while an activity is executing.
    /// Add this component to the ActivityProgressPanel canvas GameObject.
    /// </summary>
    public class ActivityProgressUI : MonoBehaviour
    {
        [SerializeField] private GameObject _panel;
        [SerializeField] private Image _progressFill;
        [SerializeField] private TextMeshProUGUI _activityNameText;
        [SerializeField] private TextMeshProUGUI _timeRemainingText;

        private float _totalDuration;

        private void Start()
        {
            if (ActivityExecutor.Instance != null)
            {
                ActivityExecutor.Instance.OnActivityStarted   += ShowPanel;
                ActivityExecutor.Instance.OnActivityProgress  += UpdateProgress;
                ActivityExecutor.Instance.OnActivityCompleted += HidePanel;
            }
            else
            {
                Debug.LogWarning("ActivityProgressUI: ActivityExecutor.Instance is null in Start. Panel will not respond to activities.");
            }
        }

        private void OnDestroy()
        {
            if (ActivityExecutor.Instance != null)
            {
                ActivityExecutor.Instance.OnActivityStarted   -= ShowPanel;
                ActivityExecutor.Instance.OnActivityProgress  -= UpdateProgress;
                ActivityExecutor.Instance.OnActivityCompleted -= HidePanel;
            }
        }

        private void ShowPanel(Activity activity, float totalDuration)
        {
            _totalDuration = totalDuration;

            if (_activityNameText != null)
                _activityNameText.text = activity.name + "...";

            if (_progressFill != null)
                _progressFill.fillAmount = 0f;

            if (_timeRemainingText != null)
                _timeRemainingText.text = $"{totalDuration:F1} sec remaining";

            if (_panel != null)
                _panel.SetActive(true);
        }

        private void UpdateProgress(float t)
        {
            if (_progressFill != null)
                _progressFill.fillAmount = t;

            if (_timeRemainingText != null)
            {
                float remaining = _totalDuration * (1f - t);
                _timeRemainingText.text = $"{remaining:F1} sec remaining";
            }
        }

        private void HidePanel(Activity activity)
        {
            if (_panel != null)
                _panel.SetActive(false);
        }
    }
}
