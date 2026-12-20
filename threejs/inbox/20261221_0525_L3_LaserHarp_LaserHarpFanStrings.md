# LaserHarp FanStrings VJ Guide

## Visual Concept
A high-end Trance music event visual featuring 3D laser strings radiating from an emitter array, intersecting translucent light sheets with dynamic fan opening dynamics, kick-reactive flashes, and gold accent glints.

## Target Layer & VJ Integration
- **Target Layer**: Resolume Arena 7 **Layer 3** (Overlay / Additive & Alpha transparent support).
- **Spout Capture Setup**: Open Chrome via VJ Browser with the URL parameter `?layer=3&spout=1`. Capture the browser window in Resolume Arena as a Spout source and set the blend mode to Additive or Screen.

## Keyboard & Mouse Controls
- **1 - 3**: Switch color palettes (Cyan/Magenta, Violet/Emerald, Gold/DeepBlue).
- **B**: Toggle Afterimage trails.
- **Space**: Toggle drop overdrive (speeds up motion and boosts pulse intensity).
- **[ / ]**: Decrease / Increase BPM (-1 / +1).
- **Shift + [ / Shift + ]** (or `{` / `}`): Decrease / Increase BPM (-10 / +10).
- **x / z**: Multiply / Divide playback speed.
- **r**: Reset BPM, speed, and camera state.
- **Arrow Keys**: Move orbit anchor in XY (Shift + Up/Down for Z depth).
- **0**: Reset camera anchor, rotation, and zoom.
- **Mouse Drag**: Orbit camera view around anchor.
- **Mouse Wheel**: Zoom in/out.

## URL Parameters
- `?bpm=138`: Set initial BPM (default: 138).
- `?speed=1`: Set speed multiplier (default: 1.0).
- `?layer=3`: Enable transparent background mode for Layer 3 overlay.
- `?hud=1`: Keep BPM/speed HUD permanently visible.
- `?spout=1`: Hide HUD and launcher controls for clean Spout capture.

## 16-Beat Seamless Loop
The animation is mathematically bound to a strict 16-beat cycle, ensuring perfectly seamless VJ loops that never stutter or jump when looping in Resolume.

## Popup Control Window
Press `c` in the asset window to open the external popup control window, allowing remote control of palettes, BPM, speed, and camera parameters without cluttering the main Spout output.