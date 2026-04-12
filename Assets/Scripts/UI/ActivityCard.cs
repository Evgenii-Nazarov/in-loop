using UnityEngine;
using UnityEngine.UI;
using TMPro;
using LoopedIn.Core;
using LoopedIn.Data;

namespace LoopedIn.UI
{
    /// <summary>
    /// Displays a single activity in the Activity Guide panel.
    /// Shows name, cost, sanity, time, and a color-coded availability status.
    /// Call Refresh() to update when game state changes.
    /// </summary>
    public class ActivityCard : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private Image _backgroundImage;
        [SerializeField] private TextMeshProUGUI _mainText;
        [SerializeField] private TextMeshProUGUI _statusText;

        private Activity _activity;

        public void Initialize(Activity activity)
        {
            _activity = activity;

            if (_mainText != null)
                _mainText.alignment = TextAlignmentOptions.Left;
            if (_statusText != null)
                _statusText.alignment = TextAlignmentOptions.Left;

            BuildCardVisual();
            Refresh();
        }

        // Creates a two-layer card visual: root Image = fixed border; inset fill child = status color.
        private void BuildCardVisual()
        {
            if (_backgroundImage == null || transform.Find("_fill") != null)
                return;

            Sprite cardSprite = _backgroundImage.sprite;
            Image.Type cardType = _backgroundImage.type;

            // Root Image becomes the fixed border ring
            _backgroundImage.color = new Color(0.55f, 0.55f, 0.60f, 0.85f);

            // Inset fill child — this is what SetStatus recolors
            GameObject fillGO = new GameObject("_fill", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            fillGO.transform.SetParent(transform, false);
            fillGO.transform.SetSiblingIndex(0);   // render before texts, on top of root Image

            RectTransform fillRT = fillGO.GetComponent<RectTransform>();
            fillRT.anchorMin = Vector2.zero;
            fillRT.anchorMax = Vector2.one;
            fillRT.anchoredPosition = Vector2.zero;
            fillRT.sizeDelta = new Vector2(-4f, -4f);   // 2 px border visible on all sides

            Image fillImg = fillGO.GetComponent<Image>();
            fillImg.sprite = cardSprite;
            fillImg.type = cardType;

            LayoutElement fillLE = fillGO.AddComponent<LayoutElement>();
            fillLE.ignoreLayout = true;

            // Redirect so SetStatus colors the fill, not the border
            _backgroundImage = fillImg;
        }

        public void Refresh()
        {
            if (_activity == null) return;
            UpdateStatus();
        }

        private void UpdateStatus()
        {
            if (GameManager.Instance == null) return;

            string costStr = _activity.cost > 0 ? $"-£{_activity.cost:F0}" : "Free";
            string sign = _activity.sanityDelta >= 0 ? "+" : "";
            string timeStr = _activity.timeMinutes > 0 ? $"{_activity.timeMinutes}min" : "Instant";

            if (_mainText != null)
                _mainText.text = $"{_activity.name}  |  {costStr}  |  {sign}{_activity.sanityDelta} san  |  {timeStr}";

            switch (ActivityStatusHelper.GetStatus(_activity))
            {
                case ActivityStatus.Removed:
                    SetStatus(GameColors.ActivityRemoved, "[X] No longer available");
                    break;
                case ActivityStatus.LockedDay:
                    SetStatus(GameColors.ActivityLocked, $"[L] Unlocks Day {_activity.unlockDay}");
                    break;
                case ActivityStatus.LockedBalance:
                    SetStatus(GameColors.ActivityLocked, $"[L] Need £{_activity.minBalanceGate:F0}");
                    break;
                case ActivityStatus.LockedTime:
                    SetStatus(GameColors.ActivityLocked, $"[T] Need {_activity.timeMinutes} min ({GameManager.Instance.TimeRemainingMinutes:F0} left)");
                    break;
                case ActivityStatus.LastDay:
                    SetStatus(GameColors.ActivityWarning, "[!] Last Day!");
                    break;
                default:
                    SetStatus(GameColors.ActivityAvailable, "[OK] Available");
                    break;
            }
        }

        private void SetStatus(Color bgColor, string message)
        {
            if (_backgroundImage != null)
                _backgroundImage.color = bgColor;

            if (_statusText != null)
                _statusText.text = message;
        }
    }
}
