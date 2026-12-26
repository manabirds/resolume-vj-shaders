# CircuitBoard_89cd67 - VJ Visual Guide

## Visual Concept
CircuitBoard_89cd67 is an ultra-high-end WebGL VJ visual built with Three.js, implementing the **NodeMatrixOverlay** concept. Thin glowing vector traces weave along the extreme edges of an additive overlay plane, dispatching binary data packets along orthogonal pathways while leaving the middle compositionally empty for clean layering in Resolume Arena 7.

## Target Resolume Layer
- **Layer 3 (Overlay / Additive & Alpha transparent support)**
- Background is fully transparent (`?layer=3` active by default), allowing clean additive blending over underlying footage or generative loops.

## VJ Browser (Chrome To Spout) Setup
1. Open the visual URL in Chrome or VJ Browser.
2. Ensure `?layer=3` is in the URL parameters for transparent background capture.
3. In Resolume Arena 7, capture the browser window/texture via Spout / Syphon into **Layer 3**, setting blend mode to **Additive** or **Screen** for optimal luminous cyber aesthetic.

## Keyboard Controls
- **1 / 2 / 3**: Switch Color Palettes (Emerald Green, Cyan/Deep Blue, Magenta/Violet)
- **Space**: Toggle Kick Overdrive (2x speed boost)
- **[ / ]**: Decrease / Increase BPM by 1
- **Shift + [ / Shift + ]** (or `{` / `}`): Decrease / Increase BPM by 10
- **z / x**: Halve / Double speed multiplier
- **r**: Reset BPM, speed, camera rotation, and zoom to default
- **c**: Open popup control window

## Mouse & Camera Controls
- **Mouse Drag**: Orbit view (Yaw / Pitch around center anchor)
- **Mouse Wheel**: Zoom in / out (Distance scale clamped 0.5x - 2.5x)

## URL Parameters
- `?bpm=138`: Set initial reference BPM (default 138)
- `?speed=1.0`: Set initial speed multiplier
- `?layer=3`: Enable alpha transparent background mode for Layer 3 compositing
- `?hud=1`: Keep HUD permanently visible
- `?spout=1`: Hide launcher and UI elements for clean Spout capture

## 16-Beat Seamless Loop
The visual operates on an exact 16-beat loop synchronized to the reference BPM (138 BPM by default). All phase offsets, data packet positions, and peripheral rotations loop seamlessly without phase drift.