# LaserFan_3ea8f3 - Trance VJ Visual Guide

## Visual Concept
A dedicated Layer 3 (Overlay) additive laser fan emitter. A localized apex emits an intense fan of razor-thin white-hot laser lines cutting through microscopic volumetric haze cones. Designed specifically for Trance music events and VJ performance integration.

## Target Layer
- **Layer 3 (Overlay / Additive & Alpha transparent support)**
- Optimized for pure additive blending over background footage or lower VJ layers in Resolume Arena 7.

## VJ Browser (Chrome To Spout) Setup
1. Open VJ Browser and load the asset URL with `?layer=3&spout=1`.
2. Ensure transparent background mode is active (`alpha: true`).
3. Capture the browser window via Spout in Resolume Arena 7 and set blend mode to **Add** or **Screen** on Layer 3.

## Keyboard & Mouse Controls
- **1 - 3**: Switch color palettes (Cyan/Magenta, Violet/Emerald, Gold/DeepBlue).
- **B**: Toggle Afterimage trails.
- **Space**: Toggle drop overdrive (speed & intensity boost).
- **[` / `]** / **`{` / `}`**: Decrease / increase BPM (-1 / +1 or -10 / +10).
- **z / x**: Halve / double animation speed multiplier.
- **r**: Reset BPM, speed, and camera offsets to default.
- **0**: Reset camera orbit and position.
- **Arrow Keys**: Move camera anchor in XY plane.
- **Mouse Drag**: Orbit camera view around anchor point.
- **Mouse Wheel**: Zoom in/out.

## URL Parameters
- `?bpm=138`: Set initial tempo (default: 138).
- `?speed=1.0`: Set initial speed multiplier.
- `?layer=3`: Enable alpha transparency for VJ capture.
- `?hud=1`: Force HUD overlay to remain permanently visible.
- `?spout=1`: Hide launcher and UI elements for clean Spout capture.

## 16-Beat Seamless Loop
The visual is synchronized to a strict 16-beat loop (`LOOP_BEATS = 16`), ensuring smooth, mathematically perfect cyclical motion for live electronic music performances.

## Control Window Integration
Press **'c'** in the visual window or open `threejs/control.html` to launch a separate popup control panel for remote triggering, asset switching, and real-time parameter tuning without obstructing the Spout output stream.