# LaserTunnel_92c18f - Trance VJ Visual Guide

## Visual Concept & Architecture
`LaserTunnel_92c18f` is a high-octane, ultra-clean trance laser corridor built natively in Three.js with custom GLSL shaders and InstancedMesh optimization. It renders concentric neon vector hoops rushing toward a central vanishing point, casting sharp caustic beams across a slick dark floor plane, ideal for Layer 4 (Main Visual Loop) in Resolume Arena 7.

## VJ Browser & Spout Setup
- **Target Resolume Layer**: Layer 4 (Main Visual Loop)
- **Transparent Background Mode**: Append `?layer=3` to the URL to enable `WebGLRenderer({ alpha: true })` for native compositing over background layers in Resolume.
- **Spout Capture**: Use VJ Browser (Chrome to Spout) capturing this viewport at 60fps locked performance.

## Controls & Keyboard Hotkeys
- **`1`, `2`, `3`**: Switch color palettes (Cyan/Magenta, Violet/Emerald, Gold/DeepBlue).
- **`[` / `]`**: Decrease / Increase BPM (-/+ 1 BPM).
- **`{` / `}` (Shift + `[` / `]`)**: Decrease / Increase BPM (-/+ 10 BPM).
- **`z` / `x`**: Halve / Double speed multiplier.
- **`Space`**: Toggle overdrive drop boost (2x velocity).
- **`B`**: Toggle Afterimage motion trails.
- **`r`**: Reset all parameters, BPM, speed, and camera orientation to default.
- **`0`**: Reset camera position anchor and zoom.
- **Mouse Drag**: Orbit view (yaw / pitch).
- **Mouse Wheel**: Zoom in / out.
- **Arrow Keys**: Move camera anchor point in XYZ space.

## URL Parameters
- `?bpm=138`: Set starting tempo.
- `?speed=1.0`: Set initial speed multiplier.
- `?layer=3`: Enable alpha channel transparency.
- `?hud=1`: Keep HUD persistently visible.
- `?spout=1`: Hide launcher and UI elements for clean Spout transmission.

## Seamless Loop Architecture
The visual elements synchronize with a strict 16-beat cycle calculated against a 138 BPM master reference clock, ensuring completely seamless looping suitable for electronic music performances.

## Control Window Integration
Press `c` within the visualizer window or open `threejs/control.html` to trigger an external control panel for live asset switching, BPM overrides, and live palette adjustments.