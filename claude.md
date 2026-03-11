# Looped In - Development Guide

## Project Overview

Horror game built in Unity 6 URP. Player loops through 120 days, completing tasks to earn £50,000 while sanity degrades and horror intensifies.

---

## Core Architecture Principles

### 1. Event-Driven Communication

Systems communicate via events, NOT direct references.

- **Pattern:** Manager fires event → Other systems listen → React accordingly
- **Example:** `FinancialManager.OnBalanceChanged` → `FinancialUI` updates display

### 2. Data-Driven Design

Game content lives in ScriptableObjects, NOT hardcoded in scripts.

- **Pattern:** DayData ScriptableObject defines tasks/income/expenses/events per day
- **Asset creation:** Right-click → Create → LoopedIn → Day Data

### 3. Singleton Managers with Persistence

Core systems use singleton pattern with DontDestroyOnLoad.

- **Managers:** GameManager, FinancialManager, SanityManager, SleepManager, DayLoopManager, HorrorEventManager
- **Pattern:** `public static GameManager Instance { get; private set; }` + `DontDestroyOnLoad(gameObject);`

### 4. Phase-Sequential Development

Complete Phase N before starting Phase N+1 (each phase depends on the previous).

---

## Project Structure

``
Assets/
  Scripts/
    Core/              # Fundamental systems (GameManager, DayLoopManager)
    Managers/          # Specialized managers (Financial, Sanity, Sleep, HorrorEvent)
    Data/              # ScriptableObject definitions (DayData.cs, ActivityData.cs)
    UI/                # UI scripts (TodoListUI, TodoItem, FinancialUI)
    Events/            # Horror event scripts (Month 2-3)
    Sleep/             # Sleep state scripts (Month 1-2)
  Resources/
    Activities/        # ActivityData loaded from CSV
    Days/              # DayData.asset instances (Day1-Day120)
  Prefabs/
    UI/                # UI prefabs (TodoItem, panels)
  Audio/               # Horror sounds, ambient audio, musical stings
  Materials/           # (already exists)
  Scenes/              # SampleScene (main game scene)
  MasterMixer.mixer    # Audio routing (already exists)
``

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
// In FinancialManager:
public event Action<float> OnBalanceChanged;
void AddIncome(float amount) {
    currentBalance += amount;
    OnBalanceChanged?.Invoke(currentBalance);
}

// In FinancialUI:
void Start() { FinancialManager.Instance.OnBalanceChanged += UpdateBalanceDisplay; }
void UpdateBalanceDisplay(float newBalance) { balanceText.text = $"£{newBalance:F2}"; }
```

**Key Events:** OnBalanceChanged, OnTargetReached, OnSanityChanged, OnAllTasksComplete, OnSleepComplete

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

### State Machine Pattern

```csharp
public enum DayState { Working, ReadyToSleep, Sleeping, NewDay }
private DayState currentState = DayState.Working;

void Update() {
    switch (currentState) {
        case DayState.Working: UpdateTimer(); CheckTaskCompletion(); break;
        case DayState.ReadyToSleep: WaitForSleepInput(); break;
    }
}
```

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
// ALWAYS ADD debug keys:
void Update() {
    if (Input.GetKeyDown(KeyCode.F1)) DayLoopManager.Instance.EnableSleep();
    if (Input.GetKeyDown(KeyCode.F2)) GameManager.Instance.AdvanceDay();
    if (Input.GetKeyDown(KeyCode.F3)) FinancialManager.Instance.AddIncome(49000);
}
```

---

## Common Gotchas

1. **DontDestroyOnLoad duplicates:** Always check `if (Instance != null)` in Awake
2. **Events not firing:** Null check before invoke: `OnBalanceChanged?.Invoke(amount)`
3. **ScriptableObject edits:** Changes in Play Mode don't save - edit in Edit Mode
4. **Balance not persisting:** FinancialManager must be singleton, don't reset on day change
5. **Todo list not clearing:** Call `DestroyImmediate` on old items before instantiating new

---

**Unity 6 URP** | **Scene Setup:** Managers on "GameManagers" GameObject with DontDestroyOnLoad
