# Looped In - Game Design Document

## Core Game Loop

**Objective:** Survive 120 days, earn £50,000, manage sanity while horror intensifies.

**Daily Structure:**
1. Wake up → TodoList shows 4 sequential slots
2. Complete slots in forced order (Drink → Money → Eat → Free Time on Day 1)
3. Each slot unlocks the next
4. After all slots complete → Sleep enabled
5. Sleep → Advance to next day

---

## Slot-Based Activity System

### Core Concept
- **NOT** a checkbox task list
- **4 Required Slots per day:** Eat, Drink, Money, Free Time
- Each slot contains **1-3 activity options** (increases over time)
- Activities are **physically located** in the room
- Player **approaches object** → **presses E** → **popup menu** → **selects activity**

### Slot Categories

**SlotType Enum:**
```csharp
public enum SlotType { Eat, Drink, Money, FreeTime }
```

**Category String to SlotType Mapping:**
CSV uses string categories ("Eat", "Drink", "Relax", "Money"), but code uses SlotType enum for UI display.

```csharp
public static class CategoryMapper
{
    public static SlotType ToSlotType(string category)
    {
        return category switch
        {
            "Eat" => SlotType.Eat,
            "Drink" => SlotType.Drink,
            "Money" => SlotType.Money,
            "Relax" => SlotType.FreeTime,  // CSV "Relax" → UI "Free Time"
            _ => throw new ArgumentException($"Unknown category: {category}")
        };
    }
    
    public static string ToDisplayName(SlotType slotType)
    {
        return slotType switch
        {
            SlotType.Eat => "Eat",
            SlotType.Drink => "Drink",
            SlotType.Money => "Work",           // "Money" → "Work" for UI
            SlotType.FreeTime => "Free Time",   // "FreeTime" → "Free Time" for UI
            _ => slotType.ToString()
        };
    }
}
```

**Slot Characteristics:**
- **Sequential unlocking:** Only one slot active at a time initially
- **Physical interaction:** Each slot linked to room objects (kitchen, desk, TV, etc.)
- **Multiple options:** Day 1 = 1 option per slot, Day 7 = 2-3 options per slot
- **Options disappear:** Early activities removed as game darkens (horror creep)

---

## Activity Data Structure

### ActivityData.cs
```csharp
[System.Serializable]
public class OutcomeTier
{
    public float chance;        // Probability of this outcome (must sum to 1.0)
    public float payout;        // Fixed dollar amount (Work, Calls, Scratcher)
    public float payout_pct;    // Percentage of wager (Day Trading only)
}

[System.Serializable]
public class ActivityData
{
    [Header("Identity")]
    public int activityID;              // 1-20 from CSV
    public string taskName;             // "Half Grilled Cheese"
    public string category;             // "Eat", "Drink", "Relax", "Money"
    
    [Header("Costs & Wagers")]
    public float costUsd;               // Fixed upfront cost (0 if free)
    public float wagerPct;              // Fraction of balance wagered (Day Trading = 0.3)
    
    [Header("Progression Multipliers")]
    public float multiplierSkillBonus;  // Added per skillLevel (Work = 0.1)
    public float multiplierBookBonus;   // Added per booksRead (Work = 0.02)
    
    [Header("Effects")]
    public int sanityDelta;             // Positive = restore, negative = drain
    public int timeMinutes;             // In-game minutes to complete
    
    [Header("Requirements & Availability")]
    public bool isOptional;             // TRUE = can skip, FALSE = required
    public float minBalanceGate;        // Hidden unless balance >= this (0 = no gate)
    public int unlockDay;               // First day available
    public int removedDay;              // Day silently removed (0 = never)
    
    [Header("Outcome System")]
    public List<OutcomeTier> outcomeTiers;  // Parsed from outcome_tiers JSON
    
    [TextArea(2, 4)]
    public string notes;                // Dev notes, edge cases (Coffee delay, etc.)
}
```

**Data Source:** CSV file with 20 activities (`LoopedIn_Tasks_v9.xlsx - Task Reference.csv`)

**Loading Method:** CSV parser with JsonUtility for `outcome_tiers` column

### Outcome Tier Examples

**Deterministic (Work on Laptop):**
```json
[{"chance":1.0,"payout":100}]
```
→ Always pays $100 × multiplier (base $100/day)

**Binary Risk (Selling Calls):**
```json
[
  {"chance":0.40,"payout":300},
  {"chance":0.60,"payout":100}
]
```
→ 40% for $300, 60% for $100 (before multipliers)

**Lottery (Scratch a Scratcher):**
```json
[
  {"chance":0.20,"payout":0},
  {"chance":0.50,"payout":1},
  {"chance":0.20,"payout":5},
  {"chance":0.10,"payout":20}
]
```
→ 20% lose, 50% win $1, 20% win $5, 10% win $20

**Percentage-based (Day Trading):**
```json
[
  {"chance":0.50,"payout_pct":0},
  {"chance":0.15,"payout_pct":-0.50},
  {"chance":0.10,"payout_pct":-0.90},
  {"chance":0.15,"payout_pct":0.50},
  {"chance":0.10,"payout_pct":0.90}
]
```
→ Wagers 30% of balance (wagerPct), then applies payout_pct to wager

### Payout Calculation

```csharp
float CalculatePayout(ActivityData activity, int skillLevel, int booksRead)
{
    // 1. Roll outcome tier based on chances
    OutcomeTier tier = RollOutcomeTier(activity.outcomeTiers);
    
    // 2. Calculate base payout
    float basePayout;
    if (activity.wagerPct > 0) {
        // Day Trading: wager × payout_pct
        float wager = GameManager.Instance.CurrentBalance * activity.wagerPct;
        basePayout = wager * tier.payout_pct;
    } else {
        // Fixed payout (Work, Calls, Scratcher)
        basePayout = tier.payout;
    }
    
    // 3. Apply progression multipliers
    float multiplier = 1.0f 
        + (skillLevel * activity.multiplierSkillBonus)
        + (booksRead * activity.multiplierBookBonus);
    
    return basePayout * multiplier;
}

OutcomeTier RollOutcomeTier(List<OutcomeTier> tiers)
{
    float roll = Random.value; // 0.0 to 1.0
    float cumulative = 0f;
    
    foreach (var tier in tiers) {
        cumulative += tier.chance;
        if (roll <= cumulative) return tier;
    }
    
    return tiers[tiers.Count - 1]; // Fallback
}
```

---

## Day Data Structure

### DaySlotData.cs
```csharp
[Serializable]
public class DaySlotData
{
    [Header("Slot Info")]
    public SlotType slotType;
    public int slotOrder;                    // 0 = first, 1 = second, etc.
    public bool isUnlocked = false;          // Dynamically changed during day
    
    [Header("Available Activities")]
    public List<int> availableActivityIDs;   // [1, 2] = Half & Full Sandwich
    
    [Header("Status")]
    public bool isCompleted = false;         // Marked when player finishes slot
}
```

### DayData.cs
```csharp
[CreateAssetMenu(fileName = "Day", menuName = "LoopedIn/Day Data")]
public class DayData : ScriptableObject
{
    [Header("Day Info")]
    public int dayNumber;
    
    [Header("Slots & Available Activities")]
    public List<DaySlotData> slots = new List<DaySlotData>();
    
    [Header("Horror Events")]
    public List<string> scriptedEvents = new List<string>();
    
    [TextArea(2, 4)]
    public string notes;
}
```

**Note:** Removed `baseWorkIncome` field. All income now comes from `ActivityData.outcomeTiers` with dynamic multipliers applied at runtime.

---

## Week 1 Day Examples

### Day 1 Configuration

**Slot 0: Drink**
- `slotType: Drink`
- `slotOrder: 0`
- `isUnlocked: true` ← Only unlocked slot at day start
- `availableActivityIDs: [7]` ← Water only
- Location: Kitchen Cabinet

**Slot 1: Money**
- `slotType: Money`
- `slotOrder: 1`
- `isUnlocked: false` ← Unlocks after Drink complete
- `availableActivityIDs: [15]` ← Work on Laptop only
- Location: Work Desk

**Slot 2: Eat**
- `slotType: Eat`
- `slotOrder: 2`
- `isUnlocked: false` ← Unlocks after Money complete
- `availableActivityIDs: [1]` ← Half Grilled Cheese only
- Location: Kitchen Cabinet

**Slot 3: FreeTime**
- `slotType: FreeTime`
- `slotOrder: 3`
- `isUnlocked: false` ← Unlocks after Eat complete
- `availableActivityIDs: [11]` ← Watch TV only
- Location: TV

**Flow:** Drink Water (free) → Work on Laptop (earn $100) → Eat Half Sandwich ($2.50) → Watch TV ($0.50) → Sleep

---

### Day 2 Configuration

**Slot 0: Eat** ← Order changed!
- `slotOrder: 0`
- `isUnlocked: true`
- `availableActivityIDs: [1, 2]` ← Half OR Full Sandwich (first choice!)

**Slot 1: Money**
- `slotOrder: 1`
- `availableActivityIDs: [15]` ← Still only Work on Laptop

**Slot 2: Drink**
- `slotOrder: 2`
- `availableActivityIDs: [7, 8]` ← Water OR Herbal Tea

**Slot 3: FreeTime**
- `slotOrder: 3`
- `availableActivityIDs: [11, 20]` ← Watch TV OR Read a Book

---

### Day 4 Configuration

**Slot 0: Eat**
- `availableActivityIDs: [2, 3]` ← Full Sandwich OR Burger (Half removed!)

**Slot 1: Money**
- `availableActivityIDs: [15, 16]` ← Work OR Selling Calls

**Slot 2: Drink**
- `availableActivityIDs: [8, 9]` ← Herbal Tea OR Coffee (Water removed!)

**Slot 3: FreeTime**
- `availableActivityIDs: [11, 20, 18]` ← TV OR Book OR Scratcher

**Horror creep:** Free options (Water, Half Sandwich) silently disappear.

---

## Interaction System Architecture

### Flow with Visual Guidance
```
Slot unlocks (e.g., Free Time)
  → SlotHelperUI appears with message:
     "It is Free Time! Choose your activity:
      - Watch TV (interact with remote on sofa)
      - Scratch scratchers (interact with scratchers on sofa)  
      - Sleep on sofa (interact with sofa)
      - Read a book (interact with bookshelf)"
  → Player approaches any valid object for that slot
  → InteractionZone highlights/glows when in range
  → Shows "Press E to interact"
  → Player presses E
  → Activity options popup appears (only for THIS object)
  → Player selects specific activity
  → ActivityManager executes activity
  → TodoListManager marks slot complete
  → Unlocks next slot in sequence
```

### Key Components

**0. SlotHelperUI.cs** (new - visual guidance system)
- Appears when slot unlocks
- Shows slot name + list of available activities + where to find them
- Persists until player completes the slot
- Position: Top-center or side panel
- Auto-dismisses after player interacts (optional)

**Example messages:**
```
"Time to Eat! Choose your meal:
 - Half Grilled Cheese ($2.50) - Kitchen Cabinet
 - Full Grilled Cheese ($4.00) - Kitchen Cabinet"

"Time to Work! Choose your task:
 - Work on Laptop (Free, 90min) - Desk
 - Selling Calls (Free, 45min) - Phone on Desk"

"Free Time! Choose your activity:
 - Watch TV ($0.50, 20min) - TV Remote
 - Read a Book (Free, 40min) - Bookshelf  
 - Scratch Scratchers ($2.00, 5min) - Scratchers on Sofa"
```

**1. InteractionZone.cs** (attach to physical objects)
- Detects player proximity (radius check)
- Links to SlotType AND specific activityID
- Highlights/glows when slot is active and player in range
- Shows "Press E to interact" prompt when in range
- Directly executes activity on E press (no popup if only 1 activity)

**2. SlotHelperUI.cs** (NEW - guidance overlay)
- Singleton UI component
- Appears when slot unlocks
- Displays:
  - Slot name: "Time to Eat!" / "Free Time!" / "Time to Work!"
  - List of available activities with locations
  - Cost/time/sanity indicators (optional)
- Stays visible until slot completed
- Position: Top-center as notification banner
- Fades out after player starts an activity (optional)

**3. ActivitySelectorUI.cs** (popup menu UI - OPTIONAL)
- Only used if multiple activities at same physical location
- Example: Kitchen has Half + Full Sandwich available
- Player approaches kitchen → Popup shows both options
- Otherwise, direct interaction (TV Remote → Watch TV immediately)

**4. ActivityManager.cs** (execution logic)
- Validates player can afford activity
- Deducts cost from balance
- Applies sanity change
- Calculates income (for Money activities)
- Starts activity timer (locks player)
- Marks slot complete via TodoListManager

**5. TodoListManager.cs** (sequential flow controller)
- Tracks which slot is currently active
- Marks slots complete
- Unlocks next slot in sequence
- Triggers SlotHelperUI to show guidance
- Checks if all slots done → Enable sleep

---

## Scene Object Setup (Revised with Helper UI)

### Physical Objects with Per-Activity Interaction

**Kitchen Cabinet** (1 object, multiple sub-zones)
```
GameObject: KitchenCabinet
  Children:
    HalfSandwich (visual mesh/icon)
      - InteractionZone (slotType: Eat, activityID: 1)
      - Highlight component (glows when Eat slot active)
      
    FullSandwich (visual mesh/icon)  
      - InteractionZone (slotType: Eat, activityID: 2)
      - Highlight component
      
    Burger (visual mesh/icon)
      - InteractionZone (slotType: Eat, activityID: 3)
      - Highlight component
```

**How it works:**
- Day 1: Only HalfSandwich child is active
- Day 2: HalfSandwich + FullSandwich both active
- Day 4: FullSandwich + Burger active (HalfSandwich disabled)
- When Eat slot unlocks → SlotHelperUI shows "Time to Eat! Half Sandwich - Kitchen"
- Player approaches kitchen → HalfSandwich icon highlights/glows
- Player presses E on HalfSandwich → Directly eats (no popup needed, only 1 item)
- If multiple options → Popup shows just items at THIS location

**Alternative Simpler Approach:**
Keep one InteractionZone on KitchenCabinet → Opens popup → Shows all available Eat activities → Player selects from list (your original design, simpler to implement)

---

### Work Desk
```
GameObject: WorkDesk
  Children:
    Laptop (visual mesh)
      - InteractionZone (slotType: Money, activityID: 15)
      
    Phone (visual mesh)
      - InteractionZone (slotType: Money, activityID: 16)
```

**Day 1:** Only Laptop active
**Day 3+:** Laptop + Phone both active
**Interaction:** SlotHelperUI says "Time to Work! Laptop or Phone on Desk" → Player chooses which to interact with

---

### Free Time Zone (scattered locations)

**TV + Remote**
```
GameObject: TVRemote (on coffee table)
  - InteractionZone (slotType: FreeTime, activityID: 11)
  - Highlight component
```

**Bookshelf**
```
GameObject: Book (on shelf)
  - InteractionZone (slotType: FreeTime, activityID: 20)
  - Highlight component
```

**Sofa Area**
```
GameObject: SofaCushion
  - InteractionZone (slotType: FreeTime, activityID: 10) → Sleep on Sofa

GameObject: ScratchersBox (on side table)
  - InteractionZone (slotType: FreeTime, activityID: 18) → Scratch Scratcher
  
GameObject: MeditationMat (near sofa)
  - InteractionZone (slotType: FreeTime, activityID: 12) → Meditate
```

**Day 1 Free Time:**
- SlotHelperUI: "Free Time! Watch TV - TV Remote"
- Only TV Remote is active/highlighted
- Player approaches, presses E, watches TV

**Day 4 Free Time:**
- SlotHelperUI: "Free Time! Choose:
  - Watch TV - TV Remote
  - Read Book - Bookshelf
  - Scratch Scratchers - Box on Sofa Table"
- All three objects highlighted
- Player chooses which to approach

---

### Bed (special, not slot-based)
```
GameObject: Bed
  - SleepInteractionZone (custom component)
  - Only active when all slots complete
```

---

## Example Player Experience (With SlotHelperUI)

### Day 1 Walkthrough

**Start of Day:**
- TodoList UI (left side):
  ```
  → Drink
    Work   (locked)
    Eat    (locked)
    Free   (locked)
  ```
- **SlotHelperUI appears (top-center):**
  ```
  ┌──────────────────────────────────────────┐
  │ Time to Drink!                           │
  │ • Water (Free) - Kitchen Cabinet         │
  └──────────────────────────────────────────┘
  ```

**1. Approach Kitchen**
- Kitchen Cabinet glows/highlights
- Prompt appears (near object): "Press E to interact"
- Press E
- **No popup needed** - only 1 option (Water)
- Character drinks (2 min)
- Balance: $0 → $0, Sanity: 75 → 76
- SFX: drinking sound

**2. TodoList + SlotHelperUI Updates:**
```
TodoList:                     SlotHelperUI:
✓ Drink                       ┌─────────────────────────────────┐
→ Work                        │ Time to Work!                   │
  Eat    (locked)             │ • Work on Laptop (Free, 90min)  │
  Free   (locked)             │   Work Desk                     │
                              └─────────────────────────────────┘
```

**3. Approach Desk**
- Laptop (on desk) glows
- Prompt: "Press E to interact"
- Press E → Works on laptop (90 min)
- Balance: $0 → $100, Sanity: 76 → 64

**4. TodoList + SlotHelperUI Updates:**
```
TodoList:                     SlotHelperUI:
✓ Drink                       ┌─────────────────────────────────────┐
✓ Work                        │ Time to Eat!                        │
→ Eat                         │ • Half Grilled Cheese ($2.50)       │
  Free   (locked)             │   Kitchen Cabinet                   │
                              └─────────────────────────────────────┘
```

**5. Return to Kitchen**
- Kitchen Cabinet glows again (different context)
- Press E → Eats Half Sandwich
- Balance: $100 → $97.50, Sanity: 64 → 69

**6. TodoList + SlotHelperUI Updates:**
```
TodoList:                     SlotHelperUI:
✓ Drink                       ┌─────────────────────────────────────┐
✓ Work                        │ Free Time!                          │
✓ Eat                         │ • Watch TV ($0.50, 20min)           │
→ Free Time                   │   TV Remote on Coffee Table         │
                              └─────────────────────────────────────┘
```

**7. Approach TV Remote (on coffee table)**
- Remote glows
- Press E → Watches TV (20 min)
- Balance: $97.50 → $97.00, Sanity: 69 → 84

**8. All Slots Complete!**
- SlotHelperUI disappears
- TodoList UI:
  ```
  ✓ Drink
  ✓ Work
  ✓ Eat
  ✓ Free Time
  
  [Go to bed to sleep]
  ```
- Bed glows (entire bed frame)

**9. Approach Bed**
- Prompt: "Press E to Sleep"
- Press E → Sleep sequence → Day 2 begins

---

### Day 7 Walkthrough (Multiple Options Per Slot)

**Start of Day:**
- TodoList:
  ```
  → Eat
    Money  (locked)
    Drink  (locked)
    Free   (locked)
  ```
- **SlotHelperUI:**
  ```
  ┌──────────────────────────────────────────┐
  │ Time to Eat! Choose your meal:           │
  │ • Burger ($8.00, 8min, +15 sanity)       │
  │ • Simple Pizza ($10.00, 8min, +18 sanity)│
  │   → Kitchen Cabinet                      │
  └──────────────────────────────────────────┘
  ```

**1. Approach Kitchen**
- Kitchen Cabinet glows
- Press E
- **Popup appears** (2+ options at same location):
  ```
  ╔═══════════════════════════════════╗
  ║       Choose what to eat          ║
  ╠═══════════════════════════════════╣
  ║ [Burger]                          ║
  ║ $8.00 | 8min | +15 sanity         ║
  ╠═══════════════════════════════════╣
  ║ [Simple Pizza]                    ║
  ║ $10.00 | 8min | +18 sanity        ║
  ╠═══════════════════════════════════╣
  ║              [Cancel]              ║
  ╚═══════════════════════════════════╝
  ```
- Player has $15 from previous day
- Selects Pizza (better sanity)
- Eats → Balance: $15 → $5, Sanity → +18

**2. SlotHelperUI Updates:**
```
┌──────────────────────────────────────────────────────┐
│ Time to Work! Choose your activity:                  │
│ • Work on Laptop (Free, 90min, -12 sanity) - Desk    │
│ • Selling Calls (Free, 45min, -18 sanity) - Phone    │
│ • Day Trading (Needs $500) - Laptop                  │
│ • Learn New Skill (Free, 60min) - Bookshelf          │
└──────────────────────────────────────────────────────┘
```

**3. Player Explores Room**
- Approaches Desk → Laptop + Phone both glow
- Approaches Bookshelf → Book glows
- Player decides: "I'll play it safe, Work on Laptop"
- Approaches Laptop, Press E
- **Popup** (multiple options at desk):
  ```
  ╔═══════════════════════════════════╗
  ║       Choose work activity        ║
  ╠═══════════════════════════════════╣
  ║ [Work on Laptop]                  ║
  ║ Free | 90min | -12 sanity         ║
  ║ Earn: $100                        ║
  ╠═══════════════════════════════════╣
  ║ [Selling Calls]                   ║
  ║ Free | 45min | -18 sanity         ║
  ║ Earn: $100-300 (random)           ║
  ╠═══════════════════════════════════╣
  ║ [Day Trading] (LOCKED)            ║
  ║ Requires $500 balance             ║
  ║ 🔒 You have $5                    ║
  ╠═══════════════════════════════════╣
  ║              [Cancel]              ║
  ╚═══════════════════════════════════╝
  ```
- Selects Work on Laptop → Works → Earns $100

**4. SlotHelperUI Updates:**
```
┌──────────────────────────────────────────┐
│ Time to Drink! Choose:                   │
│ • Herbal Tea ($1.50, 3min) - Kitchen     │
│ • Coffee ($3.50, 3min) - Kitchen         │
└──────────────────────────────────────────┘
```

**5. Approach Kitchen, Choose Coffee**

**6. SlotHelperUI Updates (Free Time - scattered locations!):**
```
┌───────────────────────────────────────────────────────┐
│ Free Time! Relax however you want:                    │
│ • Sleep on Sofa (Free, 30min, +20) - Sofa            │
│ • Meditate (Free, 25min, +18) - Meditation Mat       │
│   (Watch TV no longer available)                      │
└───────────────────────────────────────────────────────┘
```

**7. Player Looks Around**
- Sofa glows (soft pulse)
- Meditation Mat (near sofa) glows
- TV is dark (horror creep - no longer available)
- Player approaches Meditation Mat
- Press E → Meditates (25 min) → Sanity +18

**8. All Complete → Sleep → Day 8**

---

## GameManager Tracking

### Player Progression Fields
```csharp
[Header("Day Management")]
private int _currentDay = 1;
private DayData _currentDayData;

[Header("Financial")]
private float _currentBalance = 0f;

[Header("Sanity")]
private float _currentSanity = 75f;

[Header("Progression")]
private int _booksRead = 0;
private int _skillLevel = 0;

[Header("Time")]
private float _dayTimeRemaining = 360f; // 6 minutes real-time per day (tutorial spec)
```

### Key Methods
```csharp
public void LoadDay(int dayNumber);
public void AdvanceDay();
public void OnBookRead();          // _booksRead++
public void OnSkillLearned();      // _skillLevel++

public int GetSkillLevel() => _skillLevel;
public int GetBooksRead() => _booksRead;
```

---

## CSV Data Loading

### CSV Parser with JSON Handling
```csharp
public static class ActivityCSVLoader
{
    public static List<ActivityData> LoadFromCSV(string csvText)
    {
        List<ActivityData> activities = new List<ActivityData>();
        string[] lines = csvText.Split('\n');
        
        // Skip first 3 lines (title, description, header)
        for (int i = 3; i < lines.Length; i++)
        {
            if (string.IsNullOrWhiteSpace(lines[i])) continue;
            
            string[] values = ParseCSVLine(lines[i]); // Handle commas in JSON
            if (values.Length < 15) continue;
            
            ActivityData activity = new ActivityData
            {
                activityID = int.Parse(values[0]),
                taskName = values[1],
                category = values[2],
                costUsd = ParseFloat(values[3]),
                wagerPct = ParseFloat(values[4]),
                multiplierSkillBonus = ParseFloat(values[5]),
                multiplierBookBonus = ParseFloat(values[6]),
                sanityDelta = int.Parse(values[7]),
                timeMinutes = int.Parse(values[8]),
                isOptional = values[9].ToUpper() == "TRUE",
                minBalanceGate = ParseFloat(values[10]),
                unlockDay = int.Parse(values[11]),
                removedDay = int.Parse(values[12]),
                outcomeTiers = ParseOutcomeTiers(values[13]),
                notes = values[14]
            };
            
            activities.Add(activity);
        }
        
        return activities;
    }
    
    private static List<OutcomeTier> ParseOutcomeTiers(string json)
    {
        if (json == "—" || string.IsNullOrEmpty(json)) 
            return new List<OutcomeTier>();
        
        // Unity JsonUtility requires wrapper for arrays
        string wrapped = "{\"tiers\":" + json + "}";
        OutcomeTierWrapper wrapper = JsonUtility.FromJson<OutcomeTierWrapper>(wrapped);
        return wrapper.tiers;
    }
    
    private static string[] ParseCSVLine(string line)
    {
        // Custom parser to handle JSON with commas inside quotes
        List<string> values = new List<string>();
        bool inQuotes = false;
        StringBuilder current = new StringBuilder();
        
        foreach (char c in line)
        {
            if (c == '"') inQuotes = !inQuotes;
            else if (c == ',' && !inQuotes)
            {
                values.Add(current.ToString().Trim());
                current.Clear();
            }
            else current.Append(c);
        }
        values.Add(current.ToString().Trim());
        
        return values.ToArray();
    }
    
    private static float ParseFloat(string value)
    {
        if (string.IsNullOrEmpty(value) || value == "0") return 0f;
        return float.Parse(value);
    }
}

[System.Serializable]
public class OutcomeTierWrapper
{
    public List<OutcomeTier> tiers;
}
```

**Usage:**
```csharp
// In ActivityDatabase.cs Awake():
TextAsset csvFile = Resources.Load<TextAsset>("LoopedIn_Tasks");
List<ActivityData> allActivities = ActivityCSVLoader.LoadFromCSV(csvFile.text);
```

---

## Week 1 Activity Unlock Schedule

**Day 1:** 4 activities (1 per slot)
- Drink: Water
- Money: Work on Laptop
- Eat: Half Grilled Cheese
- Free: Watch TV

**Day 2:** 7 activities total
- Eat: Half OR Full Grilled Cheese ← First choice
- Money: Work on Laptop
- Drink: Water OR Herbal Tea
- Free: Watch TV OR Read a Book

**Day 3:** 7 activities (no new, Selling Calls added but same count)
- Eat: Half OR Full Grilled Cheese
- Money: Work on Laptop OR Selling Calls ← First risky work
- Drink: Water OR Herbal Tea
- Free: Watch TV OR Read a Book OR Wash Face

**Day 4:** 8 activities (Half Sandwich removed, Burger added)
- Eat: Full Grilled Cheese OR Burger ← Half silently gone
- Money: Work on Laptop OR Selling Calls
- Drink: Herbal Tea OR Coffee ← Water silently gone
- Free: Watch TV OR Read a Book OR Scratch a Scratcher

**Day 5:** Same as Day 4 (no changes)

**Day 6:** 7 activities (books removed, sofa added)
- Eat: Burger OR Simple Pizza ← Full Grilled Cheese gone
- Money: Work on Laptop OR Selling Calls
- Drink: Herbal Tea OR Coffee
- Free: Watch TV OR Sleep on Sofa ← Books gone

**Day 7:** 8 activities (Day Trading & Meditate added)
- Eat: Burger OR Simple Pizza
- Money: Work on Laptop OR Selling Calls OR Day Trading ← Requires $500
- Drink: Herbal Tea OR Coffee
- Free: Sleep on Sofa OR Meditate ← TV gone

**Horror Creep Pattern:**
- Free options disappear (Water, Half Sandwich)
- Costs increase (Simple Pizza $10 vs Half Sandwich $2.50)
- Safe activities removed (TV gone by Day 7)
- Risky/gambling options appear (Day Trading, Scratcher)

---

## Dynamic Day Generation (Days 8-120)

### Hybrid System: Manual Week 1 + Dynamic Generation

**Days 1-7:** Manual DayData ScriptableObject assets (full designer control)
**Days 8-120:** Runtime generation using context-based rules + phase configs

### Context-Based Slot Order System

**Decision Tree (Evaluated Daily):**
```csharp
public static class SlotOrderGenerator
{
    // Fixed thresholds across all phases
    private const float SANITY_CRISIS_THRESHOLD = 30f;
    private const float BALANCE_POVERTY_THRESHOLD = 50f;
    
    public static List<SlotType> GenerateSlotOrder(int day, float sanity, float balance)
    {
        // Week 1 uses manual DayData assets
        if (day <= 7) return null; // Load from asset
        
        // Priority 1: Sanity Crisis (restore first)
        if (sanity < SANITY_CRISIS_THRESHOLD) {
            return new List<SlotType> { 
                SlotType.FreeTime,  // Restore sanity urgently
                SlotType.Drink,     // Quick boost
                SlotType.Eat,       // Basic sustenance
                SlotType.Money      // Work last (drains sanity)
            };
        }
        
        // Priority 2: Balance Crisis (earn money first)
        if (balance < BALANCE_POVERTY_THRESHOLD) {
            return new List<SlotType> { 
                SlotType.Money,     // Earn income urgently
                SlotType.Eat,       // Minimize costs after earning
                SlotType.Drink,     // Cheap restore
                SlotType.FreeTime   // Relax after work
            };
        }
        
        // Normal: Random shuffle (variety)
        List<SlotType> slots = new List<SlotType> { 
            SlotType.Eat, SlotType.Drink, SlotType.Money, SlotType.FreeTime 
        };
        return slots.OrderBy(x => Random.value).ToList();
    }
}
```

**GameManager.LoadDay() Logic:**
```csharp
public void LoadDay(int dayNumber)
{
    if (dayNumber <= 7) {
        // Load manual asset for Week 1
        _currentDayData = Resources.Load<DayData>($"Days/Day{dayNumber}");
    } else {
        // Generate day dynamically
        _currentDayData = DayGenerator.GenerateDay(
            dayNumber, 
            _currentSanity, 
            _currentBalance,
            GetCurrentPhase(dayNumber)
        );
    }
    
    TodoListManager.Instance.LoadSlots(_currentDayData.slots);
}
```

### Dynamic Activity Selection

**Available Activities Query:**
```csharp
public static class ActivityQuery
{
    public static List<int> GetAvailableActivities(int currentDay, SlotType slotType)
    {
        return ActivityDatabase.Instance.GetAll()
            .Where(a => CategoryMapper.ToSlotType(a.category) == slotType)
            .Where(a => a.unlockDay <= currentDay)
            .Where(a => a.removedDay == 0 || a.removedDay > currentDay)
            .Where(a => a.minBalanceGate <= GameManager.Instance.CurrentBalance)
            .Select(a => a.activityID)
            .ToList();
    }
}
```

---

## Four-Phase Horror System

### Phase Structure (Per-Phase ScriptableObject Assets)

**Resources/Phases/Phase1_Learning.asset**
**Resources/Phases/Phase2_Escalation.asset**
**Resources/Phases/Phase3_HorrorPeak.asset**
**Resources/Phases/Phase4_Endgame.asset**

```csharp
[CreateAssetMenu(fileName = "Phase", menuName = "LoopedIn/Game Phase")]
public class GamePhaseConfig : ScriptableObject
{
    [Header("Phase Identity")]
    public string phaseName;
    public int startDay;
    public int endDay;
    
    [Header("Context Thresholds (for horror triggers)")]
    public float sanityCrisisThreshold = 30f;    // Horror event when below
    public float balancePovertyThreshold = 50f;  // Horror event when below
    
    [Header("Horror Configuration")]
    [Range(0f, 1f)]
    public float baseHorrorChance = 0.1f;              // Daily random event chance
    [Range(0f, 1f)]
    public float sanityTriggeredChance = 0.3f;         // When sanity < threshold
    [Range(0f, 1f)]
    public float balanceTriggeredChance = 0.2f;        // When balance < threshold
    
    [Header("Horror Events")]
    public List<string> availableHorrorEventIDs;       // Event pool for this phase
    public List<MilestoneEventConfig> milestoneEvents; // Fixed story beats
    
    [Header("Economic Pressure")]
    public float costInflationMultiplier = 1.0f;       // Multiply all costs
    
    [TextArea(2,4)]
    public string phaseDescription;
}

[Serializable]
public class MilestoneEventConfig
{
    public int dayNumber;              // Exact day OR
    public int randomRangeStart;       // Random between start-end (0 = use exact day)
    public int randomRangeEnd;
    public string eventID;
    public HorrorIntensity intensity;
}
```

### Phase 1: Learning (Days 1-30)

```yaml
phaseName: "The First Month"
startDay: 1
endDay: 30

sanityCrisisThreshold: 30
balancePovertyThreshold: 50

baseHorrorChance: 0.05 (5%)
sanityTriggeredChance: 0.20 (20%)
balanceTriggeredChance: 0.15 (15%)

availableHorrorEventIDs:
  - light_flicker_brief
  - distant_creak
  - shadow_at_edge
  - temperature_drop

milestoneEvents:
  - Day 15 (fixed): first_flicker (Low intensity)

costInflationMultiplier: 1.0 (normal prices)

phaseDescription: "Something feels off, but you can manage. The rent is due in 90 days."
```

### Phase 2: Escalation (Days 31-60)

```yaml
phaseName: "The Descent"
startDay: 31
endDay: 60

sanityCrisisThreshold: 30
balancePovertyThreshold: 50

baseHorrorChance: 0.15 (15%)
sanityTriggeredChance: 0.40 (40%)
balanceTriggeredChance: 0.30 (30%)

availableHorrorEventIDs:
  - ...Phase 1 events...
  - multiple_objects_moved
  - door_slam
  - tv_static_interrupt
  - phantom_footsteps
  - full_darkness
  - phone_ring_no_caller

milestoneEvents:
  - Day 30 (fixed): object_moved (Medium)
  - Days 40-50 (random): phantom_ui_glitch (Medium)
  - Day 60 (fixed): shadow_figure (High)

costInflationMultiplier: 1.2 (20% price increase)

phaseDescription: "The walls whisper. Your savings dwindle. 60 days left."
```

### Phase 3: Horror Peak (Days 61-90)

```yaml
phaseName: "The Breaking Point"
startDay: 61
endDay: 90

sanityCrisisThreshold: 30
balancePovertyThreshold: 50

baseHorrorChance: 0.30 (30%)
sanityTriggeredChance: 0.60 (60%)
balanceTriggeredChance: 0.50 (50%)

availableHorrorEventIDs:
  - ...Phase 1+2 events...
  - shadow_figure_doorway
  - scratching_inside_walls
  - face_in_mirror
  - writing_on_wall_appears
  - entity_chase_sequence
  - blood_drip_ceiling

milestoneEvents:
  - Days 65-75 (random): High intensity event
  - Days 76-85 (random): Critical intensity event
  - Day 90 (fixed): full_horror_reveal (Critical)

costInflationMultiplier: 1.5 (50% price increase)

phaseDescription: "It knows you're here. Money is meaningless. 30 days to escape."
```

### Phase 4: Endgame (Days 91-120)

```yaml
phaseName: "Survival Mode"
startDay: 91
endDay: 120

sanityCrisisThreshold: 30
balancePovertyThreshold: 50

baseHorrorChance: 0.50 (50%)
sanityTriggeredChance: 0.80 (80%)
balanceTriggeredChance: 0.70 (70%)

availableHorrorEventIDs:
  - ...All previous events...
  - time_loop_glitch
  - phantom_ui_corruption
  - entity_always_present
  - reality_fracture

milestoneEvents:
  - Day 95, 100, 105, 110, 115 (fixed): Critical intensity events
  - Day 120 (fixed): finale_event (if reached)

costInflationMultiplier: 2.0 (100% price increase - doubled)

phaseDescription: "There is no escape. Only survival. One more day."
```

### Phase Transition System (Gradual Blend)

**Last 5 days of each phase blend into next:**
```csharp
public class PhaseManager : MonoBehaviour
{
    public GamePhaseConfig GetCurrentPhaseBlended(int currentDay)
    {
        GamePhaseConfig currentPhase = GetPhaseForDay(currentDay);
        
        // Check if in transition period (last 5 days)
        int daysUntilPhaseEnd = currentPhase.endDay - currentDay;
        
        if (daysUntilPhaseEnd < 5 && daysUntilPhaseEnd >= 0) {
            GamePhaseConfig nextPhase = GetPhaseForDay(currentDay + 6);
            float blendFactor = (5 - daysUntilPhaseEnd) / 5f; // 0.0 to 1.0
            
            return BlendPhases(currentPhase, nextPhase, blendFactor);
        }
        
        return currentPhase;
    }
    
    private GamePhaseConfig BlendPhases(GamePhaseConfig from, GamePhaseConfig to, float t)
    {
        GamePhaseConfig blended = ScriptableObject.CreateInstance<GamePhaseConfig>();
        
        blended.baseHorrorChance = Mathf.Lerp(from.baseHorrorChance, to.baseHorrorChance, t);
        blended.sanityTriggeredChance = Mathf.Lerp(from.sanityTriggeredChance, to.sanityTriggeredChance, t);
        blended.balanceTriggeredChance = Mathf.Lerp(from.balanceTriggeredChance, to.balanceTriggeredChance, t);
        blended.costInflationMultiplier = Mathf.Lerp(from.costInflationMultiplier, to.costInflationMultiplier, t);
        
        // Merge event pools (both phases' events available during transition)
        blended.availableHorrorEventIDs = from.availableHorrorEventIDs
            .Union(to.availableHorrorEventIDs)
            .ToList();
        
        return blended;
    }
}
```

---

## Horror Event System

### Dual Trigger System

**1. Milestone Events (Fixed/Variable Story Beats)**
**2. Sanity-Triggered Events (Reactive)**
**3. Balance-Triggered Events (Economic Pressure)**

```csharp
public class HorrorEventManager : MonoBehaviour
{
    private Dictionary<string, int> _eventCooldowns = new();
    private bool _hasTriggeredDailyEvent = false;
    
    public void OnDayStart(int day)
    {
        _hasTriggeredDailyEvent = false;
        DecrementCooldowns();
        
        GamePhaseConfig phase = PhaseManager.Instance.GetCurrentPhaseBlended(day);
        
        // 1. Check Milestone Events (highest priority)
        if (CheckMilestoneEvent(day, phase)) return;
        
        // 2. Check Sanity Threshold Trigger
        if (CheckSanityThresholdEvent(phase)) return;
        
        // 3. Check Balance Threshold Trigger
        if (CheckBalanceThresholdEvent(phase)) return;
        
        // 4. Random Daily Horror Event (base chance)
        CheckRandomDailyEvent(phase);
    }
    
    private bool CheckMilestoneEvent(int day, GamePhaseConfig phase)
    {
        foreach (var milestone in phase.milestoneEvents) {
            bool shouldTrigger = false;
            
            if (milestone.randomRangeStart == 0) {
                // Fixed day milestone
                shouldTrigger = (day == milestone.dayNumber);
            } else {
                // Variable range milestone
                if (day >= milestone.randomRangeStart && day <= milestone.randomRangeEnd) {
                    // Roll once per day in range
                    float chance = 1f / (milestone.randomRangeEnd - milestone.randomRangeStart + 1);
                    shouldTrigger = Random.value < chance;
                }
            }
            
            if (shouldTrigger) {
                TriggerHorrorEvent(milestone.eventID, milestone.intensity);
                return true;
            }
        }
        return false;
    }
    
    private bool CheckSanityThresholdEvent(GamePhaseConfig phase)
    {
        float sanity = GameManager.Instance.CurrentSanity;
        
        if (sanity < phase.sanityCrisisThreshold && !_hasTriggeredDailyEvent) {
            if (Random.value < phase.sanityTriggeredChance) {
                string eventID = GetWeightedRandomEvent(phase, HorrorIntensity.Medium);
                TriggerHorrorEvent(eventID);
                _hasTriggeredDailyEvent = true;
                return true;
            }
        }
        return false;
    }
    
    private bool CheckBalanceThresholdEvent(GamePhaseConfig phase)
    {
        float balance = GameManager.Instance.CurrentBalance;
        
        if (balance < phase.balancePovertyThreshold && !_hasTriggeredDailyEvent) {
            if (Random.value < phase.balanceTriggeredChance) {
                string eventID = GetWeightedRandomEvent(phase, HorrorIntensity.Low);
                TriggerHorrorEvent(eventID);
                _hasTriggeredDailyEvent = true;
                return true;
            }
        }
        return false;
    }
    
    private void CheckRandomDailyEvent(GamePhaseConfig phase)
    {
        if (!_hasTriggeredDailyEvent && Random.value < phase.baseHorrorChance) {
            string eventID = GetWeightedRandomEvent(phase, HorrorIntensity.Low);
            TriggerHorrorEvent(eventID);
            _hasTriggeredDailyEvent = true;
        }
    }
    
    private string GetWeightedRandomEvent(GamePhaseConfig phase, HorrorIntensity preferredIntensity)
    {
        // Filter by cooldown (event hasn't occurred recently)
        List<string> availableEvents = phase.availableHorrorEventIDs
            .Where(id => !_eventCooldowns.ContainsKey(id) || _eventCooldowns[id] <= 0)
            .ToList();
        
        if (availableEvents.Count == 0) {
            // All on cooldown, pick least recently used
            availableEvents = phase.availableHorrorEventIDs;
        }
        
        // Weighted random (more intense events = rarer)
        // TODO: Implement weighting based on intensity
        string selected = availableEvents[Random.Range(0, availableEvents.Count)];
        
        // Set cooldown (can't repeat for 5 days)
        _eventCooldowns[selected] = 5;
        
        return selected;
    }
    
    private void DecrementCooldowns()
    {
        List<string> keys = new List<string>(_eventCooldowns.Keys);
        foreach (string key in keys) {
            _eventCooldowns[key]--;
        }
    }
    
    private void TriggerHorrorEvent(string eventID, HorrorIntensity intensity = HorrorIntensity.Medium)
    {
        // Execute horror event (lights flicker, audio, entity spawn, etc.)
        Debug.Log($"Horror Event: {eventID} (Intensity: {intensity})");
        // TODO: Implement actual event execution
    }
}

public enum HorrorIntensity { Low, Medium, High, Critical }
```

### Horror Event Data Structure

```csharp
[CreateAssetMenu(fileName = "HorrorEvent", menuName = "LoopedIn/Horror Event")]
public class HorrorEventData : ScriptableObject
{
    [Header("Identity")]
    public string eventID;
    public string eventName;
    public HorrorIntensity intensity;
    
    [Header("Effects")]
    public float duration;              // 0 = instant
    public int sanityDelta;             // Sanity loss/gain
    public bool blocksPlayerMovement;
    public bool disableLights;
    public bool spawnEntity;
    
    [Header("Audio/Visual")]
    public AudioClip audioClip;
    public GameObject vfxPrefab;
    public string animationTrigger;
    
    [TextArea(2,4)]
    public string description;
}
```

**Example Events Pool (Create as ScriptableObjects):**
```
Resources/HorrorEvents/
    light_flicker_brief.asset
    distant_creak.asset
    shadow_figure_doorway.asset
    entity_chase_sequence.asset
    full_horror_reveal.asset
    ...etc (15-20 events total)
```

---

## Implementation Priority (Phase 2)

### Step 1: Create 10 Activities (Week 1 only)
IDs needed: 1, 2, 3, 7, 8, 9, 11, 15, 18, 20

**Via CSV parser:**
1. Create ActivityDatabase.cs with static dictionary
2. Load CSV from Resources on game start
3. GetActivity(int id) returns ActivityData

### Step 2: Create 7 DayData Assets (Days 1-7)
Each with 4 DaySlotData entries, proper slot order, correct activity IDs
- Days 1-7 manually configured (designer control)
- Full control over slot order, activity selection, scripted events

### Step 3: Create 4 Phase Config Assets (for Days 8-120)
**Resources/Phases/ folder:**
- Phase1_Learning.asset (Days 1-30)
- Phase2_Escalation.asset (Days 31-60)
- Phase3_HorrorPeak.asset (Days 61-90)
- Phase4_Endgame.asset (Days 91-120)

Each phase defines:
- Horror event chance thresholds
- Available event pool
- Milestone events
- Cost inflation multiplier

### Step 4: Implement Core Systems

**Essential (Week 1 functionality):**
- GameManager (load days, track progression, sanity, balance)
- ActivityDatabase (CSV loading, GetActivity query)
- TodoListManager (sequential slot flow)
- InteractionZone (proximity + E key)
- ActivitySelectorUI (popup menu)
- ActivityManager (execute activity, update state)
- CategoryMapper (category string → SlotType enum)

**Extended (Days 8-120 functionality):**
- DayGenerator (context-based slot order, activity selection)
- PhaseManager (load phases, blend transitions)
- SlotOrderGenerator (sanity/balance context logic)
- ActivityQuery (unlock_day/removed_day filtering)
- HorrorEventManager (milestone + sanity/balance triggers)

### Step 5: Scene Setup
- Place physical objects (kitchen, desk, TV, sofa, bed, bookshelf)
- Add InteractionZone components with correct SlotTypes + activityIDs
- Create UI prefabs (TodoList, SlotHelperUI, ActivitySelector popup)

### Step 6: Test Day 1-7 Loop (Manual Assets)
- Play through each day
- Verify correct activities available
- Confirm sequential unlocking works
- Check balance/sanity updates correctly
- Test horror milestone event (Day 15 flicker)

### Step 7: Test Days 8-10 (Dynamic Generation)
- Verify context-based slot order (test at sanity < 30, balance < $50)
- Confirm unlock_day/removed_day filtering works
- Test random slot shuffle (normal context)
- Verify horror event triggers (sanity/balance thresholds)

### Step 8: Test Phase Transitions
- Play Days 26-35 (Phase 1 → Phase 2 transition)
- Verify gradual blend (horror chance increases smoothly)
- Confirm cost inflation applies (Day 31+ shows 1.2x prices)
- Test event pool expansion (Phase 2 events appear)

---

## Technical Questions to Resolve

**Time Scaling:**
- CSV shows in-game minutes (90 for Work on Laptop)
- Compression needed: 1 in-game minute = 0.25 real seconds (90min = 22.5 real seconds)
- Or stick with CSV as real-time (90 minutes = 90 real minutes)?
- **Decision needed before implementation**

**Player Movement During Activities:**
- Lock player in place? (Sleep on Sofa = 30 min frozen)
- Allow cancel? (Press ESC to abort activity?)
- Show timer UI? (Progress bar, countdown?)
- **Recommendation:** Lock + timer + cancel option

**Payout Calculation (from CSV outcome_tiers):**
- Roll outcome tier based on chances
- Apply wagerPct for Day Trading
- Apply multipliers: skillLevel × multiplierSkillBonus + booksRead × multiplierBookBonus
- Use CalculatePayout() method from design doc

**Horror Event Execution:**
- Trigger after activity complete? Mid-activity?
- Coroutine for duration-based events (flickering 5 seconds)
- Instant for one-shot events (object moved)
- **Needs implementation in HorrorEventManager.TriggerHorrorEvent()**

---

## Phase 2 Deliverables

**Minimum Viable (Week 1):**
✅ CSV parser loaded
✅ 7 manual DayData assets
✅ GameManager + ActivityDatabase + TodoListManager
✅ Interaction system working
✅ Days 1-7 playable end-to-end

**Extended (Full 120 Days):**
✅ 4 Phase config assets
✅ DayGenerator + SlotOrderGenerator
✅ PhaseManager with gradual blending
✅ HorrorEventManager (3 trigger types)
✅ Days 8-120 dynamically generated
✅ Horror escalation system working

**Future (Phase 3+):**
- Sleep system (insomnia variants)
- Sanity visual effects (screen distortion, audio warping)
- Financial failure conditions (eviction, starvation)
- Win state (reach £50,000, Day 120)

---

## Next Steps

1. ✅ **Design locked** - Systems defined, CSV structure finalized
2. 🔄 **Start Phase 2 implementation:**
   - Create folder structure
   - Implement ActivityData + CSV parser
   - Create GameManager singleton
   - Build 7 manual DayData assets
3. 🔲 **Test Week 1** (Days 1-7)
4. 🔲 **Extend to dynamic generation** (Days 8-120)
5. 🔲 **Implement horror system** (events + phases)
6. 🔲 **Polish & balance** (costs, sanity drain rates, horror frequency)

---

**Current Status:** Systems designed, architecture defined, ready for C# implementation  
**Next Milestone:** Week 1 playable (Days 1-7 with manual assets)
