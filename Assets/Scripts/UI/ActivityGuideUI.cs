using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using TMPro;
using LoopedIn.Core;
using LoopedIn.Data;

namespace LoopedIn.UI
{
    /// <summary>
    /// Tab-accessible overlay showing all activities with status indicators.
    /// Pauses the game and shows the cursor while open.
    /// Lazy-builds cards once on first open, then refreshes on day/balance changes.
    /// </summary>
    public class ActivityGuideUI : MonoBehaviour
    {
        [Header("Panel")]
        [SerializeField] private GameObject _guidePanel;
        [SerializeField] private TextMeshProUGUI _headerText;
        [SerializeField] private Transform _contentContainer;
        [SerializeField] private Button _closeButton;

        [Header("Prefabs")]
        [SerializeField] private GameObject _activityCardPrefab;
        [SerializeField] private GameObject _categoryHeaderPrefab;

        // Static so InteractionManager can check it without a reference
        public static bool IsOpen { get; private set; }

        private bool _isInitialized;
        private readonly List<ActivityCard> _cards = new List<ActivityCard>();

        private static readonly string[] CategoryOrder = { "Eat", "Drink", "Money", "Relax", "Sleep" };

        private void Start()
        {
            if (_guidePanel != null)
                _guidePanel.SetActive(false);

            if (_closeButton != null)
                _closeButton.onClick.AddListener(CloseGuide);

            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnDayChanged += OnDayChanged;
                GameManager.Instance.OnBalanceChanged += OnBalanceChanged;
                GameManager.Instance.OnTimeChanged += OnTimeChanged;
            }
        }

        private void OnDestroy()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnDayChanged -= OnDayChanged;
                GameManager.Instance.OnBalanceChanged -= OnBalanceChanged;
                GameManager.Instance.OnTimeChanged -= OnTimeChanged;
            }
        }

        private void Update()
        {
            var keyboard = Keyboard.current;
            if (keyboard == null) return;

            if (keyboard.tabKey.wasPressedThisFrame)
                ToggleGuide();

            if (IsOpen && keyboard.escapeKey.wasPressedThisFrame)
                CloseGuide();
        }

        // ------------------------------------------------------------------ //

        private void ToggleGuide()
        {
            if (IsOpen) CloseGuide();
            else OpenGuide();
        }

        private void OpenGuide()
        {
            if (!_isInitialized)
                BuildCards();

            RefreshAllCards();
            UpdateHeader();

            _guidePanel.SetActive(true);
            IsOpen = true;

            Time.timeScale = 0f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        private void CloseGuide()
        {
            _guidePanel.SetActive(false);
            IsOpen = false;

            Time.timeScale = 1f;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        // ------------------------------------------------------------------ //

        private void BuildLegend()
        {
            GameObject legendGO = new GameObject("_legend", typeof(RectTransform));
            legendGO.transform.SetParent(_contentContainer, false);

            TextMeshProUGUI text = legendGO.AddComponent<TextMeshProUGUI>();
            text.fontSize = 12f;
            text.alignment = TextAlignmentOptions.Center;
            text.text =
                "<color=#CCFFCC>[OK] Available</color>   " +
                "<color=#FFFFB2>[!] Last Day</color>   " +
                "<color=#B2B2B2>[L] Locked</color>   " +
                "<color=#FFCCCC>[X] Removed</color>";

            LayoutElement le = legendGO.AddComponent<LayoutElement>();
            le.preferredHeight = 28f;
            le.flexibleWidth = 1f;
        }

        private void BuildCards()
        {
            BuildLegend();

            foreach (string category in CategoryOrder)
            {
                List<Activity> activities = ActivityLibrary.GetByCategory(category);
                if (activities.Count == 0) continue;

                // Category header
                if (_categoryHeaderPrefab != null)
                {
                    GameObject header = Instantiate(_categoryHeaderPrefab, _contentContainer);
                    TextMeshProUGUI label = header.GetComponentInChildren<TextMeshProUGUI>();
                    if (label != null)
                        label.text = $"{CategoryEmoji(category)} {category.ToUpper()} ACTIVITIES";
                }

                // Cards in rows of two; a lone card gets an invisible spacer so it stays half-width
                for (int i = 0; i < activities.Count; i += 2)
                {
                    GameObject rowObj = new GameObject("CardRow", typeof(RectTransform));
                    rowObj.transform.SetParent(_contentContainer, false);

                    HorizontalLayoutGroup hlg = rowObj.AddComponent<HorizontalLayoutGroup>();
                    hlg.spacing = 8f;
                    hlg.childForceExpandWidth = false;
                    hlg.childControlWidth = true;
                    hlg.childForceExpandHeight = false;
                    hlg.childControlHeight = true;
                    hlg.childAlignment = TextAnchor.UpperLeft;

                    ContentSizeFitter csf = rowObj.AddComponent<ContentSizeFitter>();
                    csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

                    AddCardToRow(activities[i], rowObj.transform);

                    if (i + 1 < activities.Count)
                    {
                        AddCardToRow(activities[i + 1], rowObj.transform);
                    }
                    else
                    {
                        // Spacer keeps the lone card at half-row width
                        GameObject spacer = new GameObject("Spacer", typeof(RectTransform));
                        spacer.transform.SetParent(rowObj.transform, false);
                        LayoutElement spacerLE = spacer.AddComponent<LayoutElement>();
                        spacerLE.preferredWidth = 0f;
                        spacerLE.flexibleWidth = 1f;
                    }
                }
            }

            _isInitialized = true;
        }

        private void AddCardToRow(Activity activity, Transform row)
        {
            if (_activityCardPrefab == null) return;
            GameObject cardObj = Instantiate(_activityCardPrefab, row);

            // Zero out preferred width so flexible=1 splits the row exactly 50/50
            LayoutElement le = cardObj.GetComponent<LayoutElement>();
            if (le != null)
            {
                le.preferredWidth = 0f;
                le.flexibleWidth = 1f;
            }

            ActivityCard card = cardObj.GetComponent<ActivityCard>();
            if (card != null)
            {
                card.Initialize(activity);
                _cards.Add(card);
            }
        }

        private void RefreshAllCards()
        {
            foreach (ActivityCard card in _cards)
            {
                if (card != null) card.Refresh();
            }
        }

        private void UpdateHeader()
        {
            if (_headerText != null && GameManager.Instance != null)
                _headerText.text = $"Activity Guide — Day {GameManager.Instance.CurrentDay}";
        }

        private void OnDayChanged(int _)
        {
            if (IsOpen)
            {
                RefreshAllCards();
                UpdateHeader();
            }
        }

        private void OnBalanceChanged(float _)
        {
            if (IsOpen)
                RefreshAllCards();
        }

        private void OnTimeChanged(float _)
        {
            if (IsOpen)
                RefreshAllCards();
        }

        private static string CategoryEmoji(string category) => category switch
        {
            "Eat" => "[EAT]",
            "Drink" => "[DRINK]",
            "Money" => "[MONEY]",
            "Relax" => "[RELAX]",
            "Sleep" => "[SLEEP]",
            _ => "[-]"
        };
    }
}
