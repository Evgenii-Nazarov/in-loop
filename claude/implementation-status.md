# Looped In — Implementation Status

_Last updated: April 2026 (day transition screen wired)_

---

## Scripts

```
Assets/Scripts/
├── Core/
│   └── GameManager.cs              ✅ Singleton. Day, balance, sanity, slot, time budget.
│                                      Events: OnDayChanged, OnBalanceChanged, OnSanityChanged,
│                                              OnSlotUnlocked, OnTimeChanged, OnAllActivitiesComplete,
│                                              OnGameWon, OnGameLost, OnDayTransitionStarted
│                                      Modes: Tutorial (Day 1) / FreeForm (Day 2+)
│                                      Activity counts: Dictionary<int,int> per day.
│                                      GetActivityCompletionCount(id), HasCompletedActivity(id).
│                                      Counts cleared on AdvanceDay().
│                                      Debug: F1 F2 F3 F4 F8
├── Data/
│   ├── Activity.cs                 ✅ Full data model: id, category, cost, income, sanity,
│   │                                  timeMinutes, unlockDay, removedDay, minBalanceGate, isOptional
│   ├── ActivityLibrary.cs          ✅ 7 hardcoded activities. GetAll(), GetByCategory(),
│   │                                  GetActivitiesForDay(), GetByName(), GetByType()
│   ├── ActivitySideEffect.cs       ✅ Serializable side effect data. Fields: triggerAtProgress,
│   │                                  type (Sound/LightFlicker/MoveObject/Screamer/SanityDrain),
│   │                                  triggerChance [0–1], conditions SideEffectCondition[].
│   │                                  SideEffectCondition: type (OnDay/DayAtLeast/DayAtMost/
│   │                                  SanityBelow/SanityAbove/BalanceBelow/BalanceAbove/
│   │                                  ActivityCompletedAtLeast/ActivityCompletedAtMost),
│   │                                  value (float), trackedActivity (ActivityType enum).
│   ├── ActivityStatusHelper.cs     ✅ Shared status logic: Available / LastDay / LockedDay /
│   │                                  LockedBalance / LockedTime / Removed
│   ├── DayConfig.cs                ✅ Tutorial constructor (slots[]) + FreeForm constructor
│   │                                  (timeBudgetMinutes + availableActivities[])
│   ├── DayLibrary.cs               ✅ Day 1 = Tutorial. Days 2–7 = FreeForm via GetActivitiesForDay()
│   ├── DayMode.cs                  ✅ Enum: Tutorial / FreeForm
│   ├── GameColors.cs               ✅ Sanity colors + activity status colors (Available/Locked/Removed/Warning)
│   ├── SlotConfig.cs               ✅ Slot type + available activities array
│   ├── SlotType.cs                 ✅ Enum: Drink / Money / Eat / FreeTime / Sleep
│   └── ActivityType.cs             ✅ Enum matching ActivityLibrary entries
├── UI/
│   ├── TodoListUI.cs               ✅ Tutorial: single active slot + slot-specific hints.
│   │                                  FreeForm: activity list + time header + Day 2 timed hint.
│   │                                  Subscribes: OnDayChanged, OnSlotUnlocked, OnTimeChanged
│   ├── TodoSlot.cs                 ✅ Individual slot: name, cost, income, sanity, time, checkmark
│   ├── ActivityGuideUI.cs          ✅ Tab overlay. Pauses game. Lazy-builds cards once.
│   │                                  Refreshes on OnDayChanged, OnBalanceChanged, OnTimeChanged.
│   │                                  Escape to close.
│   ├── ActivityCard.cs             ✅ Per-activity card. Status via ActivityStatusHelper.
│   │                                  Color-coded: green/grey/red/yellow.
│   ├── ActivityProgressUI.cs       ✅ Progress bar panel. Subscribes ActivityExecutor events.
│   │                                  ShowPanel on OnActivityStarted (sets name + fills 0).
│   │                                  UpdateProgress on OnActivityProgress (fill + time remaining).
│   │                                  HidePanel on OnActivityCompleted.
│   ├── FinancialUI.cs              ✅ Balance display. Subscribes OnBalanceChanged.
│   ├── SanityUI.cs                 ✅ Sanity bar. Color-coded. Subscribes OnSanityChanged.
│   ├── GameOverUI.cs               ✅ Subscribes OnGameLost in Start/OnDestroy.
│   │                                  Sequence: lock player -> optional screamer -> optional impulse
│   │                                  -> music -> overlay fade -> glitch typewriter -> Try Again button.
│   │                                  Supports mouse click + Enter/Space (Input System).
│   ├── DayTransitionUI.cs          ✅ Subscribes OnDayTransitionStarted. Sequence: instant black
│   │                                  → typewrite "Day X" → hold → fade out → unlock player.
│   │                                  Scene setup: manual (Canvas + CanvasGroup + TMP + wiring).
│   └── VictoryUI.cs                ✅ Subscribes OnGameWon in Start/OnDestroy.
│                                      Sequence: lock player -> VictoryCam priority bump -> music
│                                      -> overlay fade -> clean typewriter -> Next Week button.
│                                      Supports mouse click + Enter/Space (Input System).
├── Execution/
│   └── ActivityExecutor.cs         ✅ Singleton coroutine engine. Timed activity execution.
│                                      _secondsPerGameMinute (default 0.25) controls compression.
│                                      Fires OnActivityStarted, OnActivityProgress, OnActivityCompleted.
│                                      Evaluates SideEffectCondition[] (all must pass) then rolls
│                                      triggerChance before firing each side effect.
│                                      ApplyActivityEffects() called on completion (not on press).
│                                      Zero-duration activities (GoToBed) complete instantly.
├── Interaction/
│   ├── InteractableObject.cs       ✅ Dual-mode CanInteract(): Tutorial=slot-type check,
│   │                                  FreeForm=pool+StatusHelper check.
│   │                                  Guards against ActivityExecutor.IsExecuting.
│   │                                  Interact() → ActivityExecutor.BeginActivity(activity, _sideEffects[]).
│   │                                  Inspector: _sideEffects[] array per object.
│   │                                  Prompt shows time cost in FreeForm.
│   ├── InteractionManager.cs       ✅ Raycast from camera. E key. Highlight system.
│   │                                  Suppresses interaction when Activity Guide is open.
│   │                                  Suppresses interaction when ActivityExecutor.IsExecuting.
│   │                                  Camera fallback after reload: assigned cam -> Camera.main
│   │                                  -> object named "Main Camera" -> first scene Camera.
│   ├── PlayerMovementLocker.cs     ✅ Add to Player root. Subscribes to ActivityExecutor events.
│   │                                  Sets FirstPersonController.MovementLocked = true/false.
│   │                                  Blocks WASD for ALL activities. Gravity still applies.
│   ├── ActivityAmbientAudio.cs     ✅ Add to any InteractableObject. Loops an AudioClip for
│   │                                  one specific activity. Inspector: _targetActivity (enum),
│   │                                  _audioSource, _loopingClip. Fully reusable per-object.
│   └── TVActivityCinematic.cs      ✅ Class name: ActivityCinematic. Add to any object that
│                                      needs a sit/stand cinematic. Inspector: _targetActivity
│                                      (enum dropdown, default WatchTV), _playerRoot,
│                                      _cameraTarget, _sitHeightOffset, _transitionDuration,
│                                      _screenTarget (optional pitch aim), _videoPlayer (optional),
│                                      _audioSource + _tvAmbientSound (optional).
│                                      SitDown: rotates player yaw + lerps camera height + pitch
│                                      toward _screenTarget. Look locked during 0.6s transition,
│                                      free while seated. StandUp: restores height only — pitch
│                                      stays wherever player left it.
│                                      Scene setup: WatchTV done. WorkOnLaptop + SleepOnSofa pending.
├── Horror/
│   └── HorrorEventManager.cs       ✅ Day 5: light flicker −10 san.
│                                      Day 6: shadow figure −15 san.
│                                      Debug: F5 F6
├── InputSystem_Actions.cs          ✅ All bindings: Move/Look/Interact/Sprint/Jump/Crouch/
│                                      Previous/Next/Attack + Debug F1–F6 F8 + Tab (guide)
Assets/Assets/StarterAssets/FirstPersonController/Scripts/
└── FirstPersonController.cs        ✅ Modified. Added:
                                       MovementLocked — blocks horizontal movement, keeps gravity.
                                       LookLocked — skips CameraRotation() in LateUpdate().
                                       CinemachineTargetPitch — read/write internal pitch so
                                       ActivityCinematic can sync FPC after automated transitions.
```

---

## Key Behaviours

### Day Transition

- `OnDayTransitionStarted` fires inside `AdvanceDay()` immediately after `_currentDay++`.
- `DayTransitionUI` catches it: instant black → typewrite "Day X" → hold → fade out → unlock player.
- All subsequent state changes in `AdvanceDay()` (`OnDayChanged`, TodoList refresh, slot reset) happen while the screen is already black.
- Uses `WaitForSecondsRealtime` + `Time.unscaledDeltaTime` — works if `Time.timeScale == 0`.
- Scene: fullscreen black Image (CanvasGroup) + TextMeshProUGUI, last child of Canvas.
- Trigger paths: F2 debug / Bed interaction (FreeForm) / Tutorial Sleep slot (slot 5).

### Win/Lose Presentation

- `OnGameLost` triggers `GameOverUI` full sequence and restart flow.
- `OnGameWon` triggers `VictoryUI` full sequence and continue flow.
- Both sequences use `WaitForSecondsRealtime`, so they run while `Time.timeScale == 0`.
- `GameManager.ResetGameState()` clears persistent singleton state before scene reload.

### Day 1 — Tutorial

- Fixed slot order: Drink → Money → Eat → Free Time → Sleep
- One slot visible at a time, unlocks sequentially
- Hint text changes per slot (walk to kitchen / sit at laptop / etc.)

### Day 2+ — FreeForm

- 360-minute time budget
- All unlocked activities available simultaneously
- Player interacts in any order, each consumes `timeMinutes`
- Sleep (Go to Bed) ends the day immediately, player's choice when
- Day 2 shows a timed hint (5s or first interaction)

### Activity Guide (Tab)

- Shows all 7 activities grouped by category
- Status indicators: ✅ Available / ⚠️ Last Day / 🔒 Locked / ❌ Removed / ⏰ Not enough time
- Legend strip at top
- Refreshes live on day change, balance change, time change

### Activity Availability

Single source of truth: `ActivityStatusHelper.GetStatus(activity)`
Used by both `ActivityCard` (guide display) and `InteractableObject.CanInteract()`.

### Activity Execution (Timed)

- Press E → `ActivityExecutor.BeginActivity()` starts a coroutine
- Duration = `activity.timeMinutes * secondsPerGameMinute` (default 0.25s/min)
- Balance/sanity/time effects apply **only on completion**, not on press
- `IsExecuting = true` blocks all new interactions until the coroutine finishes
- Zero-duration activities (GoToBed) skip the coroutine and complete instantly

### Side Effects

- Each `InteractableObject` has a `_sideEffects[]` array configured in Inspector
- Each entry: `triggerAtProgress` (0–1), `type`, per-type fields, `triggerChance`, `conditions[]`
- Evaluation order: all conditions AND-pass → roll `triggerChance` → fire
- Conditions: OnDay, DayAtLeast/AtMost, SanityBelow/Above, BalanceBelow/Above,
  ActivityCompletedAtLeast/AtMost (uses today's completion count from GameManager)
- Each threshold is checked once as progress passes it — no retries on later frames

### Activity Completion Counts

- `GameManager` tracks `Dictionary<int, int>` of completions per activity per day
- Cleared on `AdvanceDay()`
- `GetActivityCompletionCount(id)` used by `ActivityCompletedAtLeast/AtMost` conditions

---

## Known Gaps / Not Yet Implemented

- Outcome tiers (Scratcher, Selling Calls, Day Trading payout rolls)
- Skill level / books read tracking
- More activities from CSV (Herbal Tea, Burger, Meditate, Shower, etc.)
- Win/lose outcome variants beyond current screen flow
- Sound clips for side effects (AudioSource references wired, no clips assigned yet)
- Save / Load

---

## Reference Documents

- **mvp-week1.md** - Full MVP design spec (Week 1 only)
- **claude.md** - Architecture patterns and conventions

---

**Status:** Week 1 complete (April 2026).
