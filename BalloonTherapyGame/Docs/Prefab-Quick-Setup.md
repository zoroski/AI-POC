# Robot Prefab Quick Setup Guide

**Goal:** Create a complete Robot prefab ready for mobile deployment
**Time:** 10-15 minutes
**Difficulty:** Beginner-friendly

---

## Prerequisites

✓ RobotAnimatorController.controller created
✓ 4 C# scripts in Assets/Scripts/ folder
✓ Sprite assets prepared (RobotBody, RobotArm, RobotGlow)

---

## Part 1: Create Hierarchy (5 minutes)

### Step 1: Create Root GameObject

1. In Hierarchy, find your Canvas
2. Right-click Canvas > Create Empty
3. Name it: `RobotRoot`
4. Select RobotRoot, add RectTransform component (should be automatic)

### Step 2: Add Child Images

Create three UI Image children:

**Child 1: RobotGlow**
1. Right-click RobotRoot > UI > Image
2. Name: `RobotGlow`

**Child 2: RobotBody**
1. Right-click RobotRoot > UI > Image
2. Name: `RobotBody`

**Child 3: RobotArm**
1. Right-click RobotRoot > UI > Image
2. Name: `RobotArm`

**Verify Hierarchy Order (top to bottom):**
```
RobotRoot
├── RobotGlow   (renders first/back)
├── RobotBody   (renders middle)
└── RobotArm    (renders last/front)
```

**If wrong order:** Drag to reorder in Hierarchy.

---

## Part 2: Assign Sprites (3 minutes)

### RobotBody Setup

1. Select `RobotBody` in Hierarchy
2. In Inspector, find Image component:
   - **Source Image:** Drag your RobotBody sprite here
   - **Color:** (255, 255, 255, 255) - white
   - **Raycast Target:** UNCHECK (optimization)
   - **Preserve Aspect:** CHECK

### RobotArm Setup

1. Select `RobotArm`
2. In Inspector, Image component:
   - **Source Image:** Drag your RobotArm sprite here
   - **Color:** (255, 255, 255, 255)
   - **Raycast Target:** UNCHECK
   - **Preserve Aspect:** CHECK

**CRITICAL - Set Pivot:**
1. With RobotArm selected, go to RectTransform component
2. Find **Pivot** field
3. Set to: **X: 0.2, Y: 0.8**
   - This positions rotation point at shoulder

### RobotGlow Setup

1. Select `RobotGlow`
2. In Inspector, Image component:
   - **Source Image:** Drag your RobotGlow sprite here
   - **Color:** (100, 200, 255, **0**) - cyan with ZERO alpha
   - **Raycast Target:** UNCHECK
   - **Preserve Aspect:** CHECK

**Note:** Alpha must be 0 (invisible at start).

---

## Part 3: Position Elements (3 minutes)

### RobotRoot Position

1. Select `RobotRoot`
2. RectTransform settings:
   - **Anchors:** Bottom Left (click anchor presets, bottom-left corner)
   - **Pivot:** (0.5, 0.5) - center
   - **Pos X:** -300 (or adjust for your layout)
   - **Pos Y:** 200 (or adjust)
   - **Width:** 400
   - **Height:** 400

### RobotBody Position

1. Select `RobotBody`
2. RectTransform settings:
   - **Anchors:** Center-Center (middle preset)
   - **Pivot:** (0.5, 0.5)
   - **Pos X:** 0
   - **Pos Y:** 0
   - **Width:** 300 (adjust to your sprite)
   - **Height:** 400 (adjust to your sprite)

### RobotArm Position

1. Select `RobotArm`
2. RectTransform settings:
   - **Anchors:** Center-Center
   - **Pivot:** (0.2, 0.8) - **ALREADY SET IN STEP 2**
   - **Pos X:** -50 (adjust to align shoulder with body)
   - **Pos Y:** 50 (adjust to align shoulder)
   - **Width:** 120 (adjust to sprite)
   - **Height:** 180 (adjust to sprite)

**Position Tip:** Adjust Pos X/Y until arm shoulder aligns with body.

### RobotGlow Position

1. Select `RobotGlow`
2. RectTransform settings:
   - **Anchors:** Center-Center
   - **Pivot:** (0.5, 0.5)
   - **Pos X:** 0
   - **Pos Y:** 0
   - **Width:** 350 (slightly larger than body)
   - **Height:** 350

---

## Part 4: Add Components (4 minutes)

### Add Components to RobotRoot

Select `RobotRoot`, then:

1. **Add Component > Animator**
   - Controller: Drag `RobotAnimatorController` here
   - Avatar: None (leave empty for 2D)
   - Apply Root Motion: Unchecked
   - Update Mode: Normal
   - Culling Mode: Cull Update Transforms

2. **Add Component > Script > RobotIdle**
   - Component appears in Inspector

3. **Add Component > Script > RobotWave**
   - Component appears in Inspector

4. **Add Component > Script > RobotListening**
   - Component appears in Inspector

5. **Add Component > Script > RobotAnimatorController**
   - Component appears in Inspector

**After adding all components, you should see:**
- RectTransform
- Animator
- RobotIdle (Script)
- RobotWave (Script)
- RobotListening (Script)
- RobotAnimatorController (Script)

---

## Part 5: Assign Script References (5 minutes)

This is the most important step. Assign references carefully.

### RobotIdle Script

1. Find `RobotIdle` component on RobotRoot
2. Expand in Inspector
3. **Settings (optional, defaults are good):**
   - Bob Speed: 1
   - Bob Amount: 10
   - Breathe Speed: 0.5
   - Breathe Amount: 0.05
   - Min Blink Interval: 3
   - Max Blink Interval: 5
   - Blink Duration: 0.15
4. **References (REQUIRED):**
   - **Body Image:** Drag `RobotBody` GameObject from Hierarchy here

### RobotWave Script

1. Find `RobotWave` component on RobotRoot
2. **Settings (optional):**
   - Wave Speed: 3
   - Wave Angle: 25
   - Wave Duration: 1.5
3. **References (REQUIRED):**
   - **Arm Transform:** Drag `RobotArm` GameObject from Hierarchy here

### RobotListening Script

1. Find `RobotListening` component on RobotRoot
2. **Settings (optional):**
   - Pulse Speed: 2
   - Glow Min Alpha: 0.2
   - Glow Max Alpha: 0.8
   - Color Shift Amount: 0.3
   - Listening Tint: (128, 204, 255, 255) - cyan
3. **References (REQUIRED):**
   - **Body Image:** Drag `RobotBody` GameObject here
   - **Glow Image:** Drag `RobotGlow` GameObject here

### RobotAnimatorController Script

1. Find `RobotAnimatorController` component on RobotRoot
2. **Component References:**
   - **Animator:** Should auto-fill (same GameObject)
   - If not: Drag Animator component here
3. **Script References:**
   - **Idle Script:** Drag RobotIdle component here
   - **Wave Script:** Drag RobotWave component here
   - **Listening Script:** Drag RobotListening component here
4. **Settings:**
   - Listening Threshold: 0.1 (microphone volume threshold)

**How to drag components:**
- Locate component on RobotRoot in Inspector
- Click and drag the component title bar to the field

---

## Part 6: Create Prefab (1 minute)

1. In Project window, create folder: `Assets/Prefabs/`
2. Drag `RobotRoot` from Hierarchy to Prefabs folder
3. Prefab created! Blue cube icon appears on RobotRoot in Hierarchy
4. File created: `Assets/Prefabs/RobotRoot.prefab`

---

## Part 7: Test Setup (2 minutes)

### Test in Scene

1. Enter Play Mode
2. Select RobotRoot in Hierarchy
3. **Expected behavior:**
   - Robot should gently bob up and down (Idle animation)
   - Robot should breathe (slight scale change)
   - Robot should blink every 3-5 seconds

### Test Parameters Manually

With RobotRoot selected in Play Mode:

**Test 1: Listening State**
1. Find `RobotAnimatorController` script in Inspector
2. Locate `Listening Threshold` slider
3. In Animator window (Window > Animation > Animator):
   - Check the `isListening` parameter checkbox
4. **Expected:** Glow should appear and pulse, body color shifts

**Test 2: Wave Animation**
1. In Animator window, click the `waveTrigger` trigger button
2. **Expected:** Arm should wave back and forth for 1.5 seconds

**Test 3: Return to Idle**
1. Uncheck `isListening` parameter
2. **Expected:** Glow fades out, robot returns to idle bobbing

### Test from Code (Advanced)

Create a test script:

```csharp
// TestRobot.cs
using UnityEngine;

public class TestRobot : MonoBehaviour
{
    private RobotAnimatorController robot;

    void Start()
    {
        robot = FindObjectOfType<RobotAnimatorController>();
    }

    void Update()
    {
        // Press L to toggle listening
        if (Input.GetKeyDown(KeyCode.L))
        {
            robot.SetListening(!robot.IsListening);
        }

        // Press W to wave
        if (Input.GetKeyDown(KeyCode.W))
        {
            robot.TriggerWave();
        }
    }
}
```

Attach to any GameObject, press L and W in Play Mode.

---

## Troubleshooting

### Robot not bobbing/breathing
- Check RobotIdle script is attached to RobotRoot
- Verify Body Image reference is assigned
- Check GameObject is active in Hierarchy

### Arm not waving
- Verify RobotArm pivot is (0.2, 0.8)
- Check Arm Transform reference in RobotWave script
- Ensure waveTrigger parameter exists in Animator
- Check animation clips are assigned to states

### Glow not appearing
- Verify RobotGlow initial color alpha is 0
- Check Glow Image reference in RobotListening script
- Test by manually setting glow alpha to 1 in Inspector
- Ensure isListening parameter exists in Animator

### Transitions not working
- Open Animator window, check state transitions
- Verify parameters match exactly (case-sensitive)
- Check RobotAnimatorController.controller is assigned to Animator

### Arm positioned wrong
- Adjust Pos X and Pos Y on RobotArm RectTransform
- Shoulder should align with body sprite
- Pivot must be (0.2, 0.8) for correct rotation

---

## Complete Checklist

- [ ] Created RobotRoot with 3 child Images
- [ ] Hierarchy ordered: Glow, Body, Arm
- [ ] Assigned all 3 sprites
- [ ] Set RobotArm pivot to (0.2, 0.8)
- [ ] Set RobotGlow alpha to 0
- [ ] Disabled Raycast Target on all images
- [ ] Positioned all elements
- [ ] Added Animator component to RobotRoot
- [ ] Assigned RobotAnimatorController to Animator
- [ ] Added all 4 scripts to RobotRoot
- [ ] Assigned Body Image to RobotIdle
- [ ] Assigned Arm Transform to RobotWave
- [ ] Assigned Body and Glow Images to RobotListening
- [ ] Assigned all references to RobotAnimatorController
- [ ] Created prefab in Assets/Prefabs/
- [ ] Tested idle animation in Play Mode
- [ ] Tested wave trigger
- [ ] Tested listening state

---

## Quick Reference: Inspector Values

**RobotRoot RectTransform:**
```
Anchors: Bottom Left (0, 0, 0, 0)
Pivot: (0.5, 0.5)
Pos: (-300, 200)
Size: (400, 400)
```

**RobotBody RectTransform:**
```
Anchors: Center (0.5, 0.5, 0.5, 0.5)
Pivot: (0.5, 0.5)
Pos: (0, 0)
Size: (300, 400)
```

**RobotArm RectTransform:**
```
Anchors: Center (0.5, 0.5, 0.5, 0.5)
Pivot: (0.2, 0.8) ← CRITICAL
Pos: (-50, 50)
Size: (120, 180)
```

**RobotGlow RectTransform:**
```
Anchors: Center (0.5, 0.5, 0.5, 0.5)
Pivot: (0.5, 0.5)
Pos: (0, 0)
Size: (350, 350)
```

---

## Usage in Game

Once prefab is created, use it in your game:

```csharp
public class GameManager : MonoBehaviour
{
    [SerializeField] private RobotAnimatorController robot;
    [SerializeField] private MicrophoneInput microphone;

    void Update()
    {
        // Connect robot to microphone
        float volume = microphone.CurrentVolume;
        robot.SetListeningFromVolume(volume);
    }

    public void OnTaskCompleted()
    {
        // Robot celebrates when task is done
        robot.TriggerWave();
    }
}
```

**Drag RobotRoot prefab into scene and assign to script reference.**

---

## Next Steps

1. **Create robot sprites** (see Asset-Requirements.md)
2. **Set up Animator Controller** (see Animator-Quick-Setup.md)
3. **Test on mobile device**
4. **Integrate with microphone input**
5. **Connect to game events** (rewards, task completion)

---

**Prefab Setup Complete!** Your robot is ready for animation and interaction.
