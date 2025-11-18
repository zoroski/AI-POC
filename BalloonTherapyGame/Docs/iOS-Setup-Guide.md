# iOS Setup Guide for Balloon Therapy Game

## Info.plist Configuration

After building the project in Unity for iOS, you'll need to add the following keys to your Info.plist file in Xcode.

### Required Keys

Add these entries to your Info.plist:

```xml
<key>NSMicrophoneUsageDescription</key>
<string>This app needs microphone access for the balloon blowing game to help with speech therapy exercises.</string>

<key>UIRequiredDeviceCapabilities</key>
<array>
    <string>microphone</string>
    <string>armv7</string>
</array>

<key>UISupportedInterfaceOrientations</key>
<array>
    <string>UIInterfaceOrientationPortrait</string>
</array>

<key>UIRequiresFullScreen</key>
<true/>
```

## Unity Player Settings for iOS

Configure these settings in Unity before building:

### General Settings
- **File > Build Settings > iOS**
- Target Minimum iOS Version: 12.0 or higher
- Architecture: ARM64
- Symlink Unity libraries: Enabled (for faster iteration)

### Player Settings (Edit > Project Settings > Player > iOS)

**Other Settings:**
- Target SDK: Device SDK
- Architecture: ARM64
- Scripting Backend: IL2CPP
- Configuration: Release

**Camera and Microphone Usage:**
- Camera Usage Description: Leave blank (not using camera)
- Microphone Usage Description: "This app needs microphone access for the balloon blowing game to help with speech therapy exercises."

**Interface Orientation:**
- Portrait: ✓ Checked
- Portrait Upside Down: Unchecked
- Landscape Left: Unchecked
- Landscape Right: Unchecked
- Requires Fullscreen: ✓ Checked

## Xcode Build Steps

1. **Build from Unity:**
   - File > Build Settings > iOS
   - Click "Build" and choose output folder
   - Unity will generate Xcode project

2. **Open in Xcode:**
   - Open the .xcodeproj file
   - Select your development team
   - Configure signing

3. **Verify Permissions:**
   - Select project in Project Navigator
   - Go to Info tab
   - Verify "Privacy - Microphone Usage Description" is present

4. **Build and Run:**
   - Connect iOS device
   - Select device as target
   - Click Run or Archive

## Testing Microphone Permissions

On first launch, the app will request microphone access. Users must tap "Allow" for the game to work properly.

If users deny permission:
- The game will detect no microphone
- Users must go to Settings > Privacy > Microphone to enable

## Troubleshooting

### Microphone Not Working
- Check permission in iOS Settings
- Verify Info.plist contains NSMicrophoneUsageDescription
- Test with another app to verify device microphone works

### App Rejected by App Review
- Ensure microphone usage description is clear
- Explain speech therapy purpose in App Review notes
- Demonstrate the feature in app preview video

## App Store Requirements

When submitting to App Store:

1. **App Description:** Clearly mention speech therapy purpose
2. **Keywords:** Include "speech therapy", "kids", "education"
3. **Age Rating:** Set appropriate age for children
4. **Privacy Policy:** Include microphone usage explanation
5. **App Preview Video:** Show the game in action with audio permission flow

## Additional Notes

- The app will automatically handle microphone lifecycle
- Microphone stops when app goes to background
- Microphone resumes when app returns to foreground
- No microphone data is recorded or transmitted
