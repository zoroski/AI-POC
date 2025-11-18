# Robot Animation System - Complete Implementation Guide
## Unity 2023 LTS - 2D Mobile Speech Therapy Game

---

## 1. SCENE HIERARCHY

Complete hierarchy for the Robot GameObject inside Unity Canvas:

```
Canvas
├── [Other UI Elements]
└── RobotRoot (Empty GameObject)
    ├── RobotBody (Image)
    ├── RobotArm (Image)
    └── RobotGlow (Image)
```

### Detailed Breakdown:

**RobotRoot** (Empty GameObject)
- Parent container for entire robot
- Contains all animation scripts and Animator component
- Position controls where robot appears on screen

**RobotBody** (Image)
- Main robot body sprite
- Attached to RobotRoot
- Receives scale and color changes from animations

**RobotArm** (Image)
- Separate arm sprite
- Rotates during Wave animation
- Pivot point at shoulder for natural rotation

**RobotGlow** (Image)
- Circular glow overlay sprite
- Fades in/out during Listening state
- Positioned behind or around robot body
- Uses additive or alpha blending

---

## 2. INSPECTOR SETUP

### RobotRoot GameObject

**Transform Component:**
- Position: (0, 0, 0) - relative to Canvas
- Rotation: (0, 0, 0)
- Scale: (1, 1, 1)

**RectTransform Component:**
- Anchors: Bottom Left (for consistent positioning)
  - Min: (0, 0)
  - Max: (0, 0)
- Pivot: (0.5, 0.5) - center of robot
- Anchor Position: (-300, 200, 0) - adjust based on your layout
- Size Delta: (400, 400) - container size
- Rotation: (0, 0, 0)
- Scale: (1, 1, 1)

**Animator Component:**
- Controller: RobotAnimatorController (created in section 4)
- Avatar: None (2D doesn't use avatars)
- Apply Root Motion: Unchecked
- Update Mode: Normal
- Culling Mode: Cull Update Transforms

**RobotIdle Script:**
- Bob Speed: 1.0
- Bob Amount: 10.0
- Breathe Speed: 0.5
- Breathe Amount: 0.05
- Min Blink Interval: 3.0
- Max Blink Interval: 5.0
- Blink Duration: 0.15
- Body Image: [Assign RobotBody]

**RobotWave Script:**
- Arm Transform: [Assign RobotArm RectTransform]
- Wave Speed: 3.0
- Wave Angle: 25.0
- Wave Duration: 1.5

**RobotListening Script:**
- Body Image: [Assign RobotBody]
- Glow Image: [Assign RobotGlow]
- Pulse Speed: 2.0
- Glow Min Alpha: 0.2
- Glow Max Alpha: 0.8
- Color Shift Amount: 0.3

**RobotAnimatorController Script:**
- Animator: [Auto-assigned from same GameObject]

---

### RobotBody GameObject

**RectTransform Component:**
- Anchors: Center
  - Min: (0.5, 0.5)
  - Max: (0.5, 0.5)
- Pivot: (0.5, 0.5) - center of sprite
- Anchor Position: (0, 0, 0) - centered in parent
- Size Delta: (300, 400) - adjust to sprite size
- Rotation: (0, 0, 0)
- Scale: (1, 1, 1)

**Image Component:**
- Source Image: RobotBody_Sprite (assign your robot body PNG)
- Color: (255, 255, 255, 255) - white, full opacity
- Material: None (or UI/Default)
- Raycast Target: UNCHECKED (optimization - robot is not clickable)
- Preserve Aspect: CHECKED (maintains sprite proportions)
- Image Type: Simple
- Fill Center: Checked

**Canvas Renderer:**
- Cull Transparent Mesh: Checked (optimization)

**Sorting:**
- Canvas sorting handles order
- Ensure RobotBody is first child (renders behind arm and glow)

---

### RobotArm GameObject

**RectTransform Component:**
- Anchors: Center
  - Min: (0.5, 0.5)
  - Max: (0.5, 0.5)
- Pivot: (0.2, 0.8) - CRITICAL: Pivot at shoulder joint
  - X: 0.2 = 20% from left (shoulder attachment point)
  - Y: 0.8 = 80% from bottom (upper part of arm)
- Anchor Position: (-50, 50, 0) - position shoulder at body
- Size Delta: (120, 180) - arm sprite size
- Rotation: (0, 0, 0) - initial rotation
- Scale: (1, 1, 1)

**Image Component:**
- Source Image: RobotArm_Sprite (assign your robot arm PNG)
- Color: (255, 255, 255, 255)
- Material: None
- Raycast Target: UNCHECKED
- Preserve Aspect: CHECKED
- Image Type: Simple

**Sorting:**
- Second child of RobotRoot (renders in front of body)

**Important Notes:**
- Pivot point is crucial for wave animation
- Adjust Anchor Position to align shoulder with body sprite
- Arm sprite should be drawn vertically (pointing down when at rest)

---

### RobotGlow GameObject

**RectTransform Component:**
- Anchors: Center
  - Min: (0.5, 0.5)
  - Max: (0.5, 0.5)
- Pivot: (0.5, 0.5) - center of glow
- Anchor Position: (0, 0, 0) - centered on robot
- Size Delta: (350, 350) - slightly larger than body
- Rotation: (0, 0, 0)
- Scale: (1, 1, 1)

**Image Component:**
- Source Image: RobotGlow_Sprite (assign glow sprite)
- Color: (100, 200, 255, 0) - cyan/blue tint, ZERO alpha initially
- Material: None (or UI/Default)
- Raycast Target: UNCHECKED
- Preserve Aspect: CHECKED
- Image Type: Simple

**Canvas Renderer:**
- Cull Transparent Mesh: Checked

**Sorting:**
- Can be first child (behind body) or last child (in front)
- Recommend: First child for glow behind robot
- Alternative: Last child for glow overlay effect

**Important Notes:**
- Start with alpha = 0 (invisible)
- RobotListening script will animate alpha
- Glow sprite should have soft edges (Gaussian blur)

---

## 3. FULL C# SCRIPTS

### A) RobotIdle.cs

```csharp
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Handles idle animation for the robot: bobbing, breathing, and blinking
/// Optimized for mobile with minimal Update calls
/// </summary>
public class RobotIdle : MonoBehaviour
{
    [Header("Bobbing Settings")]
    [SerializeField] private float bobSpeed = 1.0f;
    [SerializeField] private float bobAmount = 10.0f;

    [Header("Breathing Settings")]
    [SerializeField] private float breatheSpeed = 0.5f;
    [SerializeField] private float breatheAmount = 0.05f;

    [Header("Blinking Settings")]
    [SerializeField] private float minBlinkInterval = 3.0f;
    [SerializeField] private float maxBlinkInterval = 5.0f;
    [SerializeField] private float blinkDuration = 0.15f;

    [Header("References")]
    [SerializeField] private Image bodyImage;

    private RectTransform rectTransform;
    private Vector2 originalPosition;
    private Vector3 originalScale;
    private float nextBlinkTime;
    private bool isBlinking = false;
    private float blinkTimer = 0f;
    private Color originalColor;

    // Cached for performance
    private bool isIdleActive = true;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        originalPosition = rectTransform.anchoredPosition;
        originalScale = transform.localScale;

        if (bodyImage != null)
        {
            originalColor = bodyImage.color;
        }

        ScheduleNextBlink();
    }

    private void OnEnable()
    {
        isIdleActive = true;
        ScheduleNextBlink();
    }

    private void OnDisable()
    {
        isIdleActive = false;
        ResetToOriginal();
    }

    private void Update()
    {
        if (!isIdleActive) return;

        // Bobbing motion (up and down)
        float bobOffset = Mathf.Sin(Time.time * bobSpeed) * bobAmount;
        rectTransform.anchoredPosition = new Vector2(originalPosition.x, originalPosition.y + bobOffset);

        // Breathing (scale)
        float breatheScale = 1.0f + (Mathf.Sin(Time.time * breatheSpeed) * breatheAmount);
        transform.localScale = originalScale * breatheScale;

        // Blinking
        HandleBlinking();
    }

    private void HandleBlinking()
    {
        if (bodyImage == null) return;

        if (!isBlinking && Time.time >= nextBlinkTime)
        {
            // Start blink
            isBlinking = true;
            blinkTimer = 0f;
        }

        if (isBlinking)
        {
            blinkTimer += Time.deltaTime;

            // Blink is a quick alpha fade
            float blinkProgress = blinkTimer / blinkDuration;

            if (blinkProgress < 0.5f)
            {
                // Closing eyes (fade to darker)
                float alpha = Mathf.Lerp(1f, 0.6f, blinkProgress * 2f);
                bodyImage.color = new Color(originalColor.r, originalColor.g, originalColor.b, alpha);
            }
            else
            {
                // Opening eyes (fade back to normal)
                float alpha = Mathf.Lerp(0.6f, 1f, (blinkProgress - 0.5f) * 2f);
                bodyImage.color = new Color(originalColor.r, originalColor.g, originalColor.b, alpha);
            }

            if (blinkTimer >= blinkDuration)
            {
                // Blink complete
                isBlinking = false;
                bodyImage.color = originalColor;
                ScheduleNextBlink();
            }
        }
    }

    private void ScheduleNextBlink()
    {
        nextBlinkTime = Time.time + Random.Range(minBlinkInterval, maxBlinkInterval);
    }

    private void ResetToOriginal()
    {
        if (rectTransform != null)
        {
            rectTransform.anchoredPosition = originalPosition;
        }

        if (transform != null)
        {
            transform.localScale = originalScale;
        }

        if (bodyImage != null)
        {
            bodyImage.color = originalColor;
        }
    }

    /// <summary>
    /// Pause idle animations (called when other animations are active)
    /// </summary>
    public void PauseIdle()
    {
        isIdleActive = false;
    }

    /// <summary>
    /// Resume idle animations
    /// </summary>
    public void ResumeIdle()
    {
        isIdleActive = true;
    }
}
```

---

### B) RobotWave.cs

```csharp
using UnityEngine;

/// <summary>
/// Handles wave animation for the robot arm
/// Triggered by animator parameter, uses sine wave for smooth rotation
/// Optimized for 12 FPS mobile animation
/// </summary>
public class RobotWave : MonoBehaviour
{
    [Header("Wave Settings")]
    [SerializeField] private RectTransform armTransform;
    [SerializeField] private float waveSpeed = 3.0f;
    [SerializeField] private float waveAngle = 25.0f;
    [SerializeField] private float waveDuration = 1.5f;

    private bool isWaving = false;
    private float waveTimer = 0f;
    private Quaternion originalRotation;

    private void Awake()
    {
        if (armTransform != null)
        {
            originalRotation = armTransform.localRotation;
        }
    }

    private void Update()
    {
        if (!isWaving || armTransform == null) return;

        waveTimer += Time.deltaTime;

        // Sine wave rotation
        float angle = Mathf.Sin(waveTimer * waveSpeed) * waveAngle;
        armTransform.localRotation = originalRotation * Quaternion.Euler(0, 0, angle);

        // Auto-stop after duration
        if (waveTimer >= waveDuration)
        {
            StopWave();
        }
    }

    /// <summary>
    /// Start the wave animation
    /// Called by animator or external scripts
    /// </summary>
    public void StartWave()
    {
        isWaving = true;
        waveTimer = 0f;

        if (armTransform == null)
        {
            Debug.LogWarning("RobotWave: armTransform is not assigned!");
        }
    }

    /// <summary>
    /// Stop the wave animation and reset arm position
    /// </summary>
    public void StopWave()
    {
        isWaving = false;
        waveTimer = 0f;

        if (armTransform != null)
        {
            armTransform.localRotation = originalRotation;
        }
    }

    /// <summary>
    /// Check if currently waving
    /// </summary>
    public bool IsWaving => isWaving;

    private void OnDisable()
    {
        StopWave();
    }
}
```

---

### C) RobotListening.cs

```csharp
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Handles listening state visual effects for the robot
/// Pulses glow and color when child is vocalizing
/// Controlled by Animator bool parameter "isListening"
/// </summary>
public class RobotListening : MonoBehaviour
{
    [Header("Visual Effects")]
    [SerializeField] private Image bodyImage;
    [SerializeField] private Image glowImage;

    [Header("Pulse Settings")]
    [SerializeField] private float pulseSpeed = 2.0f;
    [SerializeField] private float glowMinAlpha = 0.2f;
    [SerializeField] private float glowMaxAlpha = 0.8f;

    [Header("Color Settings")]
    [SerializeField] private float colorShiftAmount = 0.3f;
    [SerializeField] private Color listeningTint = new Color(0.5f, 0.8f, 1.0f, 1.0f); // Cyan tint

    private bool isListening = false;
    private Color originalBodyColor;
    private Color originalGlowColor;
    private float pulseTimer = 0f;

    // Color lerp for smooth transitions
    private Color currentBodyColor;
    private Color targetBodyColor;
    private float colorLerpSpeed = 2.0f;

    private void Awake()
    {
        if (bodyImage != null)
        {
            originalBodyColor = bodyImage.color;
            currentBodyColor = originalBodyColor;
            targetBodyColor = originalBodyColor;
        }

        if (glowImage != null)
        {
            originalGlowColor = glowImage.color;
            // Start with glow invisible
            Color startColor = originalGlowColor;
            startColor.a = 0f;
            glowImage.color = startColor;
        }
    }

    private void Update()
    {
        if (isListening)
        {
            UpdateListeningEffects();
        }
        else
        {
            UpdateIdleEffects();
        }

        // Smooth color transitions
        if (bodyImage != null)
        {
            currentBodyColor = Color.Lerp(currentBodyColor, targetBodyColor, Time.deltaTime * colorLerpSpeed);
            bodyImage.color = currentBodyColor;
        }
    }

    private void UpdateListeningEffects()
    {
        pulseTimer += Time.deltaTime;

        // Pulsing glow
        if (glowImage != null)
        {
            float pulseValue = Mathf.Abs(Mathf.Sin(pulseTimer * pulseSpeed));
            float alpha = Mathf.Lerp(glowMinAlpha, glowMaxAlpha, pulseValue);

            Color glowColor = originalGlowColor;
            glowColor.a = alpha;
            glowImage.color = glowColor;
        }

        // Body color shift
        targetBodyColor = Color.Lerp(originalBodyColor, listeningTint, colorShiftAmount);
    }

    private void UpdateIdleEffects()
    {
        // Fade out glow
        if (glowImage != null)
        {
            Color currentGlow = glowImage.color;
            currentGlow.a = Mathf.Lerp(currentGlow.a, 0f, Time.deltaTime * colorLerpSpeed);
            glowImage.color = currentGlow;
        }

        // Return to original body color
        targetBodyColor = originalBodyColor;
    }

    /// <summary>
    /// Set listening state (called by animator or external scripts)
    /// </summary>
    public void SetListening(bool listening)
    {
        isListening = listening;

        if (listening)
        {
            pulseTimer = 0f;
        }
    }

    /// <summary>
    /// Get current listening state
    /// </summary>
    public bool IsListening => isListening;

    private void OnDisable()
    {
        // Reset to original state
        if (bodyImage != null)
        {
            bodyImage.color = originalBodyColor;
        }

        if (glowImage != null)
        {
            Color resetGlow = originalGlowColor;
            resetGlow.a = 0f;
            glowImage.color = resetGlow;
        }
    }
}
```

---

### D) RobotAnimatorController.cs

```csharp
using UnityEngine;

/// <summary>
/// Main controller for robot animations
/// Manages animator parameters and provides public API for external scripts
/// Connects to microphone input and game events
/// </summary>
[RequireComponent(typeof(Animator))]
public class RobotAnimatorController : MonoBehaviour
{
    [Header("Component References")]
    [SerializeField] private Animator animator;

    [Header("Script References")]
    [SerializeField] private RobotIdle idleScript;
    [SerializeField] private RobotWave waveScript;
    [SerializeField] private RobotListening listeningScript;

    [Header("Audio Threshold")]
    [SerializeField] private float listeningThreshold = 0.1f;

    // Animator parameter names (as constants to avoid typos)
    private const string PARAM_IS_LISTENING = "isListening";
    private const string PARAM_WAVE_TRIGGER = "waveTrigger";

    // Animator parameter hashes (for performance)
    private int hashIsListening;
    private int hashWaveTrigger;

    private bool currentListeningState = false;

    private void Awake()
    {
        // Get component if not assigned
        if (animator == null)
        {
            animator = GetComponent<Animator>();
        }

        // Auto-find scripts if not assigned
        if (idleScript == null)
        {
            idleScript = GetComponent<RobotIdle>();
        }

        if (waveScript == null)
        {
            waveScript = GetComponent<RobotWave>();
        }

        if (listeningScript == null)
        {
            listeningScript = GetComponent<RobotListening>();
        }

        // Cache animator parameter hashes
        hashIsListening = Animator.StringToHash(PARAM_IS_LISTENING);
        hashWaveTrigger = Animator.StringToHash(PARAM_WAVE_TRIGGER);
    }

    /// <summary>
    /// Set the listening state based on microphone input
    /// Call this from your microphone input script
    /// </summary>
    /// <param name="isListening">True if child is vocalizing</param>
    public void SetListening(bool isListening)
    {
        if (currentListeningState == isListening)
            return; // No change

        currentListeningState = isListening;

        // Update animator
        if (animator != null)
        {
            animator.SetBool(hashIsListening, isListening);
        }

        // Update listening script
        if (listeningScript != null)
        {
            listeningScript.SetListening(isListening);
        }

        // Pause/resume idle animations
        if (idleScript != null)
        {
            if (isListening)
            {
                idleScript.PauseIdle();
            }
            else
            {
                idleScript.ResumeIdle();
            }
        }
    }

    /// <summary>
    /// Set listening state based on volume level
    /// Convenience method for direct microphone input
    /// </summary>
    /// <param name="volume">Current microphone volume (0-1)</param>
    public void SetListeningFromVolume(float volume)
    {
        bool shouldListen = volume >= listeningThreshold;
        SetListening(shouldListen);
    }

    /// <summary>
    /// Trigger the wave animation
    /// Call this from reward scripts or button clicks
    /// </summary>
    public void TriggerWave()
    {
        if (animator != null)
        {
            animator.SetTrigger(hashWaveTrigger);
        }

        if (waveScript != null)
        {
            waveScript.StartWave();
        }

        // Pause idle during wave
        if (idleScript != null)
        {
            idleScript.PauseIdle();

            // Resume after wave duration
            Invoke(nameof(ResumeIdleAfterWave), waveScript != null ? 1.5f : 1.5f);
        }
    }

    private void ResumeIdleAfterWave()
    {
        if (idleScript != null && !currentListeningState)
        {
            idleScript.ResumeIdle();
        }
    }

    /// <summary>
    /// Get current listening state
    /// </summary>
    public bool IsListening => currentListeningState;

    /// <summary>
    /// Reset robot to idle state
    /// </summary>
    public void ResetToIdle()
    {
        SetListening(false);

        if (animator != null)
        {
            animator.SetBool(hashIsListening, false);
        }

        if (idleScript != null)
        {
            idleScript.ResumeIdle();
        }
    }

    private void OnValidate()
    {
        // Auto-assign in editor
        if (animator == null)
        {
            animator = GetComponent<Animator>();
        }
    }
}
```

---

## 4. UNITY ANIMATOR SETUP

### Animator Controller Graph

**File Location:** `Assets/Animations/RobotAnimatorController.controller`

**Create Animator Controller:**
1. Right-click in Project window
2. Create > Animator Controller
3. Name it "RobotAnimatorController"
4. Double-click to open Animator window

---

### Animator Parameters

Add the following parameters:

| Parameter Name | Type    | Default Value | Description                           |
|----------------|---------|---------------|---------------------------------------|
| isListening    | Bool    | false         | True when child is vocalizing         |
| waveTrigger    | Trigger | -             | Triggers wave animation               |

**How to Add:**
1. Click "+" in Parameters panel
2. Select parameter type
3. Name exactly as shown above (case-sensitive)

---

### Animation States

**State 1: Idle** (Default State)
- **Name:** Idle
- **Motion:** Idle_Animation (create in next section)
- **Speed:** 0.083 (equals 12 FPS for 1-second animation)
- **Loop:** Checked
- **Tag:** None
- **Default State:** Yes (orange color in graph)

**State 2: Listening**
- **Name:** Listening
- **Motion:** Listening_Animation (create in next section)
- **Speed:** 0.083 (12 FPS)
- **Loop:** Checked
- **Tag:** None

**State 3: Wave**
- **Name:** Wave
- **Motion:** Wave_Animation (create in next section)
- **Speed:** 0.083 (12 FPS)
- **Loop:** No (plays once then exits)
- **Tag:** None

---

### State Transitions

**Transition 1: Idle → Listening**
- **Condition:** isListening == true
- **Has Exit Time:** Unchecked
- **Fixed Duration:** Unchecked
- **Transition Duration:** 0.1 seconds
- **Transition Offset:** 0
- **Interruption Source:** None

**Transition 2: Listening → Idle**
- **Condition:** isListening == false
- **Has Exit Time:** Unchecked
- **Fixed Duration:** Unchecked
- **Transition Duration:** 0.2 seconds
- **Transition Offset:** 0
- **Interruption Source:** None

**Transition 3: Idle → Wave**
- **Condition:** waveTrigger (trigger)
- **Has Exit Time:** Unchecked
- **Fixed Duration:** Unchecked
- **Transition Duration:** 0.1 seconds
- **Transition Offset:** 0
- **Interruption Source:** Current State

**Transition 4: Wave → Idle**
- **Condition:** None
- **Has Exit Time:** Checked
- **Exit Time:** 0.95 (95% through animation)
- **Fixed Duration:** Checked
- **Transition Duration:** 0.2 seconds
- **Transition Offset:** 0
- **Interruption Source:** None

**Transition 5: Listening → Wave**
- **Condition:** waveTrigger (trigger)
- **Has Exit Time:** Unchecked
- **Fixed Duration:** Unchecked
- **Transition Duration:** 0.1 seconds
- **Transition Offset:** 0
- **Interruption Source:** Current State

**Transition 6: Wave → Listening**
- **Condition:** isListening == true
- **Has Exit Time:** Checked
- **Exit Time:** 0.95
- **Fixed Duration:** Checked
- **Transition Duration:** 0.2 seconds
- **Transition Offset:** 0
- **Interruption Source:** None

---

### Animation Clip Creation

**Location:** `Assets/Animations/Clips/`

#### Animation Clip 1: Idle_Animation

**File Name:** Idle_Animation.anim
**Duration:** 12 frames @ 12 FPS = 1 second
**Loop:** Yes

**Instructions:**
1. Create > Animation
2. Name: Idle_Animation
3. Open Animation window
4. Select RobotRoot GameObject
5. Click "Create" in Animation window
6. Set sample rate to 12 FPS (top left of timeline)

**Keyframes:**

This animation is handled by RobotIdle.cs script, so this clip can be minimal or empty.
Alternative: Create subtle keyframes for additional effects.

**Empty Clip Option:**
- Frame 0: No keyframes needed (script handles all idle motion)

**Advanced Option (Optional):**
- Frame 0: RobotBody.Color = (1, 1, 1, 1)
- Frame 6: RobotBody.Color = (1, 1, 1, 1)
- Frame 12: RobotBody.Color = (1, 1, 1, 1)

---

#### Animation Clip 2: Wave_Animation

**File Name:** Wave_Animation.anim
**Duration:** 18 frames @ 12 FPS = 1.5 seconds
**Loop:** No

**Instructions:**
1. Create > Animation
2. Name: Wave_Animation
3. This animation is handled by RobotWave.cs script
4. Clip can be minimal trigger

**Keyframes:**

Since RobotWave.cs handles arm rotation, this clip just needs to exist.

**Minimal Setup:**
- Frame 0: (no keyframes, script controls rotation)
- Frame 18: (end of animation)

**Advanced Setup (if you want timeline control):**
You can optionally add event triggers:
- Frame 0: Animation Event → RobotWave.StartWave()
- Frame 18: Animation Event → RobotWave.StopWave()

---

#### Animation Clip 3: Listening_Animation

**File Name:** Listening_Animation.anim
**Duration:** 12 frames @ 12 FPS = 1 second
**Loop:** Yes

**Instructions:**
1. Create > Animation
2. Name: Listening_Animation
3. RobotListening.cs handles visual effects
4. Minimal clip needed

**Keyframes:**

Script handles all visual effects, so minimal clip:
- Frame 0: (no keyframes)
- Frame 12: (loop point)

**Optional Enhancement:**
Add subtle scale pulse:
- Frame 0: RobotBody.Scale = (1, 1, 1)
- Frame 6: RobotBody.Scale = (1.02, 1.02, 1)
- Frame 12: RobotBody.Scale = (1, 1, 1)

---

### Animation Events (Optional Enhancement)

You can add animation events to synchronize script calls:

**Idle_Animation Events:**
- None needed (continuous script update)

**Wave_Animation Events:**
- Frame 0: Call RobotWave.StartWave()
- Frame 18: Call RobotWave.StopWave()

**Listening_Animation Events:**
- Frame 0: Call RobotListening.SetListening(true)

**How to Add Events:**
1. Open Animation window
2. Select animation clip
3. Click on timeline where you want event
4. Click "Add Animation Event" button
5. In Inspector, select function to call

---

## 5. PREFAB SETUP

### Step-by-Step Prefab Creation

**Step 1: Create Hierarchy**
1. In Scene, create empty GameObject
2. Name it "RobotRoot"
3. Add Image component (will be removed later, just for setup)
4. Set as child of Canvas

**Step 2: Add Child GameObjects**
1. Right-click RobotRoot > UI > Image
2. Name it "RobotBody"
3. Right-click RobotRoot > UI > Image
4. Name it "RobotArm"
5. Right-click RobotRoot > UI > Image
6. Name it "RobotGlow"

**Step 3: Assign Sprites**
1. Select RobotBody
   - Image component > Source Image: Assign RobotBody sprite
   - Preserve Aspect: Check
   - Raycast Target: Uncheck
2. Select RobotArm
   - Image component > Source Image: Assign RobotArm sprite
   - RectTransform > Pivot: Set to (0.2, 0.8) for shoulder rotation
   - Preserve Aspect: Check
   - Raycast Target: Uncheck
3. Select RobotGlow
   - Image component > Source Image: Assign glow sprite
   - Color: Set alpha to 0 (transparent initially)
   - Preserve Aspect: Check
   - Raycast Target: Uncheck

**Step 4: Reorder Hierarchy**
Ensure order (top to bottom):
1. RobotGlow (renders first/behind)
2. RobotBody (middle layer)
3. RobotArm (renders last/front)

**Step 5: Position Elements**
1. Select RobotBody
   - RectTransform > Anchor Preset: Center
   - Anchored Position: (0, 0)
   - Size: Adjust to sprite (e.g., 300x400)
2. Select RobotArm
   - Position shoulder to align with body
   - Anchored Position: Adjust (e.g., -50, 50)
   - Size: Adjust to sprite (e.g., 120x180)
3. Select RobotGlow
   - Anchored Position: (0, 0)
   - Size: Slightly larger than body (e.g., 350x350)

**Step 6: Add Components to RobotRoot**
1. Select RobotRoot
2. Add Component > Animator
   - Controller: Assign RobotAnimatorController
3. Add Component > RobotIdle (script)
4. Add Component > RobotWave (script)
5. Add Component > RobotListening (script)
6. Add Component > RobotAnimatorController (script)

**Step 7: Assign Script References**

**RobotIdle Script:**
- Body Image: Drag RobotBody GameObject to this field

**RobotWave Script:**
- Arm Transform: Drag RobotArm GameObject to this field

**RobotListening Script:**
- Body Image: Drag RobotBody GameObject
- Glow Image: Drag RobotGlow GameObject

**RobotAnimatorController Script:**
- Animator: Should auto-assign (same GameObject)
- Idle Script: Drag RobotIdle component
- Wave Script: Drag RobotWave component
- Listening Script: Drag RobotListening component

**Step 8: Set RectTransform on RobotRoot**
1. Select RobotRoot
2. Set Anchors to Bottom Left (or your preferred position)
3. Set Anchored Position (e.g., -300, 200 for bottom-left placement)
4. Set Size Delta (e.g., 400, 400 as container)

**Step 9: Create Prefab**
1. Create folder: Assets/Prefabs
2. Drag RobotRoot from Hierarchy to Prefabs folder
3. Prefab created: RobotRoot.prefab

**Step 10: Test in Scene**
1. Delete RobotRoot from Hierarchy
2. Drag RobotRoot.prefab into Canvas
3. Enter Play mode
4. Should see idle bobbing/breathing
5. Test in Inspector:
   - Call RobotAnimatorController.TriggerWave()
   - Set RobotAnimatorController.SetListening(true)

---

### Prefab Variants (Optional)

You can create variants for different robot appearances:

**RobotRoot_Blue.prefab**
- Change RobotBody sprite color to blue tint
- Adjust RobotGlow color to blue

**RobotRoot_Red.prefab**
- Change RobotBody sprite color to red tint
- Adjust RobotGlow color to red

**How to Create Variant:**
1. Right-click RobotRoot.prefab
2. Create > Prefab Variant
3. Name it (e.g., RobotRoot_Blue)
4. Open prefab
5. Modify colors/sprites

---

## 6. SPRITE REQUIREMENTS

### RobotBody Sprite

**File Name:** RobotBody.png
**Location:** Assets/Sprites/Robot/

**Specifications:**
- **Format:** PNG with alpha transparency
- **Dimensions:** 1024x1024 pixels (square canvas)
- **Actual Robot Height:** ~900 pixels (leaving margin)
- **Design:**
  - Full robot body (torso, head, legs)
  - Simple, friendly, cartoon style
  - Bright colors appealing to kids
  - Clear facial features (eyes, mouth)
  - No arms (arm is separate sprite)
- **Pivot Point:** Center (0.5, 0.5)
- **Recommended Colors:**
  - Primary: Bright blue, orange, or green
  - Secondary: White or light gray for highlights
  - Eyes: Large, friendly (black pupils, white sclera)
  - Smile: Simple curved line or rounded rectangle

**Unity Import Settings:**
- Texture Type: Sprite (2D and UI)
- Sprite Mode: Single
- Pixels Per Unit: 100
- Mesh Type: Tight (for better performance)
- Extrude Edges: 0
- Pivot: Center
- Generate Mip Maps: Disabled
- Wrap Mode: Clamp
- Filter Mode: Bilinear
- Max Size: 2048
- Compression: High Quality (or platform-specific)
- Alpha Source: Input Texture Alpha
- Alpha Is Transparency: Checked

**Platform Overrides:**
- **Android:** ASTC 6x6 or ETC2
- **iOS:** ASTC 6x6 or PVRTC

---

### RobotArm Sprite

**File Name:** RobotArm.png
**Location:** Assets/Sprites/Robot/

**Specifications:**
- **Format:** PNG with alpha transparency
- **Dimensions:** 512x512 pixels (portrait orientation)
- **Actual Arm Size:** ~400x120 pixels (vertical arm)
- **Design:**
  - Single arm (left or right)
  - Match robot body style
  - Drawn vertically pointing down
  - Shoulder connection at top (20% from left)
  - Hand/fingers at bottom
  - Simple rounded shapes
- **Pivot Point:** **CRITICAL - (0.2, 0.8)**
  - X: 0.2 = Shoulder joint (20% from left edge)
  - Y: 0.8 = Upper arm (80% from bottom = 20% from top)
  - This allows natural rotation at shoulder

**Drawing Guidelines:**
1. Draw arm vertically (pointing down)
2. Shoulder connection at top (thicker)
3. Narrows toward hand at bottom
4. Keep it simple (3-4 segments: shoulder, upper arm, forearm, hand)
5. Match robot body color scheme

**Unity Import Settings:**
- Texture Type: Sprite (2D and UI)
- Sprite Mode: Single
- Pixels Per Unit: 100
- Mesh Type: Tight
- Pivot: Custom (0.2, 0.8) ← SET THIS IN SPRITE EDITOR
- Max Size: 1024
- Compression: High Quality
- Platform overrides same as body

**Setting Custom Pivot in Unity:**
1. Select RobotArm sprite in Project
2. Click "Sprite Editor" button in Inspector
3. In Sprite Editor, change Pivot dropdown to "Custom"
4. Set X: 0.2, Y: 0.8
5. Click Apply

---

### RobotGlow Sprite

**File Name:** RobotGlow.png
**Location:** Assets/Sprites/Robot/

**Specifications:**
- **Format:** PNG with alpha transparency
- **Dimensions:** 1024x1024 pixels (square)
- **Design:**
  - Soft circular/oval glow
  - Radial gradient from center
  - White center fading to transparent edges
  - Gaussian blur effect (soft edges essential)
  - No hard edges or shapes
- **Pivot Point:** Center (0.5, 0.5)
- **Alpha Channel:**
  - Center: 50% alpha (128)
  - Edges: 0% alpha (0)
  - Smooth gradient between

**Creating the Glow:**

**Option 1: Photoshop/GIMP**
1. Create 1024x1024 transparent canvas
2. Select Ellipse tool
3. Draw circle from center (800x800 pixels)
4. Fill with white
5. Filter > Blur > Gaussian Blur (100-150 pixel radius)
6. Adjust opacity to 50%
7. Export as PNG

**Option 2: Procedural in Unity**
1. Create simple white circle sprite
2. Apply Gaussian blur in image editor
3. Import to Unity
4. Set Material to UI/Default or custom shader with additive blend

**Unity Import Settings:**
- Texture Type: Sprite (2D and UI)
- Sprite Mode: Single
- Pixels Per Unit: 100
- Mesh Type: Tight
- Pivot: Center
- Max Size: 1024 (smaller than body to save memory)
- Compression: High Quality (needs smooth gradients)
- Alpha Is Transparency: Checked
- sRGB: Checked

**Color Settings:**
- In RobotGlow Image component, set color to:
  - RGB: (100, 200, 255) = Cyan/blue tint
  - A: 0 = Invisible initially (script animates alpha)

---

### Sprite Creation Tips

**Style Guidelines for Kids:**
- **Simple shapes:** Rounded rectangles, circles, ovals
- **Bright colors:** Saturated, cheerful (avoid dark/muddy colors)
- **High contrast:** Clear distinction between elements
- **Large features:** Big eyes, clear mouth, chunky limbs
- **Friendly:** Smile, welcoming pose, non-threatening

**Recommended Tools:**
- **Free:** GIMP, Krita, Inkscape, Piskel
- **Paid:** Adobe Illustrator, Affinity Designer, Aseprite
- **Online:** Figma, Photopea (free Photoshop alternative)

**Asset Packs (if you don't want to draw):**
Search Unity Asset Store or OpenGameArt.org for:
- "cartoon robot"
- "kids robot"
- "friendly robot 2D"

**Commission Artists:**
- Fiverr: $20-50 for simple robot sprites
- Upwork: $50-200 for complete set
- /r/gameDevClassifieds: Variable pricing

---

## 7. MOBILE OPTIMIZATION NOTES

### Animation Performance

**Use 12 FPS for Animations**
- Kids perceive 12 FPS as smooth for cartoon-style motion
- Reduces CPU/GPU load by 80% vs 60 FPS
- Battery friendly
- Nostalgic "cartoon" feel

**Setting 12 FPS:**
1. In Animation window, set Sample Rate: 12
2. In Animator Controller, set animation Speed: 0.083 (multiplier)
3. Or leave Speed at 1.0 and set clip FPS to 12

**Why 12 FPS works:**
- Traditional animation standard (Disney, Looney Tunes)
- Sufficient for non-action games
- Reduces memory and CPU significantly
- Kids don't notice difference in educational games

---

### Sprite Optimization

**Texture Sizes:**
- RobotBody: 1024x1024 max (512x512 for low-end devices)
- RobotArm: 512x512 max
- RobotGlow: 512x512 max (can use 256x256)

**Compression:**
- Use platform-specific compression (ASTC for modern, ETC2 for compatibility)
- Quality: 50-75% sufficient for cartoon sprites
- Avoid "Uncompressed" or "High Quality" unless necessary

**Atlas Packing:**
- Unity auto-packs UI sprites into atlas
- Ensure "Pack Tag" is empty (unless you want manual control)
- Keep sprites on same atlas for single draw call

**Sprite Mesh Type:**
- Use "Tight" mesh type for transparent sprites
- Reduces overdraw (GPU fills fewer pixels)
- Especially important for glow sprite

---

### Script Optimization

**Minimize Update Calls:**
- Use cached references (already done in scripts)
- Avoid GetComponent in Update
- Cache transform/RectTransform
- Use object pooling if instantiating

**Use Color32 Instead of Color:**

For even better performance, modify scripts:

```csharp
// Instead of:
Color color = new Color(1f, 0.5f, 0.2f, 1f);

// Use:
Color32 color = new Color32(255, 128, 51, 255);
```

**Why:** Color32 uses bytes (less memory, faster operations)

**Apply to Scripts:**
- RobotListening.cs: Change Color to Color32
- RobotIdle.cs: Change Color to Color32

---

### UI Optimization

**Disable Raycast Target:**
- RobotBody Image: Raycast Target = OFF
- RobotArm Image: Raycast Target = OFF
- RobotGlow Image: Raycast Target = OFF

**Why:** Raycasts are expensive, robot is not clickable

**Canvas Settings:**
- RobotRoot should be child of Canvas
- Canvas Render Mode: Screen Space - Overlay
- Pixel Perfect: Unchecked (too expensive for mobile)

**Batch Optimization:**
- Keep all robot sprites on same material
- Avoid changing material at runtime
- Use color tinting instead of material swaps

---

### Memory Optimization

**Sprite Memory:**
- 1024x1024 RGBA32 uncompressed = 4 MB
- 1024x1024 ASTC 6x6 compressed = ~300 KB
- **Use compression!**

**Animation Clips:**
- Keep clips minimal (scripts handle most motion)
- Avoid keyframe-heavy animations
- Use procedural animation (script-based) when possible

**Reference Caching:**
All scripts cache references in Awake():
- Faster than GetComponent each frame
- Reduces garbage collection
- Better battery life

---

### Battery Optimization

**Reduce Update Frequency:**

For even better battery life, update animations every other frame:

```csharp
private int frameCounter = 0;

void Update()
{
    frameCounter++;
    if (frameCounter % 2 != 0) return; // Skip every other frame

    // Animation logic here
}
```

**Use Fixed Update for Physics:**
- Not needed for UI animations
- Stick with Update for smooth visual feedback

**Pause When Not Visible:**
Add to RobotIdle.cs:

```csharp
private void OnBecameInvisible()
{
    isIdleActive = false;
}

private void OnBecameVisible()
{
    isIdleActive = true;
}
```

**Application Pause Handling:**
Robot scripts should pause when app backgrounded:

```csharp
private void OnApplicationPause(bool pauseStatus)
{
    if (pauseStatus)
    {
        // App going to background
        isIdleActive = false;
    }
    else
    {
        // App returning to foreground
        isIdleActive = true;
    }
}
```

---

### Build Settings

**IL2CPP Optimizations:**
- Player Settings > Scripting Backend: IL2CPP
- Faster execution than Mono
- Better for mobile

**Stripping Level:**
- Player Settings > Managed Stripping Level: Medium or High
- Removes unused code
- Reduces build size

**Graphics Settings:**
- Edit > Project Settings > Graphics
- Remove unnecessary shader variants
- Keep only "UI/Default" for UI elements

---

### Testing Performance

**Unity Profiler:**
1. Window > Analysis > Profiler
2. Build and Run on device with Development Build enabled
3. Monitor:
   - CPU: Should be <5ms per frame for UI
   - Rendering: Should be <10ms per frame
   - Memory: Should stay flat (no leaks)
   - Battery: Check device battery drain

**Target Metrics:**
- Frame Time: <16ms (60 FPS) or <33ms (30 FPS)
- Memory: <50 MB for robot alone
- Draw Calls: 1-2 for entire robot (batched)
- Vertices: <1000 for all robot sprites

**Optimization Checklist:**
- [ ] All sprites compressed (ASTC/ETC2)
- [ ] Raycast Target disabled on all images
- [ ] References cached in Awake
- [ ] Animations at 12 FPS
- [ ] Color32 used instead of Color
- [ ] No GetComponent in Update
- [ ] Application pause handling added

---

### Device-Specific Notes

**Low-End Devices (2-3 years old):**
- Reduce sprite sizes to 512x512
- Lower animation frame rate to 6 FPS
- Disable glow effect entirely
- Use simpler animations

**High-End Devices:**
- Can use 2048x2048 sprites
- 24 FPS animations
- More complex effects (particle systems, shaders)

**Detecting Device Performance:**

Add to RobotAnimatorController:

```csharp
private void Start()
{
    // Simple device tier detection
    if (SystemInfo.systemMemorySize < 2048) // Less than 2GB RAM
    {
        // Low-end device
        Application.targetFrameRate = 30;
        // Disable glow
        if (listeningScript != null)
        {
            listeningScript.enabled = false;
        }
    }
    else
    {
        // High-end device
        Application.targetFrameRate = 60;
    }
}
```

---

### Final Performance Tips

1. **Use Object Pooling** (if instantiating robots):
   - Pre-create robot instances
   - Activate/deactivate instead of Instantiate/Destroy

2. **Avoid Instantiate in Update:**
   - Never create GameObjects in Update loop
   - Use pre-placed prefabs in scene

3. **Minimize Garbage Collection:**
   - Avoid "new" in Update
   - Cache all references
   - Reuse objects instead of creating new ones

4. **Profile Early and Often:**
   - Test on oldest target device first
   - Optimize for low-end, scales up automatically

5. **Consider Animation Instancing:**
   - If multiple robots on screen, use same Animator Controller
   - Unity batches identical animators

---

## INTEGRATION EXAMPLE

### Connecting Robot to Microphone Input

In your main game manager or microphone script, call robot methods:

```csharp
public class GameController : MonoBehaviour
{
    [SerializeField] private MicrophoneInput micInput;
    [SerializeField] private RobotAnimatorController robotController;

    private void Update()
    {
        // Update robot listening state based on microphone
        if (micInput != null && robotController != null)
        {
            float volume = micInput.CurrentVolume;
            robotController.SetListeningFromVolume(volume);
        }
    }

    // Call this when child completes a task
    public void OnTaskCompleted()
    {
        if (robotController != null)
        {
            robotController.TriggerWave(); // Robot celebrates
        }
    }
}
```

---

## TROUBLESHOOTING

### Robot Not Animating

**Check:**
1. Animator component assigned on RobotRoot
2. Animator Controller assigned to Animator
3. Scripts attached to RobotRoot
4. References assigned in Inspector (Body, Arm, Glow images)
5. Animation clips exist and assigned to states
6. Parameters spelled correctly (case-sensitive)

**Debug:**
- Add Debug.Log statements to scripts
- Check Animator window in Play mode
- Verify parameters changing in Animator panel

---

### Arm Not Waving

**Check:**
1. RobotArm pivot point set to (0.2, 0.8)
2. Arm Transform assigned in RobotWave script
3. Wave trigger parameter exists in Animator
4. TriggerWave() being called

**Fix:**
- Select RobotArm sprite in Project
- Open Sprite Editor
- Set pivot to Custom (0.2, 0.8)
- Apply

---

### Glow Not Appearing

**Check:**
1. RobotGlow sprite assigned
2. RobotGlow color alpha starts at 0
3. Listening parameter triggering correctly
4. Glow image assigned in RobotListening script

**Debug:**
- Manually set Glow alpha to 1 in Inspector during Play
- If visible, script is not running
- Check SetListening being called

---

### Performance Issues

**Check:**
1. Sprite compression enabled
2. Raycast Target disabled
3. Animation frame rate set to 12 FPS
4. No GetComponent in Update

**Profile:**
- Use Unity Profiler on device
- Check CPU time per script
- Monitor memory for leaks

---

## COMPLETE SETUP CHECKLIST

- [ ] Created RobotRoot hierarchy in Canvas
- [ ] Assigned all three sprites (Body, Arm, Glow)
- [ ] Set RobotArm pivot to (0.2, 0.8)
- [ ] Created RobotAnimatorController.controller
- [ ] Added parameters: isListening (bool), waveTrigger (trigger)
- [ ] Created animation clips (Idle, Wave, Listening)
- [ ] Set animation sample rate to 12 FPS
- [ ] Created transitions between states
- [ ] Attached all 4 scripts to RobotRoot
- [ ] Assigned Animator component
- [ ] Assigned all script references in Inspector
- [ ] Disabled Raycast Target on all images
- [ ] Set sprite compression (ASTC/ETC2)
- [ ] Created prefab in Assets/Prefabs/
- [ ] Tested idle animation in Play mode
- [ ] Tested wave trigger
- [ ] Tested listening state
- [ ] Connected to microphone input
- [ ] Optimized for mobile (12 FPS, compressed sprites)
- [ ] Built to device and tested performance

---

**END OF DOCUMENTATION**

This complete guide provides everything needed to implement a fully animated, mobile-optimized 2D robot character in Unity 2023 LTS for your speech therapy game.
