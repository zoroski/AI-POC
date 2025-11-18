# Robot Animator Quick Setup Guide

**File:** Unity Animator Controller for Robot Character
**Location:** `Assets/Animations/RobotAnimatorController.controller`

---

## Step 1: Create Animator Controller

1. In Project window, navigate to `Assets/Animations/`
2. Right-click > Create > Animator Controller
3. Name it: `RobotAnimatorController`
4. Double-click to open in Animator window

---

## Step 2: Add Parameters

Click the "+" button in the Parameters panel and add:

| Parameter Name | Type    | Default Value |
|----------------|---------|---------------|
| isListening    | Bool    | false         |
| waveTrigger    | Trigger | -             |

**IMPORTANT:** Names are case-sensitive. Must match exactly.

---

## Step 3: Create Animation Clips

Before creating states, create the animation clips:

### Location: `Assets/Animations/Clips/`

1. Right-click in Project > Create > Animation
2. Create three clips:
   - `Idle_Animation.anim`
   - `Wave_Animation.anim`
   - `Listening_Animation.anim`

**Note:** These clips can be minimal/empty since scripts handle most animation.
Set Sample Rate to 12 FPS in Animation window.

---

## Step 4: Create States

In the Animator window:

### State 1: Idle (Default State)

1. Right-click in grid > Create State > Empty
2. Name: `Idle`
3. Select state, in Inspector:
   - Motion: Assign `Idle_Animation` clip
   - Speed: 1 (or 0.083 for exact 12 FPS timing)
   - Loop: Checked
4. Right-click state > Set as Layer Default State (turns orange)

### State 2: Listening

1. Right-click in grid > Create State > Empty
2. Name: `Listening`
3. In Inspector:
   - Motion: Assign `Listening_Animation` clip
   - Speed: 1
   - Loop: Checked

### State 3: Wave

1. Right-click in grid > Create State > Empty
2. Name: `Wave`
3. In Inspector:
   - Motion: Assign `Wave_Animation` clip
   - Speed: 1
   - Loop: **UNCHECKED** (plays once)

---

## Step 5: Create Transitions

### Transition 1: Idle → Listening

1. Right-click Idle state > Make Transition
2. Click on Listening state
3. Select transition arrow, in Inspector:
   - **Conditions:** Click "+" > Add `isListening` > set to `true`
   - **Has Exit Time:** UNCHECKED
   - **Fixed Duration:** UNCHECKED
   - **Transition Duration:** 0.1
   - **Interruption Source:** None

### Transition 2: Listening → Idle

1. Right-click Listening state > Make Transition
2. Click on Idle state
3. In Inspector:
   - **Conditions:** Click "+" > Add `isListening` > set to `false`
   - **Has Exit Time:** UNCHECKED
   - **Transition Duration:** 0.2

### Transition 3: Idle → Wave

1. Right-click Idle state > Make Transition
2. Click on Wave state
3. In Inspector:
   - **Conditions:** Add `waveTrigger` (trigger type, no value)
   - **Has Exit Time:** UNCHECKED
   - **Transition Duration:** 0.1
   - **Interruption Source:** Current State

### Transition 4: Wave → Idle

1. Right-click Wave state > Make Transition
2. Click on Idle state
3. In Inspector:
   - **Conditions:** NONE (automatic after animation)
   - **Has Exit Time:** CHECKED
   - **Exit Time:** 0.95 (95% through animation)
   - **Transition Duration:** 0.2

### Transition 5: Listening → Wave

1. Right-click Listening state > Make Transition
2. Click on Wave state
3. In Inspector:
   - **Conditions:** Add `waveTrigger`
   - **Has Exit Time:** UNCHECKED
   - **Transition Duration:** 0.1
   - **Interruption Source:** Current State

### Transition 6: Wave → Listening

1. Right-click Wave state > Make Transition
2. Click on Listening state
3. In Inspector:
   - **Conditions:** Add `isListening` > set to `true`
   - **Has Exit Time:** CHECKED
   - **Exit Time:** 0.95
   - **Transition Duration:** 0.2

---

## Step 6: Verify Setup

Your Animator graph should look like:

```
     [Idle] (orange = default)
       ↓  ↑
       ↓  ↑ (isListening true/false)
       ↓  ↑
   [Listening]

[Idle] ←→ [Wave] (waveTrigger)
[Listening] ←→ [Wave] (waveTrigger)
```

---

## Step 7: Test Parameters

1. Save Animator Controller
2. Enter Play Mode (in scene with Robot)
3. Select RobotRoot GameObject
4. In Animator window:
   - Check `isListening` parameter → should transition to Listening state
   - Click `waveTrigger` trigger → should play Wave animation

---

## Troubleshooting

**States not transitioning:**
- Check parameter names match exactly (case-sensitive)
- Ensure "Has Exit Time" is correct for each transition
- Verify conditions are added to transitions

**Animation not playing:**
- Ensure animation clips are assigned to Motion field
- Check animation clips exist and have frames
- Verify Sample Rate is set in animation clips

**Wave animation loops forever:**
- Check Wave state has Loop UNCHECKED
- Verify Wave → Idle transition has "Has Exit Time" CHECKED

---

## Quick Reference: Parameter Usage

**In Code:**

```csharp
// Set listening state
RobotAnimatorController controller = GetComponent<RobotAnimatorController>();
controller.SetListening(true);  // Activates Listening state
controller.SetListening(false); // Returns to Idle state

// Trigger wave
controller.TriggerWave(); // Plays Wave animation once
```

**Direct Animator Access:**

```csharp
Animator animator = GetComponent<Animator>();
animator.SetBool("isListening", true);
animator.SetTrigger("waveTrigger");
```

---

## Animation Clip Setup (Optional Detail)

If you want to add keyframes to clips (optional, scripts handle most):

### Idle_Animation.anim
- Duration: 1 second @ 12 FPS
- Keyframes: None needed (RobotIdle.cs handles motion)

### Wave_Animation.anim
- Duration: 1.5 seconds @ 12 FPS
- Keyframes: None needed (RobotWave.cs handles arm rotation)

### Listening_Animation.anim
- Duration: 1 second @ 12 FPS
- Keyframes: None needed (RobotListening.cs handles effects)

**To set FPS:**
1. Select animation clip
2. Open Animation window
3. Click dropdown next to "Samples" (top-left)
4. Enter: 12

---

## Complete Checklist

- [ ] Created RobotAnimatorController.controller
- [ ] Added parameters: isListening (bool), waveTrigger (trigger)
- [ ] Created 3 animation clips (Idle, Wave, Listening)
- [ ] Set animation clips to 12 FPS
- [ ] Created 3 states in Animator
- [ ] Assigned animation clips to states
- [ ] Set Idle as default state
- [ ] Created 6 transitions
- [ ] Set correct conditions on each transition
- [ ] Configured Has Exit Time correctly
- [ ] Tested in Play Mode

---

**Setup Complete!** Your Robot Animator Controller is ready to use.
