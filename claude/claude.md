# Looped In - Development Guide

## Project Overview

Horror game built in Unity 6 URP. Player loops through 120 days, completing tasks to earn £50,000 while sanity degrades and horror intensifies.

---

## Core Architecture Principles

### 1. Event-Driven Communication

Systems communicate via events, NOT direct references.

- **Pattern:** Manager fires event → Other systems listen → React accordingly
- **Example:** `GameManager.OnBalanceChanged` → `FinancialUI` updates display

### 2. Data-Driven Design

Game content lives in ScriptableObjects, NOT hardcoded in scripts.

- **Pattern:** DayData ScriptableObject defines tasks/income/expenses/events per day
- **Asset creation:** Right-click → Create → LoopedIn → Day Data

### 3. Singleton Managers with Persistence

Core systems use singleton pattern with DontDestroyOnLoad.

- **Managers:** GameManager, FinancialManager, SanityManager, SleepManager, DayLoopManager, HorrorEventManager
- **Pattern:** `public static GameManager Instance { get; private set; }` + `DontDestroyOnLoad(gameObject);`

> **Current reality (Week 1):** Only `GameManager` and `HorrorEventManager` exist. See Key Manager Responsibilities for details.

### 4. Phase-Sequential Development

Complete Phase N before starting Phase N+1 (each phase depends on the previous).

---

## Project Structure

```
Assets/
  Scripts/
    Core/              # GameManager (singleton)
    Data/              # Activity, ActivityLibrary, ActivityStatusHelper, DayConfig,
                       # DayLibrary, DayMode, GameColors, SlotConfig, SlotType, ActivityType
    UI/                # TodoListUI, TodoSlot, ActivityGuideUI, ActivityCard, FinancialUI, SanityUI,
               # GameOverUI, VictoryUI, DayTransitionUI, CrosshairUI
    Interaction/       # InteractableObject, InteractionManager,
                       # PlayerMovementLocker, ActivityAmbientAudio, TVActivityCinematic (class: ActivityCinematic)
    Execution/         # ActivityExecutor
    Horror/            # HorrorEventManager
    InputSystem_Actions.cs
  Prefabs/
    UI/                # ActivityCard prefab, CategoryHeader prefab, TodoSlot prefab
  Scenes/              # SampleScene (main game scene)
  MasterMixer.mixer    # Audio routing
```

> **Planned additions (Month 2+):** `Managers/` folder for split managers, `Resources/Activities/` for CSV-loaded data, `Events/` for horror event scripts.

---

## Design Patterns

### Singleton Pattern

```csharp
public class GameManager : MonoBehaviour {
    public static GameManager Instance { get; private set; }
    
    private void Awake() {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
}
```

### Observer Pattern (C# Events)

```csharp
// In GameManager:
public event Action<float> OnBalanceChanged;
void AddIncome(float amount) {
    currentBalance += amount;
    OnBalanceChanged?.Invoke(currentBalance);
}

// In FinancialUI:
void Start() { GameManager.Instance.OnBalanceChanged += UpdateBalanceDisplay; }
void UpdateBalanceDisplay(float newBalance) { balanceText.text = $"£{newBalance:F2}"; }
```

**Key Events (GameManager):** `OnDayChanged`, `OnBalanceChanged`, `OnSanityChanged`, `OnSlotUnlocked`, `OnTimeChanged`, `OnAllActivitiesComplete`, `OnGameWon`, `OnGameLost`

### ScriptableObject Data Pattern

```csharp
[CreateAssetMenu(menuName = "LoopedIn/Day Data")]
public class DayData : ScriptableObject {
    public int dayNumber;
    public List<DaySlotData> slots;
    public List<string> scriptedEvents;
}

// ActivityData loaded from CSV, not created as ScriptableObject
public class ActivityData {
    public int id;
    public string taskName;
    public float costUsd;
    public List<OutcomeTier> outcomeTiers;
    // ...etc (see game-design.md for full structure)
}
```

> **Current reality (Week 1):** Activity and day data use static classes (`ActivityLibrary`, `DayLibrary`, `DayConfig`) rather than ScriptableObjects. This is intentional for the 7-day build — the data is small, composes cleanly, and requires no inspector wiring or asset management overhead.
>
> **Planned migration (Month 2+):** When the game grows beyond ~Day 20, build a CSV → ScriptableObject importer that generates all day/activity assets automatically. At that point the inspector editing and designer-friendly workflow justify the overhead. Do not migrate early.

### Day Mode Pattern

```csharp
// DayMode enum drives two completely different gameplay flows:
public enum DayMode { Tutorial, FreeForm }

// Day 1 = Tutorial: fixed slot order, one slot visible at a time
// Day 2+ = FreeForm: 360-minute time budget, player picks activities freely

// GameManager sets mode on AdvanceDay():
_currentDayMode = (_currentDay == 1) ? DayMode.Tutorial : DayMode.FreeForm;
```

> **Current reality (Week 1):** `DayMode` replaces the originally planned `DayState` (Working/ReadyToSleep/Sleeping/NewDay) state machine. There is no real-time timer — activities consume in-game minutes (`timeMinutes` field on `Activity`). Sleep is always player-initiated by interacting with the bed.
>
> **Planned addition (Month 2+):** A real-time day timer and `SleepManager` state machine (Insomnia, nightmare sequences) when sleep becomes more complex.

---

## Naming Conventions

### Scripts

- **Managers:** End with "Manager" → `GameManager`, `FinancialManager`
- **Data Classes:** End with "Data" → `DayData`, `ActivityData`
- **UI Scripts:** End with "UI" → `TodoListUI`, `FinancialUI`
- **Format:** PascalCase, descriptive nouns

### Asset Files

- **ScriptableObjects:** Number + type → `Day1`, `Day2`
- **Prefabs:** Component name → `TodoItem`, `HorrorCreaturePrefab`

### Variables/Fields

- **Public fields:** PascalCase → `public float CostUsd;`
- **Private fields:** camelCase + underscore → `private float _currentBalance;`
- **SerializeField:** camelCase + underscore → `[SerializeField] private DayData _dayData;`
- **Properties:** PascalCase → `public float CurrentBalance { get; private set; }`

### Events

- **Format:** "On" + past tense action → `OnBalanceChanged`, `OnSanityChanged`, `OnSleepComplete`
- **NOT:** `OnChangeBalance`, `OnCompleteSleep` (wrong tense)

---

## Key Manager Responsibilities

**GameManager:** Holds current day, loads DayData, tracks failure count
**FinancialManager:** Tracks balance, adds income, deducts expenses, checks win (£50k)
**SanityManager:** Tracks sanity (0-100), drains/restores, triggers visual effects at thresholds
**DayLoopManager:** State machine (Working→ReadyToSleep→Sleeping→NewDay), manages 6min timer
**SleepManager:** Rolls sleep type (Normal/Insomnia), executes sequence, restores sanity
**TodoListUI:** Reads tasks from GameManager, instantiates TodoItem prefabs, fires OnAllTasksComplete
**HorrorEventManager:** Schedules/triggers events from DayData (flicker, creak, moved object, phantom UI)

> **Current reality (Week 1):** All of the above (except `HorrorEventManager` and `TodoListUI`) is consolidated into a single `GameManager`.

> **Latest implemented additions (April 2026):**
> - `GameOverUI` subscribes to `OnGameLost` and runs cinematic lose sequence.
> - `VictoryUI` subscribes to `OnGameWon` and runs cinematic win sequence.
> - `GameManager.ResetGameState()` resets persistent singleton state before reload.
> - Win/Lose buttons accept mouse plus Enter/Space using Input System.
> - `InteractionManager` camera lookup has reload-safe fallbacks.
> - `CrosshairUI` — center-screen dot that turns green when aimed at a valid interactable. Hidden while Activity Guide is open, during activity execution, and after game ends. Driven by `InteractionManager.IsLookingAtInteractable` (expression-body property, no events). Scene setup: Image (Knob sprite, 8×8) on main Canvas with `CrosshairUI` component attached.

---

## Activity Cinematics Pattern

Three components handle player immersion during activity execution:

**`PlayerMovementLocker`** — on Player root. Subscribes to `ActivityExecutor` events, sets `FirstPersonController.MovementLocked`. Blocks WASD for every activity automatically. No per-activity config.

**`ActivityAmbientAudio`** — on any InteractableObject. Loops a clip for one specific activity type. Set `_targetActivity` in Inspector. Multiple instances fine (one per object).

**`ActivityCinematic`** (file: `TVActivityCinematic.cs`) — on any object needing a sit/stand sequence. Set `_targetActivity` from dropdown. Rotates player yaw toward the object, lerps camera height down (sit), optionally pitches toward `_screenTarget`, plays `VideoPlayer` (optional). On end: restores height only — pitch stays where player left it. Look locked during 0.6s transitions only.

`FirstPersonController` was extended with:
- `MovementLocked` — skips horizontal movement, keeps gravity
- `LookLocked` — skips `CameraRotation()` in `LateUpdate()`
- `CinemachineTargetPitch` — public read/write of internal pitch to prevent mouse-look snapping after cinematic

**Adding cinematics to a new activity:** Add `ActivityCinematic` to the object, set `_targetActivity` dropdown — done. VideoPlayer and audio fields are all optional (null-checked).

**Exception — `GoToBed`:** Zero-duration, `OnActivityStarted` never fires. Fade-to-black is handled by `GameManager.AdvanceDay()`. Do not use `ActivityCinematic` for the bed.

---

## Anti-Patterns to Avoid

### ❌ Direct Cross-System References

```csharp
// BAD: FindObjectOfType<FinancialManager>().AddIncome(50);
// GOOD: OnActivityCompleted?.Invoke(activityData); // FinancialManager listens
```

### ❌ Hardcoded Game Data

```csharp
// BAD: if (currentDay == 5) { income = 120f; }
// GOOD: income = CalculatePayout(activityData, skillLevel, booksRead);
```

### ❌ Building Out of Order

```csharp
// BAD: Building TodoListUI before GameManager → NullReferenceException
// GOOD: Phase 2 (GameManager) → Phase 3 (TodoListUI)
```

### ❌ Skipping Debug Controls

```csharp
// ALWAYS ADD debug keys (current bindings via InputSystem_Actions):
// F1 - Complete current slot (Tutorial)
// F2 - Advance day
// F3 - Add £650
// F4 - Lose 20 sanity
// F5 - Trigger flicker event
// F6 - Trigger shadow event
// F8 - Add 60 minutes (FreeForm only)
// Tab - Toggle Activity Guide
```

---

## Common Gotchas

1. **DontDestroyOnLoad duplicates:** Always check `if (Instance != null)` in Awake
2. **Events not firing:** Null check before invoke: `OnBalanceChanged?.Invoke(amount)`
3. **Activity Guide open during interaction:** `InteractionManager` checks `ActivityGuideUI.IsOpen` — always suppress input when guide is open
4. **FreeForm sleep never advancing day:** `GoToBed` has `timeMinutes = 0` so it won't drain the time budget. It is special-cased in `GameManager.CompleteActivity()` to call `AdvanceDay()` directly.
5. **DayConfig.slots is null on Day 2+:** `DayConfig` has two constructors. FreeForm days set `slots = null` and use `availableActivities[]` instead. Always null-check `slots` before accessing.

---

**Unity 6 URP** | **Scene Setup:** Managers on "GameManagers" GameObject with DontDestroyOnLoad
