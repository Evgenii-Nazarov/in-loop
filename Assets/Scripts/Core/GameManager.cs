using UnityEngine;
using UnityEngine.InputSystem;
using LoopedIn.Data;
using System;


namespace LoopedIn.Core
{
    /// <summary>
    /// Central game manager - singleton that persists across scenes.
    /// Manages core game state: day number, balance, sanity, win/lose conditions.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        // Input Actions
        private InputSystem_Actions _inputActions;

        // Game State
        [Header("Game State")]
        [SerializeField] private int _currentDay = 1;
        [SerializeField] private float _currentBalance = 0f;
        [SerializeField] private int _currentSanity = 100;
        [SerializeField] private int _currentSlot = 0; // Track which slot is unlocked (0-3)

        // Constants
        private const float TARGET_BALANCE = 700f;
        private const int MIN_SANITY = 0;
        private const int MAX_SANITY = 100;
        private const int MAX_DAYS = 7;

        // Game over flags
        private bool _gameWon = false;
        private bool _gameLost = false;

        // Events
        public event Action<int> OnDayChanged;
        public event Action<float> OnBalanceChanged;
        public event Action<int> OnSanityChanged;
        public event Action<int> OnSlotUnlocked;
        public event Action OnGameWon;
        public event Action OnGameLost;

        // Public Properties
        public int CurrentDay => _currentDay;
        public float CurrentBalance => _currentBalance;
        public int CurrentSanity => _currentSanity;
        public int CurrentSlot => _currentSlot;
        public DayConfig CurrentDayConfig { get; private set; }

        private void Awake()
        {
            // Singleton pattern
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);

            // Initialize input actions
            _inputActions = new InputSystem_Actions();

            Initialize();
        }

        /// <summary>
        /// Public initialization method for testing (Awake isn't called in Edit Mode tests).
        /// </summary>
        public void Initialize()
        {
            // Load first day config
            LoadDayConfig(_currentDay);
        }

        private void OnEnable()
        {
            if (_inputActions == null)
                _inputActions = new InputSystem_Actions();

            _inputActions.Player.DebugCompleteSlot.performed += OnDebugCompleteSlot;
            _inputActions.Player.DebugAdvanceDay.performed += OnDebugAdvanceDay;
            _inputActions.Player.DebugAddMoney.performed += OnDebugAddMoney;
            _inputActions.Player.DebugLoseSanity.performed += OnDebugLoseSanity;
            _inputActions.Player.Enable();
        }

        private void OnDisable()
        {
            if (_inputActions != null)
            {
                _inputActions.Player.DebugCompleteSlot.performed -= OnDebugCompleteSlot;
                _inputActions.Player.DebugAdvanceDay.performed -= OnDebugAdvanceDay;
                _inputActions.Player.DebugAddMoney.performed -= OnDebugAddMoney;
                _inputActions.Player.DebugLoseSanity.performed -= OnDebugLoseSanity;
                _inputActions.Player.Disable();
            }
        }

        private void Start()
        {
            // Fire initial events
            OnDayChanged?.Invoke(_currentDay);
            OnBalanceChanged?.Invoke(_currentBalance);
            OnSanityChanged?.Invoke(_currentSanity);
            OnSlotUnlocked?.Invoke(_currentSlot);
        }

        #region Day Management

        public void AdvanceDay()
        {
            if (_currentDay >= MAX_DAYS)
            {
                Debug.LogWarning("Already at max days!");
                return;
            }

            _currentDay++;
            _currentSlot = 0; // Reset to first slot
            LoadDayConfig(_currentDay);

            OnDayChanged?.Invoke(_currentDay);
            OnSlotUnlocked?.Invoke(_currentSlot);

            Debug.Log($"Advanced to Day {_currentDay}");
        }

        private void LoadDayConfig(int dayNumber)
        {
            CurrentDayConfig = DayLibrary.GetDay(dayNumber);
            Debug.Log($"Loaded config for Day {dayNumber}");
        }

        #endregion

        #region Slot Management

        public void CompleteCurrentSlot()
        {
            Debug.Log($"GameManager.CompleteCurrentSlot called. Current slot before increment: {_currentSlot}");

            if (_currentSlot >= 5)
            {
                Debug.LogWarning("All slots already complete!");
                return;
            }

            _currentSlot++;
            Debug.Log($"GameManager: CurrentSlot incremented to {_currentSlot}. Invoking OnSlotUnlocked event...");
            OnSlotUnlocked?.Invoke(_currentSlot);

            // If Sleep (slot 5) completed, advance day
            if (_currentSlot == 5)
            {
                Debug.Log("Sleep completed - advancing to next day");
                AdvanceDay();
            }
        }

        public bool IsSlotUnlocked(int slotIndex)
        {
            if (slotIndex < 0 || slotIndex > 4)
                return false;

            return slotIndex <= _currentSlot;
        }

        #endregion

        #region Financial Management

        public void AddIncome(float amount)
        {
            _currentBalance += amount;
            OnBalanceChanged?.Invoke(_currentBalance);

            Debug.Log($"Income: +£{amount:F2} | Balance: £{_currentBalance:F2}");

            // Check win condition
            if (!_gameWon && _currentBalance >= TARGET_BALANCE)
            {
                WinGame();
            }
        }

        public void DeductCost(float amount)
        {
            _currentBalance -= amount;
            OnBalanceChanged?.Invoke(_currentBalance);

            Debug.Log($"Cost: -£{amount:F2} | Balance: £{_currentBalance:F2}");
        }

        #endregion

        #region Sanity Management

        public void ModifySanity(int delta)
        {
            _currentSanity = Mathf.Clamp(_currentSanity + delta, MIN_SANITY, MAX_SANITY);
            OnSanityChanged?.Invoke(_currentSanity);

            Debug.Log($"Sanity: {(_currentSanity >= 0 ? "+" : "")}{delta} | Current: {_currentSanity}");

            // Check lose condition
            if (!_gameLost && _currentSanity <= MIN_SANITY)
            {
                LoseGame();
            }
        }

        #endregion

        #region Win/Lose Conditions

        private void WinGame()
        {
            _gameWon = true;
            Debug.Log($"🎉 GAME WON! Reached £{TARGET_BALANCE:F2} by Day {_currentDay}");
            OnGameWon?.Invoke();
        }

        private void LoseGame()
        {
            _gameLost = true;
            Debug.Log($"💀 GAME LOST! Sanity reached 0 on Day {_currentDay}");
            OnGameLost?.Invoke();
        }

        #endregion

        #region Debug Controls

        private void OnDebugCompleteSlot(InputAction.CallbackContext context)
        {
            Debug.Log("F1: Complete current slot");
            CompleteCurrentSlot();
        }

        private void OnDebugAdvanceDay(InputAction.CallbackContext context)
        {
            Debug.Log("F2: Advance day");
            AdvanceDay();
        }

        private void OnDebugAddMoney(InputAction.CallbackContext context)
        {
            Debug.Log("F3: Add £650");
            AddIncome(650f);
        }

        private void OnDebugLoseSanity(InputAction.CallbackContext context)
        {
            Debug.Log("F4: Lose 20 sanity");
            ModifySanity(-20);
        }

        #endregion
    }
}
