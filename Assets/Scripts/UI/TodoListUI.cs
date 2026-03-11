using UnityEngine;
using UnityEngine.UI;
using TMPro;
using LoopedIn.Core;
using LoopedIn.Data;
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

        private List<TodoSlot> _activeSlots = new List<TodoSlot>();

        private void Start()
        {
            // Subscribe to GameManager events (must be in Start, not OnEnable, because GameManager.Awake sets Instance)
            if (GameManager.Instance != null)
            {
                Debug.Log("TodoListUI: Subscribing to GameManager events");
                GameManager.Instance.OnDayChanged += HandleDayChanged;
                GameManager.Instance.OnSlotUnlocked += HandleSlotUnlocked;
                Debug.Log("TodoListUI: Successfully subscribed to OnDayChanged and OnSlotUnlocked");

                // Initial setup
                RefreshTodoList();
            }
            else
            {
                Debug.LogError("TodoListUI: Cannot subscribe - GameManager.Instance is NULL!");
            }
        }

        private void OnDestroy()
        {
            // Unsubscribe from events
            Debug.Log("TodoListUI: OnDestroy called - unsubscribing from events");
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnDayChanged -= HandleDayChanged;
                GameManager.Instance.OnSlotUnlocked -= HandleSlotUnlocked;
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
            UpdateSlotStates();
        }

        private void RefreshTodoList()
        {
            // Clear existing slots
            ClearSlots();

            // Update day number
            if (_dayNumberText != null)
            {
                _dayNumberText.text = $"Day {GameManager.Instance.CurrentDay}/7";
            }

            // Get current day config
            DayConfig dayConfig = GameManager.Instance.CurrentDayConfig;

            if (dayConfig == null)
            {
                Debug.LogError("No day config loaded!");
                return;
            }

            // Create slot UI elements
            for (int i = 0; i < dayConfig.slots.Length; i++)
            {
                CreateSlotUI(dayConfig.slots[i], i);
            }

            // Update visual states
            UpdateSlotStates();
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

        private void UpdateSlotStates()
        {
            int currentSlot = GameManager.Instance.CurrentSlot;
            Debug.Log($"TodoListUI: UpdateSlotStates called. CurrentSlot: {currentSlot}, ActiveSlots count: {_activeSlots.Count}");

            for (int i = 0; i < _activeSlots.Count; i++)
            {
                if (i < currentSlot)
                {
                    Debug.Log($"  Slot {i}: Calling SetCompleted (i < currentSlot)");
                    _activeSlots[i].SetCompleted();
                }
                else if (i == currentSlot)
                {
                    Debug.Log($"  Slot {i}: Calling SetUnlocked (i == currentSlot)");
                    _activeSlots[i].SetUnlocked();
                }
                else
                {
                    Debug.Log($"  Slot {i}: Calling SetLocked (i > currentSlot)");
                    _activeSlots[i].SetLocked();
                }
            }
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
            int currentIndex = GameManager.Instance.CurrentSlot;
            if (currentIndex >= 0 && currentIndex < _activeSlots.Count)
            {
                return _activeSlots[currentIndex];
            }
            return null;
        }
    }
}
