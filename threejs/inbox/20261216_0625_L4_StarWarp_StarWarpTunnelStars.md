# StarWarpTunnelStars VJ Guide

## Visual Concept & Architecture
StarWarpTunnelStars is an ultra-high-end VJ visual designed for Trance and electronic music performances, optimized for Resolume Arena 7 via VJ Browser (Chrome To Spout). It features a high-density, radially streaking starfield flowing through an infinite cylindrical tunnel with deep black contrast and rich neon color palettes.

## Target Resolume Layer
- **Layer 4 (Main Visual Loop)**: Ideal as a prominent background visual layer blending seamlessly with foreground geometric elements.

## Spout Capture Setup (?layer=3)
- Append `?layer=3` to the URL to enable WebGL transparent background mode for precise layer compositing in Resolume.

## Keyboard & Mouse Controls
- **1, 2, 3**: Switch color palettes (Cyan/Magenta, Violet/Emerald, Gold/DeepBlue).
- **B**: Toggle Afterimage trails.
- **Space**: Toggle speed overdrive boost (2.5x).
- **[ / ]**: Decrease / Increase BPM (-/+ 1 BPM).
- **Shift + [ / ] (or { / })**: Decrease / Increase BPM (-/+ 10 BPM).
- **x / z**: Multiply / Divide speed multiplier (2x / 0.5x).
- **r**: Reset BPM, speed, camera, and anchors to defaults.
- **0**: Reset camera orbit and zoom.
- **Arrow Keys**: Move camera anchor in XY; **Shift + Up/Down** moves in Z.
- **Mouse Drag**: Orbit view (Yaw / Pitch).
- **Mouse Wheel**: Zoom in / out.

## URL Parameters
- `?bpm=138`: Sets starting BPM (default 138).
- `?speed=1.0`: Sets speed multiplier.
- `?layer=3`: Enables transparent background mode.
- `?hud=1`: Keeps the HUD permanently visible.
- `?spout=1`: Hides all UI elements for clean Spout output.

## 16-Beat Seamless Loop
The animation runs on a locked 16-beat loop synchronized to the reference 138 BPM timeline, ensuring perfectly continuous VJ loops without hard cuts or phase jumps.

## Popup Control Window
Press **c** in the browser window to open a dedicated external control panel for managing palettes, BPM, speed, and camera triggers independently without affecting the Spout video feed.