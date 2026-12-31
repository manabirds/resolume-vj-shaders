# RingGate_299ea2 - VJ Visual Guide

## Visual Concept
RingGate_299ea2 is an ultra-high-end WebGL visual featuring concentric toroidal rings forming a deep-space portal. Nested torus rings with glowing bevel rims rotate at staggered glacial speeds around a black focal core as fine particle ribbons spiral inward between them. Designed for dark-dominant aesthetics with precise rim contrast and zero whiteout.

## Target Resolume Layer
- **Layer 4 (Main Visual Loop)**
- When running with `?layer=3`, the WebGL canvas renders with a transparent background (`alpha: true`) ideal for blending over lower layers in Resolume Arena 7.

## VJ Browser Spout Setup
1. Open the visual in Chrome or VJ Browser.
2. Append `?layer=3` if blending over background layers, or capture directly into Resolume via Spout (using Chrome To Spout plugin).
3. Use `?spout=1` to automatically hide on-screen HUD elements for clean output feeds.

## Keyboard & Mouse Controls
- **1 / 2 / 3**: Switch color palettes (Cyan/Magenta, Emerald/Violet, Gold/Deep Blue).
- **[ / ]**: Decrease / Increase BPM (-1 / +1).
- **Shift + [ / ] (or { / })**: Decrease / Increase BPM in steps of 10.
- **x / z**: Multiply / Divide speed scale (range: 0.125x to 8x).
- **Space**: Toggle boost overdrive (2x speed multiplier temporarily).
- **r**: Reset all parameters (BPM, speed, camera, palettes) to defaults.
- **Mouse Drag**: Orbit view (yaw/pitch offsets around the anchor).
- **Mouse Wheel**: Zoom in/out.
- **0**: Reset camera and anchor.

## URL Parameters
- `?bpm=138`: Sets base synchronization BPM (default: 138).
- `?speed=1.0`: Sets initial speed multiplier.
- `?layer=3`: Enables transparent background mode.
- `?hud=1`: Forces the tiny status HUD to remain permanently visible.
- `?spout=1`: Hides HUD for clean Spout capture.

## 16-Beat Seamless Loop
The core motion cycle is perfectly synchronized to a 16-beat loop at the reference BPM (138), ensuring glitch-free looping suitable for long-form live VJ sets without phase drift.