# Asset Requirements - Balloon Therapy Game

Complete specifications for all visual and audio assets needed for the game.

## Table of Contents
1. [Sprites](#sprites)
2. [Audio Assets](#audio-assets)
3. [Import Settings](#import-settings)
4. [Asset Creation Tools](#asset-creation-tools)
5. [Free Asset Resources](#free-asset-resources)

---

## Sprites

### 1. Balloon Sprite

**File Name:** `Balloon.png`
**Location:** `Assets/Sprites/`

**Specifications:**
- **Format:** PNG with transparency (alpha channel)
- **Size:** 512x512 pixels minimum
- **Recommended Size:** 1024x1024 for high-quality devices
- **Shape:** Oval/teardrop balloon shape
- **Pivot Point:** Bottom center (0.5, 0.1) - set in Unity Sprite Editor
- **Design Notes:**
  - Smooth anti-aliased edges
  - Slight highlight/shine on top-left (simulates light reflection)
  - Subtle gradient from light to dark (top to bottom)
  - Leave space at bottom for string attachment

**Color Variants:**
You can either:
- **Option A:** Create one white/grayscale sprite and use Unity's color tinting
- **Option B:** Create separate sprites for each color:
  - `Balloon_Red.png`
  - `Balloon_Blue.png`
  - `Balloon_Green.png`
  - `Balloon_Yellow.png`
  - `Balloon_Pink.png`
  - `Balloon_Purple.png`

**Unity Import Settings:**
- Texture Type: Sprite (2D and UI)
- Sprite Mode: Single
- Pixels Per Unit: 100
- Filter Mode: Bilinear
- Compression: High Quality
- Max Size: 2048
- Format: RGBA32 (or platform-specific compression)

---

### 2. Balloon String Sprite

**File Name:** `BalloonString.png`
**Location:** `Assets/Sprites/`

**Specifications:**
- **Format:** PNG with transparency
- **Size:** 64x256 pixels
- **Shape:** Wavy vertical line or ribbon
- **Color:** Black, dark gray, or white (for tinting)
- **Pivot Point:** Top center (0.5, 1.0)
- **Design:** Gentle S-curve or straight line with slight wave
- **Thickness:** 3-5 pixels for main line, can have slightly thicker edges

**Unity Import Settings:**
- Texture Type: Sprite (2D and UI)
- Sprite Mode: Single
- Pixels Per Unit: 100
- Filter Mode: Bilinear
- Compression: High Quality

---

### 3. Robot Sprite Sheets

Each robot animation requires a sprite sheet. You can create these as individual frames or combined sheets.

#### 3a. Robot Idle Animation

**File Name:** `Robot_Idle.png`
**Location:** `Assets/Sprites/Robot/`

**Specifications:**
- **Format:** PNG with transparency
- **Frame Count:** 4-6 frames
- **Frame Size:** 512x512 pixels per frame
- **Layout:** Horizontal strip (all frames in one row)
- **Total Size:** 2048x512 (for 4 frames) or 3072x512 (for 6 frames)
- **Animation:** Gentle breathing/bobbing motion, optional blinking

**Animation Details:**
- Frame 1: Neutral position
- Frame 2: Slightly raised (inhale)
- Frame 3: Peak position
- Frame 4: Slightly lowered (exhale)
- Frames 5-6: Optional blink frames

#### 3b. Robot Encouraging Animation

**File Name:** `Robot_Encouraging.png`
**Location:** `Assets/Sprites/Robot/`

**Specifications:**
- **Format:** PNG with transparency
- **Frame Count:** 6-8 frames
- **Frame Size:** 512x512 pixels per frame
- **Layout:** Horizontal strip or 2-row grid
- **Animation:** Nodding motion, thumbs up, or encouraging wave

**Animation Details:**
- Frames 1-3: Nodding down
- Frames 4-6: Nodding up
- Frames 7-8: Return to neutral (optional)

#### 3c. Robot Excited Animation

**File Name:** `Robot_Excited.png`
**Location:** `Assets/Sprites/Robot/`

**Specifications:**
- **Format:** PNG with transparency
- **Frame Count:** 8-10 frames
- **Frame Size:** 512x512 pixels per frame
- **Layout:** 2-row grid (5 frames per row)
- **Animation:** Jumping, bouncing, arms waving, excited expression

**Animation Details:**
- Frames 1-3: Crouch/prepare to jump
- Frames 4-6: Jump up with arms raised
- Frames 7-8: Landing
- Frames 9-10: Settle back to excited stance

#### 3d. Robot Worried Animation

**File Name:** `Robot_Worried.png`
**Location:** `Assets/Sprites/Robot/`

**Specifications:**
- **Format:** PNG with transparency
- **Frame Count:** 6-8 frames
- **Frame Size:** 512x512 pixels per frame
- **Layout:** Horizontal strip or 2-row grid
- **Animation:** Hands on head, worried expression, slight shake/tremble

**Animation Details:**
- Frames 1-2: Raise hands to head
- Frames 3-6: Worried expression, slight trembling
- Frames 7-8: Hold worried pose

#### 3e. Robot Celebrate Animation

**File Name:** `Robot_Celebrate.png`
**Location:** `Assets/Sprites/Robot/`

**Specifications:**
- **Format:** PNG with transparency
- **Frame Count:** 10-12 frames
- **Frame Size:** 512x512 pixels per frame
- **Layout:** 2-row grid (6 frames per row)
- **Animation:** Jump for joy, confetti throwing gesture, big smile

**Animation Details:**
- Frames 1-3: Prepare for celebration jump
- Frames 4-6: Jump with arms raised, throwing confetti
- Frames 7-9: Peak of jump, spinning or arms wide
- Frames 10-12: Landing with happy pose

**Unity Import Settings for All Robot Sprites:**
- Texture Type: Sprite (2D and UI)
- Sprite Mode: Multiple
- Pixels Per Unit: 100
- Filter Mode: Bilinear
- Compression: High Quality
- Max Size: 4096
- After import, open Sprite Editor:
  - Use "Slice" > "Grid By Cell Count"
  - Set cell size to match frame size (512x512)
  - Apply changes

---

### 4. UI Sprites

#### 4a. Microphone Icon

**File Name:** `Icon_Microphone.png`
**Location:** `Assets/Sprites/UI/`

**Specifications:**
- **Format:** PNG with transparency
- **Size:** 128x128 pixels
- **Style:** Simple, clean microphone icon (studio mic or handheld mic)
- **Color:** White (will be tinted by code)
- **Design:** Bold, clear silhouette that's recognizable by kids

**Unity Import Settings:**
- Texture Type: Sprite (2D and UI)
- Sprite Mode: Single
- Pixels Per Unit: 100

#### 4b. Confetti Piece Sprites

**Location:** `Assets/Sprites/Confetti/`

Create 3-4 different shapes for variety:

**Confetti_Rectangle.png**
- Size: 64x64 pixels
- Shape: Thin rectangle (40x10 pixels within the 64x64 canvas)
- Color: White (tinted by code)

**Confetti_Circle.png**
- Size: 64x64 pixels
- Shape: Circle (diameter 20 pixels)
- Color: White

**Confetti_Triangle.png**
- Size: 64x64 pixels
- Shape: Triangle (20x20 pixels)
- Color: White

**Confetti_Star.png** (optional)
- Size: 64x64 pixels
- Shape: 5-point star (20x20 pixels)
- Color: White

**Unity Import Settings:**
- Texture Type: Sprite (2D and UI)
- Sprite Mode: Single
- Pixels Per Unit: 100

#### 4c. Background Sprite

**File Name:** `Background.png` or `Background.jpg`
**Location:** `Assets/Sprites/`

**Specifications:**
- **Format:** PNG or JPG (JPG if no transparency needed)
- **Size:** 1080x1920 pixels minimum (portrait)
- **Recommended:** 2160x3840 for high-DPI devices
- **Style:** Kid-friendly, bright, cheerful
- **Design Ideas:**
  - Sky blue gradient (light at top, darker at bottom)
  - Soft clouds scattered around
  - Stars or sparkles (optional)
  - Simple patterns (dots, circles)
  - Avoid busy patterns that distract from gameplay

**Unity Import Settings:**
- Texture Type: Sprite (2D and UI)
- Sprite Mode: Single
- Compression: High Quality (PNG) or Normal Quality (JPG)
- Max Size: 4096

#### 4d. Button Sprite

**File Name:** `Button_Restart.png`
**Location:** `Assets/Sprites/UI/`

**Specifications:**
- **Format:** PNG with transparency
- **Size:** 256x128 pixels
- **Shape:** Rounded rectangle
- **States Needed:**
  - Normal state: Bright color (green, blue, yellow)
  - Highlighted state: Slightly lighter/brighter
  - Pressed state: Slightly darker
- **Design:** Simple, large enough for kids to tap easily
- **Optional:** Add icon (refresh/restart symbol)

**Unity Import Settings:**
- Texture Type: Sprite (2D and UI)
- Sprite Mode: Single
- Pixels Per Unit: 100

**Unity Button Setup:**
- Use UI > Button
- Create 9-slice sprite for scalability
- Set up Button component with Transition: Sprite Swap
- Assign Normal, Highlighted, Pressed, Disabled sprites

---

## Audio Assets

### 1. Balloon Inflate Sound

**File Name:** `SFX_Balloon_Inflate.wav` or `.mp3`
**Location:** `Assets/Audio/SFX/`

**Specifications:**
- **Duration:** 2-4 seconds (loopable)
- **Type:** Breathing/wind sound or balloon stretching sound
- **Volume:** Medium, not too loud
- **Format:** WAV (44.1kHz, 16-bit) or MP3
- **Loop:** Should loop seamlessly
- **Style:** Gentle, continuous sound (like blowing air)

**Unity Import Settings:**
- Load Type: Compressed In Memory
- Compression Format:
  - Android: Vorbis
  - iOS: MP3
- Quality: 70%
- Sample Rate Setting: Preserve Sample Rate
- Preload Audio Data: Checked

---

### 2. Balloon Pop Sound

**File Name:** `SFX_Balloon_Pop.wav` or `.mp3`
**Location:** `Assets/Audio/SFX/`

**Specifications:**
- **Duration:** 0.5-1 second
- **Type:** Balloon pop (sharp, quick sound)
- **Volume:** Loud but not startling
- **Format:** WAV or MP3
- **Style:** Fun, satisfying pop sound

**Unity Import Settings:**
- Load Type: Decompress On Load (for instant playback)
- Compression Format:
  - Android: Vorbis
  - iOS: MP3
- Quality: 80%
- Preload Audio Data: Checked

---

### 3. Robot Encouraging Sounds

**File Names:**
- `VO_Robot_Encourage_01.wav`
- `VO_Robot_Encourage_02.wav`
- `VO_Robot_Encourage_03.wav`

**Location:** `Assets/Audio/Voice/`

**Specifications:**
- **Duration:** 1-2 seconds each
- **Type:** Voice clips or sound effects
- **Count:** 3-5 different clips for variety
- **Content Ideas:**
  - "Keep going!"
  - "You can do it!"
  - "Great job!"
  - Positive beep/boop sounds
- **Format:** WAV or MP3
- **Volume:** Clear, friendly, upbeat

**Unity Import Settings:**
- Load Type: Compressed In Memory
- Compression Format: Vorbis (Android), MP3 (iOS)
- Quality: 70%

---

### 4. Robot Excited Sounds

**File Names:**
- `VO_Robot_Excited_01.wav`
- `VO_Robot_Excited_02.wav`
- `VO_Robot_Excited_03.wav`

**Location:** `Assets/Audio/Voice/`

**Specifications:**
- **Duration:** 1-2 seconds each
- **Type:** Excited voice clips or energetic sounds
- **Count:** 3-5 different clips
- **Content Ideas:**
  - "Wow!"
  - "Amazing!"
  - "You're so close!"
  - Excited beeps/boops
- **Format:** WAV or MP3
- **Volume:** Energetic but clear

---

### 5. Robot Worried Sounds

**File Names:**
- `VO_Robot_Worried_01.wav`
- `VO_Robot_Worried_02.wav`
- `VO_Robot_Worried_03.wav`

**Location:** `Assets/Audio/Voice/`

**Specifications:**
- **Duration:** 1-2 seconds each
- **Type:** Concerned but not scary voice clips
- **Count:** 3-5 different clips
- **Content Ideas:**
  - "Uh oh!"
  - "Careful!"
  - "It's getting big!"
  - Worried beeps/boops
- **Format:** WAV or MP3
- **Volume:** Concerned but friendly

---

### 6. Celebration Sound

**File Name:** `SFX_Celebrate.wav` or `VO_Robot_Celebrate.wav`
**Location:** `Assets/Audio/SFX/` or `Assets/Audio/Voice/`

**Specifications:**
- **Duration:** 2-3 seconds
- **Type:** Celebratory sound or voice
- **Content Ideas:**
  - "Yay! You did it!"
  - Cheering sound
  - Victory fanfare
  - Happy music snippet
- **Format:** WAV or MP3
- **Volume:** Loud, celebratory, rewarding

**Unity Import Settings:**
- Load Type: Compressed In Memory
- Compression Format: Vorbis/MP3
- Quality: 80%

---

## Import Settings

### General Unity Import Guidelines

**For Sprites:**
1. Select sprite in Project window
2. In Inspector, set:
   - Texture Type: Sprite (2D and UI)
   - Sprite Mode: Single or Multiple
   - Pixels Per Unit: 100 (standard for UI)
   - Filter Mode: Bilinear
   - Compression: High Quality (for quality) or Normal Quality (for performance)
3. Platform-specific overrides:
   - **Android:** Format: ASTC 6x6 or ETC2
   - **iOS:** Format: ASTC 6x6 or PVRTC
4. Click Apply

**For Audio:**
1. Select audio file in Project window
2. In Inspector, set:
   - Force To Mono: Unchecked (unless file is stereo and you need mono)
   - Load Type:
     - Compressed In Memory: For short SFX (under 10 seconds)
     - Streaming: For music (not used in this game)
   - Preload Audio Data: Checked for SFX
   - Compression Format:
     - Android: Vorbis (best compatibility)
     - iOS: MP3 (native support)
   - Quality: 70-80% (good balance)
   - Sample Rate Setting: Preserve Sample Rate
3. Click Apply

### Compression Settings by Platform

**Android:**
- Sprites: ASTC 6x6 (good quality, wide support)
- Audio: Vorbis (excellent compression)

**iOS:**
- Sprites: ASTC 6x6 or PVRTC (hardware support)
- Audio: MP3 (native iOS format)

---

## Asset Creation Tools

### Free Tools

**For Sprites:**
- **GIMP** (Free, open-source, Windows/Mac/Linux)
  - https://www.gimp.org/
  - Excellent for creating and editing sprites
  - Supports layers, transparency, and all needed formats

- **Krita** (Free, open-source)
  - https://krita.org/
  - Great for digital painting and sprites
  - Intuitive interface

- **Inkscape** (Free, vector graphics)
  - https://inkscape.org/
  - Perfect for creating clean, scalable sprites
  - Export to PNG at any resolution

- **Piskel** (Free, online pixel art tool)
  - https://www.piskelapp.com/
  - Great for creating simple sprite animations
  - Browser-based, no installation needed

**For Audio:**
- **Audacity** (Free, open-source)
  - https://www.audacityteam.org/
  - Record voice clips
  - Edit and process audio
  - Export to WAV or MP3

- **Bfxr** (Free, online sound effects generator)
  - https://www.bfxr.net/
  - Generate retro game sounds
  - Perfect for robot beep/boop sounds
  - Export to WAV

- **Voice Recorder** (Built-in on phone)
  - Record voice clips for robot
  - Transfer to computer for editing

**For Music:**
- **GarageBand** (Free on Mac/iOS)
  - Create simple background music
  - Built-in loops and instruments

- **Caustic** (Free version available)
  - Mobile music creation
  - Good for electronic sounds

### Paid Tools

**For Sprites:**
- **Adobe Photoshop** ($)
- **Adobe Illustrator** ($ - vectors)
- **Affinity Designer** (One-time purchase, excellent alternative)
- **Aseprite** ($ - pixel art, very affordable)

**For Audio:**
- **Adobe Audition** ($)
- **FL Studio** ($)
- **Reaper** ($ - affordable, professional DAW)

---

## Free Asset Resources

If you want to use existing assets instead of creating your own:

### Sprite Resources

**Unity Asset Store:**
- https://assetstore.unity.com/
- Search for: "UI", "Cartoon", "Kids", "Balloon"
- Filter: Free assets

**OpenGameArt.org:**
- https://opengameart.org/
- Free game assets with various licenses
- Check license before using

**Itch.io:**
- https://itch.io/game-assets/free
- Many free sprite packs
- Varies in quality and license

**Kenny.nl:**
- https://kenney.nl/
- Thousands of free game assets
- CC0 license (public domain)

### Audio Resources

**Freesound.org:**
- https://freesound.org/
- Huge library of free sounds
- Various licenses (check each sound)
- Search for: "balloon pop", "balloon inflate", "kids voice"

**Zapsplat.com:**
- https://www.zapsplat.com/
- Free sound effects
- Requires attribution in some cases
- High quality

**Incompetech.com:**
- https://incompetech.com/music/
- Free music by Kevin MacLeod
- Requires attribution
- Royalty-free

**BBC Sound Effects:**
- https://sound-effects.bbcrewind.co.uk/
- Free for personal/educational use
- High quality professional recordings

### Font Resources (for UI text)

**Google Fonts:**
- https://fonts.google.com/
- Free, open-source fonts
- Easy to use in Unity with TextMeshPro
- Recommended: "Fredoka One", "Baloo", "Comic Neue"

---

## Asset Checklist

Before building your game, ensure you have:

### Sprites
- [ ] Balloon sprite (512x512+)
- [ ] Balloon string sprite
- [ ] Robot idle sprite sheet (4-6 frames)
- [ ] Robot encouraging sprite sheet (6-8 frames)
- [ ] Robot excited sprite sheet (8-10 frames)
- [ ] Robot worried sprite sheet (6-8 frames)
- [ ] Robot celebrate sprite sheet (10-12 frames)
- [ ] Microphone icon
- [ ] Confetti pieces (3-4 shapes)
- [ ] Background image
- [ ] Button sprite (restart)

### Audio
- [ ] Balloon inflate sound (loopable)
- [ ] Balloon pop sound
- [ ] Robot encouraging sounds (3-5 clips)
- [ ] Robot excited sounds (3-5 clips)
- [ ] Robot worried sounds (3-5 clips)
- [ ] Celebration sound

### Unity Setup
- [ ] All sprites imported with correct settings
- [ ] All audio imported with correct compression
- [ ] Sprite sheets sliced into frames
- [ ] Animator controllers created
- [ ] Animations created and assigned
- [ ] All references assigned in Inspector

---

## Notes on Asset Quality

### For Kids' Games

**Visual Guidelines:**
- **Colors:** Bright, saturated, appealing
- **Contrast:** High contrast for visibility
- **Shapes:** Simple, recognizable
- **Size:** Large enough to see on small screens
- **Style:** Consistent throughout (all cartoon or all realistic)

**Audio Guidelines:**
- **Volume:** Balanced, not too loud
- **Tone:** Friendly, encouraging, positive
- **Clarity:** Clear speech, no mumbling
- **Length:** Short clips (1-3 seconds max for voice)
- **Variety:** Multiple clips to avoid repetition

### Accessibility Considerations

- High contrast for color-blind players
- Clear visual feedback
- Volume controls (consider adding in settings)
- Simple, recognizable icons
- Large touch targets (min 44x44 points)

---

## Example Asset Creation Workflow

### Creating a Balloon Sprite in GIMP:

1. **Create New Image:**
   - File > New
   - Size: 1024x1024 pixels
   - Fill with transparency

2. **Draw Balloon:**
   - Use Ellipse Select Tool
   - Create oval shape (centered, 800x1000 pixels)
   - Fill with color
   - Add gradient overlay (light to dark)

3. **Add Highlight:**
   - Create new layer
   - Draw small white oval on top-left
   - Reduce opacity to 50%
   - Blur slightly

4. **Add Outline:**
   - Select > Border (5 pixels)
   - Fill with darker shade

5. **Export:**
   - File > Export As
   - Choose PNG
   - Name: Balloon.png
   - Save in Assets/Sprites/

### Recording Robot Voice Clips:

1. **Prepare Script:**
   - Write out all phrases
   - Keep them short and energetic

2. **Record:**
   - Use phone or computer mic
   - Record in quiet room
   - Do multiple takes

3. **Edit in Audacity:**
   - Import recording
   - Cut out best takes
   - Normalize volume
   - Add slight reverb (optional)
   - Trim silence
   - Export as WAV

4. **Import to Unity:**
   - Drag files to Assets/Audio/Voice/
   - Configure import settings

---

This document should provide everything you need to create or source all assets for the Balloon Therapy Game. Good luck with your asset creation!
