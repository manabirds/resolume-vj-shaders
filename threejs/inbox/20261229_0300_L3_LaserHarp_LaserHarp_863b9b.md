# LaserHarp_863b9b (レーザーハープ) - VJ Visual Guide

## Visual Concept & Architecture
"LaserHarp" is a high-end WebGL immersive visual engineered for Trance music events. Built around the **RadialPhotonStrings** concept using a Stellar Ray Matrix coordinate system and LineSegment Distance Attenuation algorithms, it projects luminous, harmonic laser strings from dual emitter nodes intersecting translucent light sheets.

## Target Layer & VJ Browser Spout Setup
- **Target Resolume Layer**: Layer 3 (Overlay / Additive & Alpha transparent support).
- **Spout Capture Integration**: Open the visual in Chrome via VJ Browser with the URL parameter `?layer=3` enabled. The canvas background renders fully transparent (`alpha: true`), allowing seamless additive blending directly over lower Resolume layers without washing out.

## URL Parameters
- `?layer=3`: Enables transparent background mode for Layer 3 compositing.
- `?bpm=138`: Sets the reference tempo (default: 138 BPM).
- `?speed=1.0`: Multiplies overall motion speed.
- `?hud=1`: Keeps the parameter HUD permanently visible.
- `?emitters=2`: Adjusts active laser emitter nodes (1 to 4).
- `?sweepSpeed=1.0`: Controls the light-sheet rotational sweep frequency.
- `?gain=1.0`: Scales overall shader light emission.

## Controls & Keyboard Shortcuts
- **'1', '2', '3'**: Instant palette switching (1: Violet/Cyan/Gold, 2: Emerald/Violet/HotPink, 3: Gold/DeepBlue/White).
- **'B'**: Toggle Afterimage trails.
- **'Space'**: Toggle drop overdrive / boost mode (1.75x intensity).
- **'[' / ']'**: Decrease / Increase BPM (-/+ 1 BPM).
- **Shift + '[' / '}'**: Decrease / Increase BPM (-/+ 10 BPM).
- **'z' / 'x'**: Halve / Double motion speed multiplier.
- **'r'**: Reset BPM, speed, palette, and camera position to default.
- **Mouse Drag**: Orbit view (Yaw / Pitch).
- **Mouse Wheel**: Zoom in/out.
- **Arrow Keys**: Translate anchor point in X/Y plane.
- **'0'**: Reset camera position and anchor offsets.

## 16-Beat Seamless Loop
The animation strictly adheres to a 16-beat seamless loop cycle (`LOOP_BEATS = 16`), ensuring smooth, glitch-free VJ loops perfectly synchronized to 138 BPM.

## Popup Control Window
Press **'c'** in the asset window to open the external control panel for live VJ performance control without disturbing the Spout output feed.