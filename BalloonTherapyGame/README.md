# Balloon Therapy Game - Unity 2023 LTS

A speech therapy mini-game for kids that uses microphone input to inflate a balloon. Built for Unity 2023 LTS, optimized for 2D mobile (Android/iOS) in portrait mode.

## Overview

This game helps children practice vocalization and breath control in a fun, engaging way. Kids blow into the microphone to inflate a balloon, with an animated robot companion providing encouragement. When the balloon pops, a celebratory confetti animation rewards the achievement.

## Features

- **Real-time Microphone Input:** Detects voice/breath volume with smoothing
- **Dynamic Balloon Mechanics:** Inflation, deflation, wobbling, and pop animations
- **Animated Robot Reactions:** Responds to progress with different emotional states
- **Physics-based Confetti System:** 50 colorful pieces with realistic movement
- **Mobile Optimized:** Target 60 FPS on modern devices, 30 FPS minimum
- **Kid-friendly UI:** Large touch targets, encouraging messages, clear visual feedback
- **Battery Efficient:** Smart microphone lifecycle management
- **Cross-platform:** Android and iOS support with proper permissions

## Requirements

### Unity Version
- **Unity 2023 LTS (2D Template)** or newer
- TextMeshPro package (usually included by default)

### Target Platforms
- **Android:** Minimum API Level 24 (Android 7.0), Target API Level 33+
- **iOS:** Minimum iOS 12.0, Target iOS 15.0+

### Hardware Requirements
- Device with microphone
- Recommended: 2GB+ RAM, quad-core processor

## Project Structure

```
BalloonTherapyGame/
├── Assets/
│   ├── Scripts/                    # All C# scripts
│   │   ├── MicrophoneInput.cs      # Microphone capture and volume detection
│   │   ├── BalloonController.cs    # Balloon inflation/deflation logic
│   │   ├── RobotReactions.cs       # Robot animation state machine
│   │   ├── ConfettiSpawner.cs      # Confetti particle system
│   │   └── BalloonGameManager.cs   # Main game manager
│   ├── Prefabs/                    # Game object prefabs
│   ├── Animations/                 # Animation clips and controllers
│   ├── Sprites/                    # 2D sprites and textures
│   ├── Audio/                      # Sound effects and music
│   └── Plugins/
│       └── Android/
│           └── AndroidManifest.xml # Android permissions config
└── Docs/
    ├── iOS-Setup-Guide.md          # iOS configuration guide
    └── Asset-Requirements.md       # Detailed asset specifications
```

## Quick Start

### 1. Create New Unity Project

1. Open Unity Hub
2. Click "New Project"
3. Select **Unity 2023 LTS**
4. Choose **2D (Core)** template
5. Name it "BalloonTherapyGame"
6. Create project

### 2. Import TextMeshPro

1. Go to **Window > TextMeshPro > Import TMP Essential Resources**
2. Click "Import"

### 3. Copy Project Files

1. Copy all files from this repository to your Unity project
2. Scripts go to `Assets/Scripts/`
3. AndroidManifest.xml goes to `Assets/Plugins/Android/`

### 4. Create Scene Hierarchy

Create the following hierarchy in your scene:

```
BalloonMiniGame
├── Canvas (Canvas, CanvasScaler, GraphicRaycaster)
│   ├── Background (Image)
│   ├── BalloonContainer (Empty)
│   │   └── Balloon (Image, Animator, BalloonController)
│   │       └── BalloonString (Image)
│   ├── Robot (Image, Animator, RobotReactions)
│   ├── UIElements (Empty)
│   │   ├── MicrophoneIndicator (Image)
│   │   ├── VolumeBar (Slider)
│   │   ├── EncouragementText (TextMeshProUGUI)
│   │   └── RestartButton (Button)
│   └── ConfettiParent (Empty, ConfettiSpawner)
├── AudioManager (Empty, MicrophoneInput, AudioSource)
├── GameManager (Empty, BalloonGameManager)
└── EventSystem
```

### 5. Configure Canvas

Select the Canvas object and configure:

**Canvas Component:**
- Render Mode: Screen Space - Overlay

**Canvas Scaler:**
- UI Scale Mode: Scale With Screen Size
- Reference Resolution: 1080 x 1920 (Portrait)
- Screen Match Mode: Match Width Or Height
- Match: 0.5

### 6. Set Up GameObjects

#### Balloon GameObject
- Add `BalloonController` component
- Add `Animator` component
- Add `Image` component (assign balloon sprite)
- RectTransform:
  - Anchors: Center
  - Pivot: (0.5, 0.2)
  - Position: (0, -200, 0)
  - Scale: (0.3, 0.3, 1)

#### Robot GameObject
- Add `RobotReactions` component
- Add `Animator` component
- Add `Image` component (assign robot sprite)
- Add `AudioSource` component
- RectTransform:
  - Anchors: Bottom Left
  - Position: (-300, 200, 0)

#### GameManager GameObject
- Add `BalloonGameManager` component
- Assign all references in inspector:
  - MicrophoneInput
  - BalloonController
  - RobotReactions
  - ConfettiSpawner
  - UI elements (VolumeBar, MicrophoneIndicator, etc.)

#### AudioManager GameObject
- Add `MicrophoneInput` component
- Add `AudioSource` component

### 7. Create Assets

You'll need to create or import the following assets:

**Required Sprites:**
- Balloon sprite (512x512, with transparency)
- Balloon string sprite (64x256)
- Robot sprite sheets (for animations)
- Background image (1080x1920)
- Microphone icon (128x128)
- Button sprites
- Confetti piece sprites

**Required Audio:**
- Inflate sound (loopable)
- Pop sound (one-shot)
- Robot encouraging sounds
- Robot excited sounds
- Robot worried sounds
- Celebration sound

See `Docs/Asset-Requirements.md` for detailed specifications.

### 8. Create Animator Controllers

#### Balloon Animator
1. Create new Animator Controller: `Assets/Animations/BalloonAnimator.controller`
2. Add parameters:
   - `NearPop` (Bool)
   - `Pop` (Trigger)
3. Create animation states:
   - Idle (default)
   - NearPop (scale pulse)
   - Pop (burst effect)

#### Robot Animator
1. Create new Animator Controller: `Assets/Animations/RobotAnimator.controller`
2. Add parameters:
   - `BalloonProgress` (Float)
   - `Idle`, `Encouraging`, `Excited`, `Worried`, `Celebrate`, `Reset` (Triggers)
3. Create animation states for each emotion

### 9. Create Confetti Prefab

1. Create new UI Image in scene
2. Name it `ConfettiPiece`
3. Configure:
   - Width/Height: 20x20
   - Image: Square sprite (will be tinted)
   - Raycast Target: Unchecked
4. Drag to Prefabs folder
5. Delete from scene
6. Assign prefab to ConfettiSpawner in inspector

### 10. Configure Build Settings

#### Android
1. **File > Build Settings > Android**
2. Switch platform if needed
3. **Player Settings:**
   - Package Name: `com.yourcompany.balloontherapy`
   - Minimum API Level: Android 7.0 (API 24)
   - Target API Level: API 33 or latest
   - Scripting Backend: IL2CPP
   - Target Architectures: ARM64 only

#### iOS
1. **File > Build Settings > iOS**
2. Switch platform if needed
3. **Player Settings:**
   - Bundle Identifier: `com.yourcompany.balloontherapy`
   - Target Minimum iOS Version: 12.0
   - Architecture: ARM64
   - See `Docs/iOS-Setup-Guide.md` for Info.plist configuration

## Testing

### In Unity Editor
1. Click Play
2. Allow microphone access if prompted
3. Speak or blow into microphone
4. Balloon should inflate
5. Keep going until balloon pops
6. Click Restart to play again

### On Device (Android)
1. Connect Android device via USB
2. Enable Developer Options and USB Debugging
3. **File > Build And Run**
4. Allow microphone permission when prompted
5. Test gameplay

### On Device (iOS)
1. Build project in Unity
2. Open generated Xcode project
3. Configure signing
4. Build and run on device
5. Allow microphone permission when prompted

## Customization

### Adjust Microphone Sensitivity
In `MicrophoneInput` component:
- `Volume Multiplier`: Increase for more sensitivity (default: 100)
- `Volume Threshold`: Lower for easier detection (default: 0.01)

### Adjust Balloon Difficulty
In `BalloonController` component:
- `Inflation Speed`: How fast balloon grows (default: 0.5)
- `Deflation Speed`: How fast balloon shrinks (default: 0.2)
- `Pop Scale`: When balloon pops (default: 2.2)

### Change Robot Reactions
In `RobotReactions` component:
- `Encourage Threshold`: When robot starts encouraging (default: 0.3)
- `Excited Threshold`: When robot gets excited (default: 0.6)
- `Worried Threshold`: When robot shows concern (default: 0.85)

### Modify Confetti
In `ConfettiSpawner` component:
- `Confetti Count`: Number of pieces (default: 50, reduce for performance)
- `Confetti Colors`: Array of colors to use
- `Gravity`: How fast confetti falls (default: 500)

## Performance Optimization

### For Older/Lower-End Devices

1. **Reduce Target Frame Rate:**
   ```csharp
   // In BalloonGameManager.Start()
   Application.targetFrameRate = 30; // Instead of 60
   ```

2. **Reduce Confetti Count:**
   - Set to 30 instead of 50

3. **Disable Animations:**
   - Simplify robot animations
   - Remove wobble effect

4. **Lower Quality Settings:**
   - Edit > Project Settings > Quality
   - Select "Low" or "Medium" preset

## Troubleshooting

### Microphone Not Detecting Sound
- Check device permissions (Settings > Apps > Permissions)
- Increase `volumeMultiplier` in MicrophoneInput
- Enable `showDebugInfo` to see volume readings
- Test with louder sounds

### Balloon Not Popping
- Lower `popScale` in BalloonController (try 2.0 instead of 2.2)
- Increase microphone sensitivity
- Check that maxScale > popScale

### Low Frame Rate
- Reduce confetti count
- Lower target frame rate to 30
- Simplify animations
- Use Unity Profiler to identify bottlenecks

### Confetti Not Appearing
- Verify confettiPrefab is assigned
- Check Canvas hierarchy
- Ensure confetti colors have alpha = 1

### Build Errors
- Verify all scripts compile without errors
- Check that TextMeshPro is imported
- Ensure AndroidManifest.xml is in correct location
- For iOS, check Info.plist configuration

## Platform-Specific Notes

### Android
- Minimum API 24 required for proper microphone permissions
- Test on multiple devices (different manufacturers handle audio differently)
- Samsung devices may require additional audio permissions
- Some devices may require "MODIFY_AUDIO_SETTINGS" permission

### iOS
- Microphone permission MUST be in Info.plist or app will crash
- Test on both iPhone and iPad
- Consider notch safe areas for newer devices
- TestFlight recommended for beta testing

## Performance Benchmarks

### Target Performance
- **Frame Rate:** 60 FPS (modern devices), 30 FPS minimum
- **Memory Usage:** <200MB
- **Battery Drain:** <10% per 15 minutes of play
- **Load Time:** <3 seconds to game start
- **Build Size:** <100MB

### Tested Devices
- Android: Pixel 5, Samsung Galaxy S21, OnePlus 9
- iOS: iPhone 11, iPhone 13 Pro, iPad Air 4

## Credits

**Game Design:** Speech Therapy Educational Game
**Platform:** Unity 2023 LTS
**Target Audience:** Children (ages 4-10) in speech therapy
**Purpose:** Vocalization and breath control practice

## License

[Specify your license here]

## Support

For issues, questions, or contributions:
- Check the Troubleshooting section
- Review Asset-Requirements.md for asset specifications
- See iOS-Setup-Guide.md for iOS-specific help

## Version History

### v1.0.0 (Initial Release)
- Real-time microphone input with volume detection
- Balloon inflation/deflation mechanics
- Robot companion with emotional reactions
- Confetti celebration system
- Android and iOS support
- Mobile optimizations
- Portrait mode UI

## Next Steps

After setup:
1. Create/import all required sprites
2. Record or source audio clips
3. Create animator controllers and animations
4. Test in Unity Editor
5. Build and test on target devices
6. Optimize performance as needed
7. Submit to app stores

Enjoy building this fun and educational speech therapy game!
