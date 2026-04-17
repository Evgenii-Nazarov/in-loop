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
| --- | --- | --- |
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
| --- | --- | --- | --- | --- | --- | --- | --- |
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
| --- | --- | --- |
| 5 | After working on laptop | Lights flicker 3s, Sanity -10 |
| 6 | After eating | Shadow figure appears 5s, Sanity -15 |

---

## Debug Keys

| Key | Action |
| --- | --- |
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

## MVP Activities (7 Total)

Hardcoded — no CSV, no procedural generation.

### 1. Water (Drink)

- **Cost:** £0 (Free)
- **Sanity:** +1
- **Time:** 2 minutes
- **Location:** Kitchen Cabinet
- **Available:** Days 1–3 (removed Day 4+)

### 2. Coffee (Drink)

- **Cost:** £3.50
- **Sanity:** +6
- **Time:** 3 minutes
- **Location:** Kitchen Cabinet
- **Available:** Days 4–7 (replaces Water)

### 3. Half Grilled Cheese (Eat)

- **Cost:** £2.50
- **Sanity:** +5
- **Time:** 5 minutes
- **Location:** Kitchen Cabinet
- **Available:** Days 1–7

### 4. Work on Laptop (Money)

- **Cost:** £0 (Free)
- **Sanity:** -12
- **Time:** 90 minutes (compressed to ~22s real-time at default 0.25s/min)
- **Income:** +£100
- **Location:** Work Desk
- **Available:** Days 1–7

### 5. Watch TV (Relax)

- **Cost:** £0.50 (electricity)
- **Sanity:** +15
- **Time:** 20 minutes
- **Location:** TV (interact with remote)
- **Available:** Days 1–6 (removed Day 7 — horror creep)

### 6. Sleep on Sofa (Relax)

- **Cost:** £0
- **Sanity:** +10
- **Time:** 30 minutes
- **Location:** Sofa
- **Available:** Days 6–7

### 7. Go to Bed (Sleep)

- **Cost:** £0
- **Time:** Instant (zero-duration, triggers AdvanceDay directly)
- **Location:** Bed
- **Available:** Always (player-initiated end of day)

---

## Week 1 Day Progression

### Day 1 — Tutorial

**Slot Order:** Drink → Money → Eat → Free Time

**Available Activities:** Water / Work on Laptop / Half Grilled Cheese / Watch TV

**Starting State:** Balance: £0, Sanity: 75

**Day 1 Flow:**

1. Drink Water → Balance: £0, Sanity: 76
2. Work on Laptop → Balance: £100, Sanity: 64
3. Eat Half Sandwich → Balance: £97.50, Sanity: 69
4. Watch TV → Balance: £97, Sanity: 84
5. Sleep → Balance: £97, Sanity: 94

---

### Day 2 — Choices Begin

**Slot Order:** Eat → Money → Drink → Free Time (order changed from Day 1)

**Notes:** Same activities but different order tests player understanding.

---

### Day 3 — Comfortable Routine

**Slot Order:** Drink → Eat → Money → Free Time

**Notes:** Last day with free water. Make sure player has routine down.

---

### Day 4 — First Change (Horror Creep)

**Slot Order:** Money → Drink → Eat → Free Time

**Horror Moment:** Player approaches kitchen, Water option is missing. Only Coffee available. No explanation. Silent removal.

**Economic Impact:** Days 1–3 earned ~£97/day. Day 4 costs £3.50 more (no free water).

---

### Day 5 — First Horror Event

**Scripted Horror Event:** After completing Work on Laptop, lights flicker for 3 seconds. Sanity drains by -10. Creepy audio sting.

**Player State After Event:** Likely ~50–60 sanity (manageable but noticeable).

---

### Day 6 — Shadow Figure

**Scripted Horror Event:** After completing Eat slot, shadow figure appears in corner for 5 seconds. Sanity drains by -15. Louder audio.

**Player State:** Sanity likely 40–50. Needs to prioritize Watch TV for restoration.

---

### Day 7 — Finale

**Available Activities:** Work on Laptop / Half Grilled Cheese / Coffee / ~~Watch TV~~ (removed — horror creep)

**Horror Moment:** TV is dark/broken. Can't interact. Player panics.

**Resolution:** Sleep on Sofa available as the Relax alternative (+10 sanity, no cost).

**Expected Balance by Day 7:**

| Day | Balance |
| --- | --- |
| 1 | £97.00 |
| 2 | £193.50 |
| 3 | £290.00 |
| 4 | £383.00 (−£3.50 coffee) |
| 5 | £476.50 |
| 6 | £570.00 |
| 7 | £663.50 |

**Player will be ~£40 short if playing optimally. This is intentional tension.**

---

## Post-MVP Expansion Path

1. **Week 2 (Days 8–14)**
   - New activities: Burger, Simple Pizza, Selling Calls
   - Increase horror events to 5 total
   - Goal: Reach £1400 by Day 14

2. **Month 1 (Days 1–30)**
   - Simple CSV loading
   - Random slot order per day
   - AnimationCurve for horror frequency
   - Goal: Reach £3000 by Day 30

3. **Full Vision (120 days)**
   - Phase system, dynamic generation, complex horror triggers
   - Goal: Reach £50,000 by Day 120

---

## Development Principles

**Keep It Simple:**

- No CSV parsing → Hardcode data in C# classes
- No procedural generation → 7 manual day configs
- No complex horror system → 2 scripted events
- No Save/Load (post-MVP)

**Ship Fast:** Every week should have something playable.

**Test Early:** Get someone to play Day 1 as soon as it's completable end-to-end.

**Be Ready to Cut:** If timeline is tight, cut shadow figure (keep flicker), lower goal to £600, or simplify sanity.

---

**Current Status:** Week 1 complete (April 2026). See implementation-status.md for current state.
