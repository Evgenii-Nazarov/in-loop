using UnityEngine;
using UnityEngine.UI;
using TMPro;
using LoopedIn.Core;
using LoopedIn.Data;
using System.Collections;
using System.Collections.Generic;

namespace LoopedIn.UI
{
    /// <summary>
    /// Manages the todo list UI - displays 5 slots for the current day.
    /// Updates slots when day changes, handles sequential unlocking.
    /// </summary>
    public class TodoListUI : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private TextMeshProUGUI _dayNumberText;
        [SerializeField] private Transform _slotsContainer;
        [SerializeField] private GameObject _slotPrefab;
        [SerializeField] private TextMeshProUGUI _hintText;

        private Coroutine _hintCoroutine;

        private List<TodoSlot> _activeSlots = new List<TodoSlot>();

        private void Start()
        {
            if (GameManager.Instance != null)
            {
                Debug.Log("TodoListUI: Subscribing to GameManager events");
                GameManager.Instance.OnDayChanged += HandleDayChanged;
                GameManager.Instance.OnSlotUnlocked += HandleSlotUnlocked;
                GameManager.Instance.OnTimeChanged += HandleTimeChanged;
                Debug.Log("TodoListUI: Successfully subscribed to OnDayChanged, OnSlotUnlocked, OnTimeChanged");

                RefreshTodoList();
            }
            else
            {
                Debug.LogError("TodoListUI: Cannot subscribe - GameManager.Instance is NULL!");
            }
        }

        private void OnDestroy()
        {
            Debug.Log("TodoListUI: OnDestroy called - unsubscribing from events");
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnDayChanged -= HandleDayChanged;
                GameManager.Instance.OnSlotUnlocked -= HandleSlotUnlocked;
                GameManager.Instance.OnTimeChanged -= HandleTimeChanged;
                Debug.Log("TodoListUI: Successfully unsubscribed");
            }
        }

        private void HandleDayChanged(int newDay)
        {
            RefreshTodoList();
        }

        private void HandleSlotUnlocked(int slotIndex)
        {
            Debug.Log($"TodoListUI: HandleSlotUnlocked called with slotIndex {slotIndex}");
            RefreshTodoList();
        }

        private void HandleTimeChanged(float timeRemaining)
        {
            if (GameManager.Instance != null && GameManager.Instance.IsFreeModeDay && _dayNumberText != null)
                _dayNumberText.text = $"Day {GameManager.Instance.CurrentDay}/7  |  {timeRemaining:F0} min left";

            // Hide hint on first interaction
            HideHint();
        }

        private void RefreshTodoList()
        {
            ClearSlots();

            var gm = GameManager.Instance;
            DayConfig dayConfig = gm.CurrentDayConfig;

            if (dayConfig == null)
            {
                Debug.LogError("No day config loaded!");
                return;
            }

            if (gm.IsFreeModeDay)
                DisplayFreeFormActivities(dayConfig);
            else
                DisplayTutorialSlot(dayConfig);
        }

        private void DisplayTutorialSlot(DayConfig dayConfig)
        {
            if (_dayNumberText != null)
                _dayNumberText.text = $"Day {GameManager.Instance.CurrentDay}/7";

            int currentSlot = GameManager.Instance.CurrentSlot;

            if (_hintText != null && dayConfig.slots != null && currentSlot < dayConfig.slots.Length)
            {
                _hintText.text = GetTutorialHint(dayConfig.slots[currentSlot].slotType);
                _hintText.gameObject.SetActive(true);
            }

            if (dayConfig.slots != null && currentSlot < dayConfig.slots.Length)
            {
                CreateSlotUI(dayConfig.slots[currentSlot], currentSlot);
                _activeSlots[0].SetUnlocked();
            }
        }

        private static string GetTutorialHint(SlotType slotType) => slotType switch
        {
            SlotType.Drink => "Find the tap in the kitchen.\nWalk up and press [E] to drink.",
            SlotType.Money => "Sit down at the laptop.\nPress [E] to start working.",
            SlotType.Eat => "Head to the kitchen and find your food.\nPress [E] to eat.",
            SlotType.FreeTime => "Time to relax — find the TV.\nPress [E] to watch.",
            SlotType.Sleep => "You're done for the day.\nGo to your bed and press [E] to sleep.",
            _ => "Walk up to the highlighted object\nand press [E] to interact."
        };

        private void DisplayFreeFormActivities(DayConfig dayConfig)
        {
            var gm = GameManager.Instance;

            if (_dayNumberText != null)
                _dayNumberText.text = $"Day {gm.CurrentDay}/7  |  {gm.TimeRemainingMinutes:F0} min left";

            if (_hintText != null)
            {
                if (gm.CurrentDay == 2)
                {
                    _hintText.text = "Walk around and interact with objects.\nPress [Tab] to see all activities.";
                    _hintText.gameObject.SetActive(true);
                    StartHintTimer();
                }
                else
                {
                    _hintText.gameObject.SetActive(false);
                }
            }

            if (dayConfig.availableActivities == null) return;

            foreach (Activity activity in dayConfig.availableActivities)
            {
                // Skip Sleep — it appears separately via sleep button
                if (activity.category == "Sleep") continue;

                // Reuse the slot prefab: one slot per activity, always unlocked
                SlotConfig proxy = new SlotConfig(SlotType.FreeTime, new[] { activity });
                CreateSlotUI(proxy, 0);
                if (_activeSlots.Count > 0)
                    _activeSlots[_activeSlots.Count - 1].SetUnlocked();
            }
        }

        private void CreateSlotUI(SlotConfig slotConfig, int slotIndex)
        {
            if (_slotPrefab == null)
            {
                Debug.LogError("Slot prefab not assigned!");
                return;
            }

            GameObject slotObj = Instantiate(_slotPrefab, _slotsContainer);
            TodoSlot todoSlot = slotObj.GetComponent<TodoSlot>();

            if (todoSlot != null)
            {
                todoSlot.Initialize(slotConfig, slotIndex);
                _activeSlots.Add(todoSlot);
            }
            else
            {
                Debug.LogError("Slot prefab missing TodoSlot component!");
            }
        }



        private void StartHintTimer()
        {
            if (_hintCoroutine != null)
                StopCoroutine(_hintCoroutine);
            _hintCoroutine = StartCoroutine(HideHintAfterDelay(5f));
        }

        private IEnumerator HideHintAfterDelay(float seconds)
        {
            yield return new WaitForSeconds(seconds);
            HideHint();
        }

        private void HideHint()
        {
            if (_hintCoroutine != null)
            {
                StopCoroutine(_hintCoroutine);
                _hintCoroutine = null;
            }
            if (_hintText != null)
                _hintText.gameObject.SetActive(false);
        }

        private void ClearSlots()
        {
            foreach (TodoSlot slot in _activeSlots)
            {
                if (slot != null)
                {
                    Destroy(slot.gameObject);
                }
            }

            _activeSlots.Clear();
        }

        /// <summary>
        /// Gets the TodoSlot component for a specific slot type.
        /// Used by InteractionManager to find which slot to complete.
        /// </summary>
        public TodoSlot GetSlotByType(SlotType slotType)
        {
            foreach (TodoSlot slot in _activeSlots)
            {
                if (slot.GetSlotType() == slotType)
                {
                    return slot;
                }
            }
            return null;
        }

        /// <summary>
        /// Gets the currently unlocked slot.
        /// </summary>
        public TodoSlot GetCurrentSlot()
        {
            // _activeSlots always contains exactly one item: the current active slot
            return _activeSlots.Count > 0 ? _activeSlots[0] : null;
        }
    }
}
