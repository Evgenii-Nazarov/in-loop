# MVP Week 1 - Implementation Status

## ✅ Phase 1: Core Scripts Complete

All 14 C# scripts have been implemented for the MVP Week 1 build.

---

## 📁 File Structure Created

```
Assets/Scripts/
├── Core/
│   └── GameManager.cs                   ✅ Central singleton, manages state
├── Data/
│   ├── Activity.cs                      ✅ Data structure for activities
│   ├── SlotType.cs                      ✅ Enum (Drink, Money, Eat, FreeTime)
│   ├── SlotConfig.cs                    ✅ Slot configuration wrapper
│   ├── DayConfig.cs                     ✅ Day configuration (4 slots)
│   ├── ActivityLibrary.cs               ✅ 6 hardcoded activities
│   └── DayLibrary.cs                    ✅ 7 hardcoded day configs
├── UI/
│   ├── TodoSlot.cs                      ✅ Individual slot component
│   ├── TodoListUI.cs                    ✅ Manages 4 slots + sleep button
│   ├── FinancialUI.cs                   ✅ Displays balance
│   └── SanityUI.cs                      ✅ Displays sanity bar
├── Interaction/
│   ├── InteractableObject.cs            ✅ Component for scene objects
│   └── InteractionManager.cs            ✅ Raycast + E key detection
└── Horror/
    └── HorrorEventManager.cs            ✅ 2 scripted events (Day 5, 6)
```

---

## 🎮 System Architecture Summary

### 1. Game State Management
**GameManager** (singleton, persists across scenes)
- Tracks: day number, balance, sanity, current slot
- Events: `OnDayChanged`, `OnBalanceChanged`, `OnSanityChanged`, `OnSlotUnlocked`, `OnAllSlotsComplete`, `OnGameWon`, `OnGameLost`
- Win condition: £700 by Day 7
- Lose condition: Sanity ≤ 0
- **Debug hotkeys:**
  - `F1` - Complete current slot
  - `F2` - Advance day
  - `F3` - Add £650
  - `F4` - Lose 20 sanity

### 2. Data Architecture
**Static Libraries (no CSV parsing for MVP)**
- `ActivityLibrary`: 6 hardcoded activities (Water, Coffee, HalfSandwich, WorkOnLaptop, WatchTV, SleepOnSofa)
- `DayLibrary`: 7 hardcoded day configs with varying slot orders

**Day Configurations:**
- Day 1: Drink → Money → Eat → FreeTime (tutorial)
- Day 2: Eat → Money → Drink → FreeTime
- Day 3: Drink → Eat → Money → FreeTime (last free water)
- Day 4: Money → Drink → Eat → FreeTime (water removed, coffee only!)
- Day 5: Eat → Money → Drink → FreeTime (horror event: flicker)
- Day 6: Drink → Money → Eat → FreeTime (horror event: shadow)
- Day 7: Money → Eat → Drink → FreeTime (TV removed, sofa only!)

### 3. UI System
**TodoListUI** - Displays 4 sequential slots + sleep button
- Subscribes to GameManager events
- Instantiates TodoSlot prefabs
- Updates visual states (locked/unlocked/completed)
- Enables "Go to Bed" button when all slots complete

**HUD Components:**
- `FinancialUI`: Shows current balance + target (£700)
- `SanityUI`: Shows sanity bar with color coding (green/yellow/red)

### 4. Interaction System
**InteractionManager** - Raycasts from camera center
- Detects `InteractableObject` components
- Shows/hides prompt UI
- Handles E key input
- Highlight system for valid targets

**InteractableObject** - Attached to scene objects
- Defines `SlotType` (Drink, Money, Eat, FreeTime)
- Validates interaction (checks current slot matches)
- Processes activity effects (cost, income, sanity)
- Completes slot on successful interaction

### 5. Horror System
**HorrorEventManager** - Triggers scripted events
- Day 5: Light flicker (-10 sanity)
- Day 6: Shadow figure spawn (-15 sanity)
- **Debug hotkeys:**
  - `F5` - Trigger flicker event
  - `F6` - Trigger shadow event

---

## 🔧 Next Steps: Scene Setup

### Step 1: Create Scene Hierarchy

```
SampleScene
├── GameManagers (empty GameObject)
│   ├── GameManager
│   ├── HorrorEventManager
│   └── InteractionManager
├── Player
│   └── Main Camera
├── Room
│   ├── Tap (InteractableObject: Drink)
│   ├── CoffeeMaker (InteractableObject: Drink)
│   ├── Fridge (InteractableObject: Eat)
│   ├── Laptop (InteractableObject: Money)
│   ├── TV (InteractableObject: FreeTime)
│   └── Sofa (InteractableObject: FreeTime)
├── Lighting
│   └── Main Light
├── ShadowSpawnPoint (empty transform)
└── Canvas (UI)
    ├── HUD Panel
    │   ├── Balance Text (FinancialUI)
    │   ├── Target Text
    │   └── Sanity Bar (SanityUI)
    ├── TodoList Panel (TodoListUI)
    │   ├── Day Number Text
    │   ├── Slots Container (vertical layout)
    │   └── Sleep Button
    └── Interaction Prompt Panel
        └── Prompt Text
```

### Step 2: Create TodoSlot Prefab

**GameObject: TodoSlot**
- Canvas Group (alpha, interactable)
- Vertical Layout Group
- Background Image (panel)

**Children:**
1. **SlotTitle** (TextMeshProUGUI) - "Drink", "Money", etc.
2. **ActivityName** (TextMeshProUGUI) - "Water", "Coffee", etc.
3. **Details** (TextMeshProUGUI) - Cost/income/sanity/time
4. **Checkmark** (Image) - Shows when complete

**Assign to TodoListUI:**
- `_slotPrefab` = TodoSlot prefab
- `_slotsContainer` = Slots Container transform

### Step 3: Assign InteractableObject Components

For each room object:

1. **Tap**
   - SlotType: `Drink`
   - InteractionPrompt: "Press E to drink Water"
   - InteractionRadius: 2

2. **Coffee Maker**
   - SlotType: `Drink`
   - InteractionPrompt: "Press E to make Coffee"
   - InteractionRadius: 2

3. **Fridge**
   - SlotType: `Eat`
   - InteractionPrompt: "Press E to eat Half Sandwich"
   - InteractionRadius: 2

4. **Laptop**
   - SlotType: `Money`
   - InteractionPrompt: "Press E to work on Laptop"
   - InteractionRadius: 2

5. **TV**
   - SlotType: `FreeTime`
   - InteractionPrompt: "Press E to watch TV"
   - InteractionRadius: 2.5

6. **Sofa**
   - SlotType: `FreeTime`
   - InteractionPrompt: "Press E to sleep on Sofa"
   - InteractionRadius: 2

**Tag/Layer Setup:**
- Create layer "Interactable"
- Assign all interactable objects to this layer
- Assign `_interactableLayer` in InteractionManager

### Step 4: Configure HorrorEventManager

Assign references:
- `_mainLight` = Main Light in scene
- `_shadowSpawnPoint` = Empty transform in corner of room
- `_horrorAudioSource` = AudioSource component
- `_flickerSound` = Audio clip for flicker
- `_shadowSound` = Audio clip for shadow

Create simple shadow figure prefab:
- Black cube with transparent shader
- Scale: (0.5, 2, 0.2) for humanoid silhouette

### Step 5: Testing Checklist

**Day 1 Flow:**
1. Start game → TodoList shows 4 slots, first unlocked
2. Look at Tap → "Press E to drink Water" appears
3. Press E → Water completed, next slot unlocks
4. Complete Money (Laptop) → Balance: +£100, Sanity: -12
5. Complete Eat (Fridge) → Balance: -£2.50, Sanity: +5
6. Complete FreeTime (TV) → Balance: -£0.50, Sanity: +15
7. "Go to Bed" button enabled → Click → Day 2 starts

**Day 5 Test:**
- Wait 3 seconds → Lights flicker 8 times → -10 sanity

**Day 6 Test:**
- Wait 5 seconds → Shadow appears in corner → Fades after 3s → -15 sanity

**Win Condition:**
- Press F3 seven times → Balance reaches £700 → OnGameWon fires

**Lose Condition:**
- Press F4 six times → Sanity reaches 0 → OnGameLost fires

---

## 🐛 Debugging Tools

### Console Logs
All managers log their actions:
- `"Advanced to Day X"`
- `"Income: +£X | Balance: £X"`
- `"Sanity: +/-X | Current: X"`
- `"Activity 'X' completed"`
- `"Horror Event: Light Flicker"`

### Debug Hotkeys (GameManager)
- **F1** - Complete current slot
- **F2** - Advance day
- **F3** - Add £650
- **F4** - Lose 20 sanity

### Debug Hotkeys (HorrorEventManager)
- **F5** - Trigger light flicker
- **F6** - Trigger shadow figure

### Visual Debugging
- InteractionManager draws raycast line in Scene view (green = hit, red = miss)
- InteractableObject draws interaction radius sphere when selected

---

## ⚠️ Known Limitations (MVP Scope)

1. **No CSV Parsing:** All 6 activities hardcoded in `ActivityLibrary.cs`
2. **No Procedural Generation:** All 7 days hardcoded in `DayLibrary.cs`
3. **Single Activity Per Slot:** No choice system (post-MVP)
4. **Fixed Slot Order:** No context-based reordering (post-MVP)
5. **2 Scripted Events Only:** No dynamic horror system (post-MVP)
6. **No Save System:** Game state resets on restart (post-MVP)
7. **No Audio:** Placeholder AudioSource references (need actual clips)
8. **No Sleep Sequence:** Instant day transition (could add fade later)

---

## 📅 Week-by-Week Implementation Plan

### ✅ Week 1-2: Core Systems (DONE)
- ✅ Data structures (Activity, SlotType, SlotConfig, DayConfig)
- ✅ Static libraries (ActivityLibrary, DayLibrary)
- ✅ GameManager singleton
- ✅ Event system architecture

### → Week 3-4: Interaction System (NEXT)
- **Create scene hierarchy**
- **Setup interactable objects**
- **Create TodoSlot prefab**
- **Wire up UI components**
- **Test basic gameplay loop**

### Week 5-6: UI Polish
- Position and style HUD
- Animation for slot unlocking
- Feedback on interactions (sounds, particles)
- Sleep button functionality

### Week 7-8: Horror Events
- Create shadow figure prefab
- Add horror audio clips
- Test flicker/shadow timing
- Visual effects (post-processing)

### Week 9-10: Balance and Polish
- Playtest full 7 days
- Adjust costs/income/sanity deltas
- Refine horror timing
- Add juice (screen shake, camera effects)

### Week 11-12: Bug Fixes
- Edge case testing
- Performance optimization
- Final playtesting
- Build and release

---

## 🚀 Post-MVP Expansion Path

If Week 1 succeeds:

1. **Week 2 (Days 8-14)**
   - Add 7 more day configs
   - New horror events
   - Introduce choice (2 activities per slot)

2. **Month 1 (Days 1-30)**
   - Simple CSV parsing
   - Load ActivityData from file
   - Expand to 10 activities

3. **Full 120 Days** (see game-design.md)
   - 4-phase system
   - Context-based slot ordering
   - Procedural day generation
   - Dynamic horror triggers
   - All 20 activities from CSV

---

## 📚 Reference Documents

- **mvp-week1.md** - Full MVP design spec (Week 1 only)
- **game-design.md** - Full 120-day vision (post-MVP)
- **claude.md** - Architecture patterns and conventions

---

**Status:** Scripts complete, ready for scene setup.  
**Next Action:** Create scene hierarchy and TodoSlot prefab.
