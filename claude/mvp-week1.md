# Looped In — Week 1 Feature Scope

## Objective

Survive 7 days in a single room, earn £700, keep sanity above 0.

---

## Core Game Loop

1. Wake up → TodoList shows current task
2. Walk to object → Press E → Activity executes
3. Day 1: forced tutorial order. Day 2+: free-form, player chooses when to sleep
4. Sleep → Next day begins
5. Day 7 ends → Win (£700 + sanity > 0) or Lose

---

## Day Structure

| Day | Mode | Notes |
|-----|------|-------|
| 1 | Tutorial | Fixed slot order: Drink → Money → Eat → Free Time → Sleep |
| 2 | FreeForm | Hint shown, 360 min budget |
| 3 | FreeForm | Last day with free Water |
| 4 | FreeForm | Water removed, Coffee unlocks |
| 5 | FreeForm | Horror event: light flicker |
| 6 | FreeForm | Horror event: shadow figure, Sleep on Sofa unlocks |
| 7 | FreeForm | Final day |

---

## Activities (Week 1)

| # | Name | Category | Cost | Income | Sanity | Time | Days |
|---|------|----------|------|--------|--------|------|------|
| 7 | Water | Drink | £0 | — | +1 | 2 min | 1–4 |
| 9 | Coffee | Drink | £3.50 | — | +6 | 3 min | 4–7 |
| 1 | Half Grilled Cheese | Eat | £2.50 | — | +5 | 5 min | 1–7 |
| 15 | Work on Laptop | Money | £0 | +£100 | -12 | 90 min | 1–7 |
| 11 | Watch TV | Relax | £0.50 | — | +15 | 20 min | 1–7 |
| 10 | Sleep on Sofa | Relax | £0 | — | +10 | 30 min | 6–7 |
| 0 | Go to Bed | Sleep | £0 | — | — | Instant | 1–7 |

---

## Win / Lose Conditions

- **Win:** Balance ≥ £700 by end of Day 7 AND sanity > 0
- **Lose (sanity):** Sanity reaches 0 at any point
- **Lose (money):** Day 7 ends with balance < £700

---

## UI Features

- HUD: balance display, sanity bar (color-coded green/yellow/red)
- TodoList panel: current slot (Tutorial) or activity list + time remaining (FreeForm)
- Hint text: slot-specific on Day 1, FreeForm hint on Day 2 only (fades after 5s or first interaction)
- Activity Guide: Tab to open/close, all activities with status indicators, pauses game
- Interaction prompt: object name, cost, sanity delta, time cost (FreeForm)
- Lose screen: cinematic overlay, glitch typewriter, Try Again button
- Victory screen: cinematic overlay, typewriter text, Next Week button
- Win/Lose buttons support mouse click + Enter/Space (Input System)

---

## Horror Events

| Day | Trigger | Effect |
|-----|---------|--------|
| 5 | After working on laptop | Lights flicker 3s, Sanity -10 |
| 6 | After eating | Shadow figure appears 5s, Sanity -15 |

---

## Debug Keys

| Key | Action |
|-----|--------|
| F1 | Complete current slot (Tutorial) |
| F2 | Advance day |
| F3 | Add £650 |
| F4 | Lose 20 sanity |
| F5 | Trigger flicker event |
| F6 | Trigger shadow event |
| F8 | Add 60 minutes (FreeForm only) |
| Tab | Toggle Activity Guide |

---

## Out of Scope for Week 1

- CSV parsing / dynamic activity loading
- Outcome tiers (Scratcher, Calls, Day Trading)
- Skill level / books read system
- Multiple rooms / scene transitions
- Save/load
- Sound design beyond horror stings


---

## Core Game Loop (Week 1)

**Objective:** Survive 7 days, earn £700, keep sanity above 0.

**Daily Structure:**
1. Wake up → See 4 tasks in todo list
2. Complete tasks in order (Drink → Money → Eat → Free Time)
3. Each task: Walk to object → Press E → Activity executes
4. After all 4 complete → Go to bed → Next day
5. Day 7 → Check if you have £700 → Win or Lose

---

## MVP Activities (6 Total)

**We're hardcoding these - No CSV, no procedural generation**

### 1. Water (Drink)
- **Cost:** £0 (Free)
- **Sanity:** +1
- **Time:** 2 minutes
- **Location:** Kitchen Cabinet
- **Available:** Days 1-3 (removed Day 4+)

### 2. Coffee (Drink)
- **Cost:** £3.50
- **Sanity:** +6
- **Time:** 3 minutes
- **Location:** Kitchen Cabinet
- **Available:** Days 4-7 (replaces Water)

### 3. Half Grilled Cheese (Eat)
- **Cost:** £2.50
- **Sanity:** +5
- **Time:** 5 minutes
- **Location:** Kitchen Cabinet
- **Available:** Days 1-7

### 4. Work on Laptop (Money)
- **Cost:** £0 (Free)
- **Sanity:** -12
- **Time:** 90 minutes (compressed to 20 seconds real-time)
- **Income:** +£100
- **Location:** Work Desk
- **Available:** Days 1-7

### 5. Watch TV (Free Time)
- **Cost:** £0.50 (electricity)
- **Sanity:** +15
- **Time:** 20 minutes (compressed to 5 seconds)
- **Location:** TV (interact with remote)
- **Available:** Days 1-6 (removed Day 7 - horror creep)

### 6. Sleep on Bed (End Day)
- **Cost:** £0
- **Sanity:** +10
- **Time:** Instant (fades to next day)
- **Location:** Bed
- **Available:** After all 4 slots complete

---

## Week 1 Day Progression

### Day 1 - Tutorial
**Slot Order:** Drink → Money → Eat → Free Time

**Available Activities:**
- Drink: Water (only option)
- Money: Work on Laptop (only option)
- Eat: Half Grilled Cheese (only option)
- Free Time: Watch TV (only option)

**Starting State:**
- Balance: £0
- Sanity: 75

**Day 1 Flow:**
1. Drink Water → Balance: £0, Sanity: 76
2. Work on Laptop → Balance: £100, Sanity: 64
3. Eat Half Sandwich → Balance: £97.50, Sanity: 69
4. Watch TV → Balance: £97, Sanity: 84
5. Sleep → Balance: £97, Sanity: 94

**End of Day 1:** £97 earned, Sanity healthy

---

### Day 2 - Choices Begin
**Slot Order:** Eat → Money → Drink → Free Time (order changed from Day 1)

**Available Activities:**
- Eat: Half Grilled Cheese
- Money: Work on Laptop
- Drink: Water
- Free Time: Watch TV

**Notes:** Same activities but different order tests player understanding

---

### Day 3 - Comfortable Routine
**Slot Order:** Drink → Eat → Money → Free Time

**Available Activities:**
- Drink: Water
- Eat: Half Grilled Cheese
- Money: Work on Laptop
- Free Time: Watch TV

**Notes:** Last day with free water. Make sure player has routine down.

---

### Day 4 - First Change (Horror Creep)
**Slot Order:** Money → Drink → Eat → Free Time

**Available Activities:**
- Money: Work on Laptop
- Drink: Coffee (Water is gone! Must pay £3.50 now)
- Eat: Half Grilled Cheese
- Free Time: Watch TV

**Horror Moment:** Player approaches kitchen, Water option is missing. Only Coffee available. No explanation. Silent removal.

**Economic Impact:** Days 1-3 earned ~£97/day. Day 4 costs £3.50 more (no free water).

---

### Day 5 - First Horror Event
**Slot Order:** Eat → Money → Drink → Free Time

**Available Activities:**
- Eat: Half Grilled Cheese
- Money: Work on Laptop
- Drink: Coffee
- Free Time: Watch TV

**Scripted Horror Event:** After completing Money slot (working on laptop), lights flicker for 3 seconds. Screen flashes. Sanity drains by -10. Creepy audio sting.

**Player State After Event:** Likely around 50-60 sanity (manageable but noticeable).

---

### Day 6 - Shadow Figure
**Slot Order:** Drink → Money → Eat → Free Time

**Available Activities:**
- Drink: Coffee
- Money: Work on Laptop
- Eat: Half Grilled Cheese
- Free Time: Watch TV

**Scripted Horror Event:** After completing Eat slot, shadow figure appears in corner of room for 5 seconds. Sanity drains by -15. Louder audio. Player can see it if they look around.

**Player State:** Sanity likely 40-50 range. Needs to prioritize Watch TV for restoration.

---

### Day 7 - Finale & Win/Lose Check
**Slot Order:** Money → Eat → Drink → Free Time

**Available Activities:**
- Money: Work on Laptop
- Eat: Half Grilled Cheese
- Drink: Coffee
- Free Time: ~~Watch TV~~ (removed! Horror creep - safe option gone)

**Horror Moment 1:** TV is dark/broken. Can't interact. Free Time slot is STUCK. Player panics.

**Solution:** After 10 seconds of no TV interaction, "Sleep on Sofa" option appears as alternative (free, +10 sanity, completes Free Time slot).

**End of Day 7:**
- **Win Condition:** Balance >= £700 AND Sanity > 0
- **Lose Conditions:** Balance < £700 OR Sanity <= 0

**Expected Final Day Balance:**
- Day 1: £97
- Day 2: £193.50
- Day 3: £290
- Day 4: £383 (lost £3.50 to coffee)
- Day 5: £476.50
- Day 6: £570
- Day 7: £663.50

**Player will be ~£40 short if playing optimally! Creates tension.**

**Solution:** Player must have skipped expensive activities or found way to save. Good design - close call.

---

## Win/Lose Conditions

### Victory (Day 7 End)
**Requirements:**
- Balance >= £700
- Sanity > 0

**Victory Screen:**
```
"You survived the week.
£700 earned. Rent is paid.
But the room still whispers.

Will you return for Week 2?"
```

### Defeat Conditions

**1. Sanity Depleted (Sanity <= 0)**
```
"The shadows consumed you.
Reality fractured.
You couldn't take it anymore.

[Try Again]"
```

**2. Bankruptcy (Balance < 0)**
```
"You can't afford food.
The hunger is too much.
Game Over.

[Try Again]"
```

**3. Day 7 Insufficient Funds (Balance < £700)**
```
"Day 7. You have £[X].
Rent is £700.
You failed.

[Try Again]"
```

---

## Simplified Architecture

### Managers (3 Only - No CSV, No PhaseManager, No Horror Pools)

**1. GameManager.cs**
```csharp
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    
    [Header("Game State")]
    private int _currentDay = 1;
    private float _balance = 0f;
    private float _sanity = 75f;
    
    [Header("Constants")]
    private const float WIN_AMOUNT = 700f;
    private const int MAX_DAYS = 7;
    
    public float Balance => _balance;
    public float Sanity => _sanity;
    public int CurrentDay => _currentDay;
    
    void Awake() {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
    
    void Start() {
        LoadDay(_currentDay);
    }
    
    public void LoadDay(int day) {
        DayConfig config = DayLibrary.GetDay(day);
        TodoListUI.Instance.LoadSlots(config);
    }
    
    public void CompleteActivity(Activity activity) {
        _balance += activity.income;
        _balance -= activity.cost;
        _sanity += activity.sanityDelta;
        _sanity = Mathf.Clamp(_sanity, 0, 100);
        
        UpdateUI();
        CheckLoseConditions();
    }
    
    public void AdvanceDay() {
        _currentDay++;
        
        if (_currentDay > MAX_DAYS) {
            CheckFinalWinCondition();
        } else {
            ShowDayTransition();
            LoadDay(_currentDay);
        }
    }
    
    private void CheckLoseConditions() {
        if (_sanity <= 0) {
            ShowGameOver("Sanity depleted");
        } else if (_balance < 0) {
            ShowGameOver("Bankrupt");
        }
    }
    
    private void CheckFinalWinCondition() {
        if (_balance >= WIN_AMOUNT && _sanity > 0) {
            ShowVictory();
        } else {
            ShowGameOver($"Insufficient funds: £{_balance:F2} / £{WIN_AMOUNT}");
        }
    }
}
```

**2. TodoListUI.cs**
```csharp
public class TodoListUI : MonoBehaviour
{
    public static TodoListUI Instance { get; private set; }
    
    [SerializeField] private TodoSlot[] _slots;
    [SerializeField] private GameObject _sleepButton;
    
    private int _currentSlotIndex = 0;
    
    public void LoadSlots(DayConfig config) {
        _currentSlotIndex = 0;
        
        for (int i = 0; i < _slots.Length; i++) {
            _slots[i].Setup(config.slots[i]);
            _slots[i].SetLocked(i != 0); // Only first slot unlocked
        }
        
        _sleepButton.SetActive(false);
    }
    
    public void CompleteCurrentSlot() {
        _slots[_currentSlotIndex].MarkComplete();
        _currentSlotIndex++;
        
        if (_currentSlotIndex >= _slots.Length) {
            AllSlotsComplete();
        } else {
            _slots[_currentSlotIndex].SetLocked(false);
        }
    }
    
    private void AllSlotsComplete() {
        _sleepButton.SetActive(true);
    }
    
    public SlotType GetCurrentSlotType() {
        return _slots[_currentSlotIndex].SlotType;
    }
}
```

**3. InteractionManager.cs**
```csharp
public class InteractionManager : MonoBehaviour
{
    [SerializeField] private float _interactionRange = 2f;
    [SerializeField] private LayerMask _interactableLayer;
    [SerializeField] private GameObject _promptUI;
    
    private InteractableObject _currentTarget;
    
    void Update() {
        CheckForInteractable();
        
        if (Input.GetKeyDown(KeyCode.E) && _currentTarget != null) {
            _currentTarget.Interact();
        }
    }
    
    private void CheckForInteractable() {
        Ray ray = Camera.main.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2));
        
        if (Physics.Raycast(ray, out RaycastHit hit, _interactionRange, _interactableLayer)) {
            InteractableObject obj = hit.collider.GetComponent<InteractableObject>();
            
            if (obj != null && obj.IsAvailable()) {
                _currentTarget = obj;
                _promptUI.SetActive(true);
                return;
            }
        }
        
        _currentTarget = null;
        _promptUI.SetActive(false);
    }
}
```

---

## Hardcoded Data Structures

### Activity.cs
```csharp
[Serializable]
public class Activity
{
    public string name;
    public float cost;
    public int sanityDelta;
    public int timeMinutes;
    public float income;
}
```

### ActivityLibrary.cs (Hardcoded - No CSV)
```csharp
public static class ActivityLibrary
{
    public static Activity Water = new Activity {
        name = "Water",
        cost = 0,
        sanityDelta = 1,
        timeMinutes = 2,
        income = 0
    };
    
    public static Activity Coffee = new Activity {
        name = "Coffee",
        cost = 3.5f,
        sanityDelta = 6,
        timeMinutes = 3,
        income = 0
    };
    
    public static Activity HalfSandwich = new Activity {
        name = "Half Grilled Cheese",
        cost = 2.5f,
        sanityDelta = 5,
        timeMinutes = 5,
        income = 0
    };
    
    public static Activity WorkOnLaptop = new Activity {
        name = "Work on Laptop",
        cost = 0,
        sanityDelta = -12,
        timeMinutes = 90,
        income = 100
    };
    
    public static Activity WatchTV = new Activity {
        name = "Watch TV",
        cost = 0.5f,
        sanityDelta = 15,
        timeMinutes = 20,
        income = 0
    };
    
    public static Activity SleepOnSofa = new Activity {
        name = "Sleep on Sofa",
        cost = 0,
        sanityDelta = 10,
        timeMinutes = 30,
        income = 0
    };
}
```

### DayConfig.cs
```csharp
public class DayConfig
{
    public int dayNumber;
    public SlotConfig[] slots;
}

public class SlotConfig
{
    public SlotType slotType;
    public Activity[] availableActivities;
}

public enum SlotType { Drink, Money, Eat, FreeTime }
```

### DayLibrary.cs (Hardcoded - 7 Days)
```csharp
public static class DayLibrary
{
    public static DayConfig GetDay(int day) {
        return day switch {
            1 => Day1,
            2 => Day2,
            3 => Day3,
            4 => Day4,
            5 => Day5,
            6 => Day6,
            7 => Day7,
            _ => Day1
        };
    }
    
    private static DayConfig Day1 => new DayConfig {
        dayNumber = 1,
        slots = new[] {
            new SlotConfig { slotType = SlotType.Drink, availableActivities = new[] { ActivityLibrary.Water } },
            new SlotConfig { slotType = SlotType.Money, availableActivities = new[] { ActivityLibrary.WorkOnLaptop } },
            new SlotConfig { slotType = SlotType.Eat, availableActivities = new[] { ActivityLibrary.HalfSandwich } },
            new SlotConfig { slotType = SlotType.FreeTime, availableActivities = new[] { ActivityLibrary.WatchTV } }
        }
    };
    
    private static DayConfig Day2 => new DayConfig {
        dayNumber = 2,
        slots = new[] {
            new SlotConfig { slotType = SlotType.Eat, availableActivities = new[] { ActivityLibrary.HalfSandwich } },
            new SlotConfig { slotType = SlotType.Money, availableActivities = new[] { ActivityLibrary.WorkOnLaptop } },
            new SlotConfig { slotType = SlotType.Drink, availableActivities = new[] { ActivityLibrary.Water } },
            new SlotConfig { slotType = SlotType.FreeTime, availableActivities = new[] { ActivityLibrary.WatchTV } }
        }
    };
    
    // Days 3-7 follow similar pattern with appropriate activities
    // Day 4+: Coffee replaces Water
    // Day 7: WatchTV not available, SleepOnSofa as alternative
}
```

---

## Horror Events (2 Scripted Only)

### HorrorEventManager.cs
```csharp
public class HorrorEventManager : MonoBehaviour
{
    public static HorrorEventManager Instance { get; private set; }
    
    [SerializeField] private GameObject _shadowFigurePrefab;
    [SerializeField] private PostProcessVolume _flickerVolume;
    [SerializeField] private AudioClip _flickerSound;
    [SerializeField] private AudioClip _shadowSound;
    
    private bool _day5EventTriggered = false;
    private bool _day6EventTriggered = false;
    
    void Awake() {
        Instance = this;
    }
    
    public void CheckForHorrorEvents(int day, int slotsCompleted) {
        // Day 5: Light flicker after Money slot (slot index 1 or 2 depending on order)
        if (day == 5 && slotsCompleted == 2 && !_day5EventTriggered) {
            StartCoroutine(TriggerLightFlicker());
            _day5EventTriggered = true;
        }
        
        // Day 6: Shadow figure after Eat slot
        if (day == 6 && slotsCompleted == 3 && !_day6EventTriggered) {
            StartCoroutine(TriggerShadowFigure());
            _day6EventTriggered = true;
        }
    }
    
    private IEnumerator TriggerLightFlicker() {
        AudioSource.PlayClipAtPoint(_flickerSound, Camera.main.transform.position);
        
        // Flicker 3 times over 3 seconds
        for (int i = 0; i < 3; i++) {
            _flickerVolume.weight = 1;
            yield return new WaitForSeconds(0.3f);
            _flickerVolume.weight = 0;
            yield return new WaitForSeconds(0.2f);
        }
        
        GameManager.Instance.ModifySanity(-10);
    }
    
    private IEnumerator TriggerShadowFigure() {
        AudioSource.PlayClipAtPoint(_shadowSound, Camera.main.transform.position);
        
        Vector3 spawnPos = Camera.main.transform.position + Camera.main.transform.forward * 5f + Vector3.right * 3f;
        GameObject shadow = Instantiate(_shadowFigurePrefab, spawnPos, Quaternion.identity);
        
        GameManager.Instance.ModifySanity(-15);
        
        yield return new WaitForSeconds(5f);
        
        Destroy(shadow);
    }
}
```

---

## Scene Setup

### Required GameObjects

**1. Player**
- FPS Controller (Unity's Character Controller)
- Camera with Post-Processing Volume

**2. Room Objects (Interactables)**
- **KitchenCabinet** (InteractableObject)
  - Handles: Water (Days 1-3), Coffee (Days 4-7), HalfSandwich (Days 1-7)
- **WorkDesk** (InteractableObject)
  - Laptop visible
  - Handles: WorkOnLaptop
- **TVRemote** (InteractableObject)
  - On coffee table
  - Handles: WatchTV (disabled Day 7)
- **Sofa** (InteractableObject)
  - Handles: SleepOnSofa (only appears Day 7 when TV fails)
- **Bed** (InteractableObject)
  - Handles: Sleep (end day)

**3. UI Canvas**
- **TodoListPanel** (top-left)
  - 4 TodoSlot prefabs
- **BalanceSanityPanel** (top-right)
  - Balance text: "£[X]"
  - Sanity bar (0-100)
- **InteractionPrompt** (center)
  - "Press E to [Activity Name]"
- **DayTransition** (full-screen overlay)
  - "Day [X]" fade in/out
- **GameOverScreen**
- **VictoryScreen**

---

## Implementation Schedule (3 Months)

### Month 1: Core Systems (Weeks 1-4)

**Week 1: Project Setup**
- Create Unity 6 URP project
- Import FPS controller
- Build basic room with walls, floor
- Add placeholder props (cubes for objects)

**Week 2: GameManager & Data**
- Create GameManager singleton
- Implement Activity, DayConfig, SlotConfig classes
- Create ActivityLibrary with 6 hardcoded activities
- Create DayLibrary with 7 hardcoded day configs
- Test: Load Day 1, verify data accessible

**Week 3: Todo List UI**
- Create TodoListUI with 4 slots
- Implement slot locking/unlocking
- Add checkmarks when complete
- Add "Go to bed" button
- Test: Manually complete slots, verify progression

**Week 4: Interaction System**
- Create InteractableObject base class
- Add raycast detection from camera
- Implement "Press E" prompt UI
- Create InteractableObject instances for all 5 objects
- Test: Walk to objects, see prompt, press E

### Month 2: Activity Execution & Horror (Weeks 5-8)

**Week 5: Activity Execution**
- Link InteractableObject → Activity → GameManager
- Execute activity on E press
- Update balance/sanity in GameManager
- Mark slot complete in TodoListUI
- Test: Complete full Day 1 loop

**Week 6: Day Progression**
- Implement day transition screen
- Connect bed interaction to AdvanceDay()
- Load next day's config
- Add balance/sanity persistence
- Test: Play Days 1-3 sequentially

**Week 7: Horror Event #1 (Light Flicker)**
- Create HorrorEventManager
- Add Post-Processing flicker effect
- Trigger on Day 5 after Money slot
- Add horror audio sting
- Test: Reach Day 5, verify flicker triggers

**Week 8: Horror Event #2 (Shadow Figure)**
- Create shadow figure prefab (simple dark humanoid)
- Spawn in corner on Day 6 after Eat slot
- Add creepy audio
- Destroy after 5 seconds
- Test: Reach Day 6, verify shadow appears

### Month 3: Polish & Balance (Weeks 9-12)

**Week 9: Win/Lose Conditions**
- Implement CheckLoseConditions() during gameplay
- Implement CheckFinalWinCondition() on Day 7 end
- Create GameOver screen UI
- Create Victory screen UI
- Test: Reach all 3 lose conditions, verify screens

**Week 10: Horror Creep Implementation**
- Day 4: Remove Water, add Coffee in KitchenCabinet
- Day 7: Disable TVRemote, add SleepOnSofa to Sofa
- Test: Verify Water disappears Day 4, TV gone Day 7

**Week 11: Balance Tuning**
- Calculate expected balance per day (should reach ~£660-680 by Day 7)
- Adjust costs if player easily reaches £700 or falls short
- Adjust sanity drain/restore if too easy/hard to survive
- Test: Play 10 full runs, track average ending balance/sanity

**Week 12: Final Polish**
- Add sound effects for all activities
- Add ambient room audio
- Improve interaction prompts (activity name, cost, sanity delta)
- Add activity completion feedback ("You worked. +£100, -12 sanity")
- Bug fixes
- Final playtesting with 3-5 external testers

---

## Testing Checklist

### Core Functionality
- [ ] Day 1 loads with 4 correct slots
- [ ] Can complete all 4 activities in order
- [ ] Balance updates correctly after each activity
- [ ] Sanity updates correctly after each activity
- [ ] Slots unlock sequentially (can't skip ahead)
- [ ] "Go to bed" button appears after slot 4
- [ ] Day transitions to Day 2 on sleep
- [ ] Days 2-7 load correctly

### Horror Events
- [ ] Day 5 light flicker triggers after Money slot
- [ ] Flicker drains sanity by -10
- [ ] Day 6 shadow figure spawns after Eat slot
- [ ] Shadow drains sanity by -15
- [ ] Shadow despawns after 5 seconds

### Horror Creep
- [ ] Water available Days 1-3
- [ ] Coffee replaces Water on Day 4
- [ ] Watch TV available Days 1-6
- [ ] Watch TV disabled on Day 7
- [ ] Sleep on Sofa appears as alternative Day 7

### Win/Lose Conditions
- [ ] Sanity reaches 0 → Game Over (sanity depleted)
- [ ] Balance goes negative → Game Over (bankrupt)
- [ ] Day 7 end with £700+ and sanity > 0 → Victory
- [ ] Day 7 end with < £700 → Game Over (insufficient funds)

### UI
- [ ] Todo list displays correctly
- [ ] Checkmarks appear when slots complete
- [ ] Balance displays and updates
- [ ] Sanity bar displays and updates
- [ ] Interaction prompt shows "Press E" near objects
- [ ] Day transition screen shows "Day [X]"

---

## Post-MVP: If Week 1 Succeeds

**Expansion Path:**

1. **Add Week 2 (Days 8-14):**
   - New activities: Burger, Simple Pizza, Selling Calls
   - Increase horror events to 5 total
   - Goal: Reach £1400 by Day 14

2. **Add Month 1 (Days 1-30):**
   - Simple CSV loading (just basic fields, no JSON)
   - Random slot order per day
   - AnimationCurve for horror frequency
   - Goal: Reach £3000 by Day 30

3. **Eventually Full Vision (120 days):**
   - Add everything from main game-design.md
   - Phase system
   - Dynamic generation
   - Complex horror triggers
   - Goal: Reach £50,000 by Day 120

---

## Development Principles for MVP

**Keep It Simple:**
- ❌ No CSV parsing → Hardcode data in C# classes
- ❌ No JSON → Hardcode activity options
- ❌ No procedural generation → 7 manual day configs
- ❌ No complex horror system → 2 scripted events
- ❌ No Save/Load → PlayerPrefs for current day only

**Ship Fast:**
- Every week should have something playable
- Week 4: Can press E on objects
- Week 6: Can complete Day 1
- Week 8: Can see horror events
- Week 12: Can win/lose

**Test Early:**
- Week 6: Get someone to play Day 1
- Week 8: Get feedback on horror events
- Week 10: Ask "Is this fun? Would you play Week 2?"

**Be Ready to Cut:**
- If Month 3 deadline approaching: Cut shadow figure, keep flicker
- If balance is hard: Make goal £600 instead of £700
- If sanity too complex: Remove from game entirely, just focus on money

---

**Current Status:** MVP designed, ready for implementation  
**Next Step:** Create Unity project, implement Week 1-2 of schedule
