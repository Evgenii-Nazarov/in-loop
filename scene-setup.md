# Scene Setup Guide - Week 3-4

## Overview

This guide walks you through setting up the Unity scene to make the game playable. All scripts are complete and tested - now we need to build the actual game environment.

**Prerequisites:**
- ✅ All 14 scripts implemented and passing tests
- ✅ Unity 6 URP project open
- ✅ Assembly definitions configured

**Estimated Time:** 4-6 hours

---

## Step 1: Create Scene Hierarchy

### 1.1 Game Managers Container

1. In **SampleScene**, create empty GameObject: `GameManagers`
2. Add three components:
   - **GameManager** script
   - **HorrorEventManager** script  
   - **InteractionManager** script

**Why empty GameObject?** These are singleton managers that should persist across scenes (DontDestroyOnLoad). Keeping them separate prevents conflicts.

### 1.2 Player & Camera

1. Create **Player** GameObject (empty)
2. Add child: **Main Camera**
   - Position: (0, 1.6, -3) - player eye height
   - Rotation: (0, 0, 0)
   - Field of View: 60-70
3. Add **CharacterController** to Player (if using movement)
4. Tag Player as "Player"

### 1.3 Room Environment

Create a simple room structure:

```
Room (empty parent)
├── Floor (Cube: scale 10x0.1x10)
├── Walls (4 cubes positioned as boundaries)
├── Tap (positioned near wall)
├── CoffeeMaker (on counter)
├── Fridge (against wall)
├── Laptop (on desk)
├── TV (mounted or on stand)
└── Sofa (center of room)
```

**Quick Setup:**
- Use placeholder cubes/capsules for now
- Position objects at eye level (1.5-2m high for wall-mounted)
- Leave 2-3 units space between player spawn and objects
- Use Assets from `Assets/Assets/` folders for actual models later

### 1.4 Lighting

1. Create **Directional Light**: `Main Light`
   - Rotation: (50, -30, 0)
   - Intensity: 1
   - Color: Warm white (#FFFFCC)
2. Add **Light** component reference to HorrorEventManager later

### 1.5 Horror Setup

1. Create empty GameObject: `ShadowSpawnPoint`
   - Position: Corner of room, behind player's typical view
   - Position example: (4, 0.5, 4)

### 1.6 Canvas UI

1. Create **Canvas** (Screen Space - Overlay)
2. Add **CanvasScaler**: Reference Resolution 1920x1080, Scale With Screen Size
3. Create three child panels:

```
Canvas
├── HUD Panel (top-left corner)
│   ├── BalanceText (TextMeshProUGUI)
│   ├── TargetText (TextMeshProUGUI)
│   └── SanityBar (Image with fill)
├── TodoListPanel (right side)
│   ├── DayNumberText (TextMeshProUGUI)
│   ├── SlotsContainer (Vertical Layout Group)
│   └── CompletionHintText (TextMeshProUGUI, initially disabled)
└── InteractionPromptPanel (center-bottom)
    └── PromptText (TextMeshProUGUI)
```

**Final Hierarchy Preview:**
```
SampleScene
├── GameManagers
├── Player → Main Camera
├── Room → (6 interactable objects)
├── Main Light
├── ShadowSpawnPoint
└── Canvas → (3 UI panels)
```

---

## Step 2: Create TodoSlot Prefab

### 2.1 Create Base GameObject

1. In scene, create new GameObject: `TodoSlot`
2. Add **Canvas Group** component
   - Alpha: 1
   - Interactable: true
   - Block Raycasts: true
3. Add **Vertical Layout Group**
   - Child Alignment: Upper Center
   - Child Force Expand: Width ON, Height OFF
   - Spacing: 5
4. Add **Image** component (background)
   - Color: Semi-transparent gray (0, 0, 0, 0.7)
5. Add **TodoSlot** script component

### 2.2 Add Child UI Elements

Create 4 children in order:

**1. SlotTitle** (TextMeshProUGUI)
- Text: "DRINK"
- Font Size: 18
- Style: Bold
- Color: White
- Alignment: Center

**2. ActivityName** (TextMeshProUGUI)
- Text: "Water"
- Font Size: 16
- Color: Yellow (#FFFF00)
- Alignment: Center

**3. DetailsText** (TextMeshProUGUI)
- Text: "£0 | +5 sanity | 5s"
- Font Size: 12
- Color: Light gray (#CCCCCC)
- Alignment: Center

**4. Checkmark** (Image)
- Sprite: Checkmark or ✓ symbol
- Color: Green (#00FF00)
- Size: 32x32
- **Initially disabled** (unchecked in Inspector)

### 2.3 Assign TodoSlot Script References

Select TodoSlot GameObject, in Inspector:

- `_slotTitle` → SlotTitle (TextMeshProUGUI)
- `_activityName` → ActivityName (TextMeshProUGUI)
- `_detailsText` → DetailsText (TextMeshProUGUI)
- `_checkmark` → Checkmark (GameObject)
- `_canvasGroup` → Canvas Group (should auto-assign)

### 2.4 Create Prefab

1. Drag `TodoSlot` from Hierarchy → `Assets/Prefabs/UI/` folder
2. Delete original from scene (prefab now exists)
3. Verify prefab opens in Prefab Mode correctly

**Prefab Size:** Set RectTransform width ~300-400, height ~120-150

---

## Step 3: Configure UI Components

### 3.1 TodoListUI Setup

1. Select `TodoListPanel` in Canvas
2. Add **TodoListUI** script component
3. Assign references:
   - `_slotPrefab` → TodoSlot prefab (from Assets/Prefabs/UI/)
   - `_slotsContainer` → SlotsContainer (Transform)
   - `_completionHintText` → CompletionHintText (GameObject)
   - `_dayNumberText` → DayNumberText (TextMeshProUGUI)

**SlotsContainer Setup:**
- Add **Vertical Layout Group**
  - Spacing: 10
  - Child Force Expand: Width ON, Height OFF
- RectTransform: Anchor to top-right, pivot (1, 1)

**CompletionHintText Setup:**
- Position below slots container (Pos Y: 40)
- Text: "✓ All tasks complete! Go to bed to sleep."
- Font Size: 18, Bold, Green color
- Alignment: Center
- Initially disabled (GameObject unchecked in Inspector)
- Only shown when all 4 tasks are complete

### 3.2 FinancialUI Setup

1. Select `BalanceText` in HUD Panel
2. Add **FinancialUI** script component
3. Assign references:
   - `_balanceText` → BalanceText (TextMeshProUGUI)
   - `_targetText` → TargetText (TextMeshProUGUI)

**Text Defaults:**
- BalanceText: "Balance: £0.00"
- TargetText: "Target: £700.00"

**Positioning:**
- Anchor: Top-left (0, 1)
- Position: 20 pixels padding from edges

### 3.3 SanityUI Setup

1. Select `SanityBar` in HUD Panel
2. Add **SanityUI** script component
3. Configure Image component:
   - Image Type: **Filled**
   - Fill Method: Horizontal
   - Fill Origin: Left
   - Fill Amount: 1.0 (100% at start)
4. Assign reference:
   - `_fillImage` → SanityBar (Image)

**Visual Setup:**
- Add background Image (parent) with dark color
- SanityBar should be child of background
- Size: ~200x20 pixels
- Position below balance text

### 3.4 Interaction Prompt Setup

1. Select `InteractionPromptPanel`
2. Position: Center-bottom (anchor 0.5, 0)
3. Size: ~600x100 pixels
4. Select `PromptText`:
   - Font Size: 18
   - Color: White
   - Alignment: Center
   - **Initially disabled**

5. Select `InteractionManager` in GameManagers
6. Assign reference:
   - `_promptText` → PromptText (TextMeshProUGUI)

---

## Step 4: Configure Interactable Objects

### 4.1 Create Interactable Layer

1. Menu: **Edit → Project Settings → Tags and Layers**
2. Add new layer: `Interactable`
3. Assign all 6 room objects to this layer

### 4.2 Add InteractableObject Components

For **each** of the 6 task objects (Tap, CoffeeMaker, Fridge, Laptop, TV, Sofa):

1. Select object in Hierarchy
2. Add **InteractableObject** script component
3. Configure based on table below:

| Object | SlotType | Interaction Prompt | Radius |
|--------|----------|-------------------|--------|
| **Tap** | Drink | "Press E to drink Water" | 2.0 |
| **CoffeeMaker** | Drink | "Press E to make Coffee" | 2.0 |
| **Fridge** | Eat | "Press E to eat Half Sandwich" | 2.0 |
| **Laptop** | Money | "Press E to work on Laptop" | 2.0 |
| **TV** | FreeTime | "Press E to watch TV" | 2.5 |
| **Sofa** | FreeTime | "Press E to rest on Sofa" | 2.0 |

4. Add **Collider** if not present (required for raycasting)
   - Box Collider or Mesh Collider
   - **Is Trigger: OFF** (raycast needs solid collider)

### 4.3 Add Bed Object (Sleep-Only)

Create a 7th interactable object for sleeping (separate from task objects):

1. Create **Bed** GameObject (cube or prefab)
2. Position in bedroom area (e.g., corner of room)
3. Add **InteractableObject** script
4. Configure:
   - **Slot Type**: None (not used for daily tasks)
   - **Interaction Prompt**: "Press E to sleep" (changes to "Press E to Go to Bed" when all tasks complete)
   - **Interaction Radius**: 2.0
   - **Is Bed**: Check this field (special flag)
5. Set **Layer**: Interactable
6. Add **Collider** (Is Trigger: OFF)

**Note:** Bed has special behavior:
- During normal gameplay: Shows "Not ready to sleep yet" message
- After all 4 tasks complete: Prompt changes to "Press E to Go to Bed" and triggers sleep sequence to advance to next day

### 4.4 Configure InteractionManager

1. Select `GameManagers` GameObject
2. Find **InteractionManager** component
3. Assign references:
   - `_playerCamera` → Main Camera
   - `_interactionDistance` → 3.0
   - `_interactableLayer` → Select "Interactable" layer

---

## Step 5: Configure HorrorEventManager

### 5.1 Assign Scene References

1. Select `GameManagers` GameObject
2. Find **HorrorEventManager** component
3. Assign:
   - `_mainLight` → Main Light (Light component)
   - `_shadowSpawnPoint` → ShadowSpawnPoint (Transform)

### 5.2 Create Shadow Figure Prefab

1. Create new **Cube** in scene
2. Name it `ShadowFigure`
3. Scale: (0.5, 2, 0.2) - tall, thin humanoid silhouette
4. Create new Material: `ShadowMaterial`
   - Rendering Mode: Transparent
   - Albedo Color: Black with alpha 0.7 (0, 0, 0, 180)
5. Assign material to cube
6. Add **Animator** (optional, for idle sway animation)
7. Create prefab: Drag to `Assets/Prefabs/Horror/`
8. Delete from scene
9. Assign to HorrorEventManager:
   - `_shadowFigurePrefab` → ShadowFigure prefab

### 5.3 Placeholder Audio

For now, leave audio fields empty:
- `_horrorAudioSource` → (assign AudioSource later)
- `_flickerSound` → (assign audio clip later)
- `_shadowSound` → (assign audio clip later)

**Events will still trigger**, just without sound.

---

## Step 6: Testing & Verification

### 6.1 Pre-Flight Check

Before pressing Play, verify:

- [ ] GameManagers has all 3 script components
- [ ] TodoListUI has prefab and container assigned
- [ ] All 6 interactable objects have components + colliders
- [ ] InteractionManager has camera and layer assigned
- [ ] UI elements visible in Game view
- [ ] No missing references in Inspector (pink warnings)

### 6.2 Day 1 Gameplay Test

Press **Play** and complete this flow:

1. **Start** → TodoList shows 4 slots, first unlocked (Drink)
2. **Look at Tap** → Prompt appears: "Press E to drink Water"
3. **Press E** → Activity completes:
   - Console: `"Activity 'Water' completed"`
   - Slot 1 shows checkmark
   - Slot 2 unlocks (Money)
4. **Complete Laptop** (Money slot):
   - Balance: +£100
   - Sanity: -12 (yellow bar)
5. **Complete Fridge** (Eat slot):
   - Balance: -£2.50 = £97.50
   - Sanity: +5 = 93
6. **Complete TV** (FreeTime slot):
   - Balance: -£0.50 = £97.00
   - Sanity: +15 = 100 (clamped)
7. **"Go to Bed" button enabled** → Click
8. **Day 2 starts** → TodoList refreshes, balance persists

### 6.3 Debug Hotkey Tests

Test all debug controls:

- **F1** → Current slot completes instantly
- **F2** → Day advances (1→2→3...→7)
- **F3** → Balance +£650 (near win condition)
- **F4** → Sanity -20 (test lose condition)
- **F5** → Light flickers 8 times (Day 5 event)
- **F6** → Shadow figure spawns (Day 6 event)

### 6.4 Win/Lose Conditions

**Test Win:**
1. Press **F3** once (balance should reach £650)
2. Complete one Laptop activity (+£100 = £750)
3. Console: `"🎉 GAME WON! Reached £700 by Day X"`

**Test Lose:**
1. Press **F4** six times (sanity: 100 → 0)
2. Console: `"💀 GAME LOST! Sanity reached 0 on Day X"`

### 6.5 Horror Events Test

**Day 5 Test:**
1. Press **F2** four times to reach Day 5
2. Wait 3 seconds after day starts
3. Lights flicker 8 times (0.15s on/off)
4. Sanity: -10
5. Console: `"Horror Event: Light Flicker"`

**Day 6 Test:**
1. Advance to Day 6
2. Wait 5 seconds
3. Shadow figure spawns at ShadowSpawnPoint
4. Fades out after 3 seconds
5. Sanity: -15
6. Console: `"Horror Event: Shadow Figure"`

---

## Step 7: Common Issues & Fixes

### Issue: Prompt doesn't appear when looking at object

**Checks:**
- [ ] InteractionManager has camera assigned?
- [ ] Object is on "Interactable" layer?
- [ ] Object has collider (not trigger)?
- [ ] Are you within interaction distance (default 3 units)?
- [ ] PromptText reference assigned to InteractionManager?

**Debug:** Enable Gizmos in Game view to see raycast line (green = hit, red = miss)

### Issue: Pressing E does nothing

**Checks:**
- [ ] InteractableObject component on object?
- [ ] SlotType matches current unlocked slot?
- [ ] Is slot already completed?

**Debug:** Check console for `"Wrong slot type!"` or `"Activity not found!"` warnings

### Issue: TodoList slots don't appear

**Checks:**
- [ ] TodoSlot prefab assigned to TodoListUI?
- [ ] SlotsContainer assigned?
- [ ] Prefab has TodoSlot script component?

**Debug:** Check console for NullReferenceException during Start()

### Issue: Balance/Sanity UI doesn't update

**Checks:**
- [ ] Text references assigned to FinancialUI/SanityUI?
- [ ] GameManager exists in scene?
- [ ] GameManager is singleton (check Awake logs)?

**Debug:** Add breakpoints in `OnBalanceChanged` handlers

### Issue: Horror events don't trigger

**Checks:**
- [ ] HorrorEventManager assigned to GameManagers?
- [ ] Main Light reference assigned?
- [ ] Are you on correct day (5 or 6)?

**Debug:** Use F5/F6 hotkeys to trigger events manually

### Issue: "Go to Bed" button never enables

**Checks:**
- [ ] Did you complete all 4 slots?
- [ ] Is button reference assigned to TodoListUI?

**Debug:** Check console for `"All slots complete!"` message. Add Debug.Log in `OnAllSlotsComplete` handler.

---

## Step 8: Polish & Refinement

Once basic flow works, add these refinements:

### 8.1 Visual Feedback
- **Slot unlock animation:** Fade-in CanvasGroup alpha 0→1 over 0.3s
- **Interaction highlight:** Change object material/color when raycast hits
- **Completion hint animation:** Fade-in CompletionHintText when all tasks done
- **Completion particles:** Spawn particle effect on activity complete

### 8.2 Camera & Movement
- Add **FirstPersonController** script if player needs to move
- Or keep static camera and require player to look around (simpler)
- Add head bob or subtle sway for immersion

### 8.3 Room Environment
- Replace placeholder cubes with actual 3D models from Assets/Assets/
- Add textures and materials
- Adjust lighting for mood (darker = more horror)
- Add ambient occlusion (URP settings)

### 8.4 Audio Integration
- Import horror sound effects
- Assign to HorrorEventManager
- Add background ambient sound (rumble, wind)
- Add UI click sounds

### 8.5 Post-Processing
- Add **Volume** → **Vignette** (increases with low sanity)
- Add **Chromatic Aberration** (horror effect)
- Add **Film Grain** (subtle texture)
- Add **Color Grading** (desaturate as sanity drops)

---

## Step 9: Build & Test Full Playthrough

### 9.1 Complete 7-Day Run

**Without debug keys**, play through all 7 days:

- Day 1: Complete 4 slots → Sleep
- Day 2: Different slot order → Sleep
- Day 3: Last day with free Water → Sleep
- Day 4: Notice Water gone, must buy Coffee → Sleep
- Day 5: Light flicker event triggers → Sleep
- Day 6: Shadow figure event triggers → Sleep
- Day 7: No TV option, must use Sofa → Sleep
- Check final balance (should be positive if efficient)

### 9.2 Balance Check

After 7 days of optimal play:
- 7 Laptop sessions = 7 × £100 = **£700 income**
- 7 Coffee + 7 Sandwiches + 7 TV/Sofa = **~£45 costs**
- **Net: £655** (below £700 target = challenging but achievable)

If balance is negative, adjust:
- Increase Laptop income to £115
- Or decrease activity costs
- Or extend to 8 days for MVP

### 9.3 Edge Cases

Test these scenarios:
- Try to interact with wrong slot type → Should fail gracefully
- Try to advance past Day 7 → Should clamp at Day 7
- Drain sanity to 0 → Game over triggered
- Reach £700 mid-day → Win condition triggered immediately

---

## Completion Checklist

- [ ] Scene hierarchy created (10 GameObjects minimum)
- [ ] TodoSlot prefab created and working
- [ ] All UI components assigned and updating
- [ ] 6 interactable objects functional
- [ ] Day 1-7 progression tested
- [ ] Win condition triggers at £700
- [ ] Lose condition triggers at 0 sanity
- [ ] Horror events trigger on Day 5 & 6
- [ ] Debug hotkeys (F1-F6) all working
- [ ] No errors in Console during play
- [ ] Full 7-day playthrough completed

---

## Next Steps After Scene Setup

Once you have a playable scene:

1. **Week 5-6: UI Polish**
   - Style and position HUD elements
   - Add animations and transitions
   - Implement feedback systems

2. **Week 7-8: Horror Enhancement**
   - Import actual audio clips
   - Create shadow figure with animations
   - Add post-processing effects
   - Test horror timing and pacing

3. **Week 9-10: Balance Pass**
   - Playtest multiple times
   - Adjust costs/income/sanity values
   - Refine difficulty curve
   - Add more horror events if needed

4. **Week 11-12: Final Polish & Build**
   - Bug fixes
   - Performance optimization
   - Build executable
   - External playtesting

---

**Status:** Ready to implement in Unity Editor  
**Estimated Time:** 4-6 hours for basic setup, +2-4 hours for polish  
**Difficulty:** Beginner-Intermediate (mostly Inspector assignments)

**Reference:** See [implementation-status.md](implementation-status.md) for architecture details.
