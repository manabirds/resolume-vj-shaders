# SPECTRIDGE_55137e (スペクトラム・リッジ渓谷)

Layer 4 (Main Visual Loop) dedicated Three.js procedural WebGL visual optimized for Resolume Arena 7 via VJ Browser (Chrome To Spout).

## Visual Concept
Twin terrain ridges pulse upward in synchronization with audio frequencies, framing an infinitely deep and silent digital abyss. Features custom GLSL vertex displacement with Simplex noise, gradient contour shading, reactive peak glints, and deep royal blue to magenta strata.

## VJ Browser & Spout Setup
- Open in Chrome via VJ Browser.
- Append `?layer=3` for transparent alpha background compositing inside Resolume Layer 4.
- Append `?spout=1` to hide all UI overlays for clean capture.

## Controls & Hotkeys
- **1 / 2 / 3**: Switch Color Palettes (Cyan/Magenta, Violet/Emerald, Gold/DeepBlue)
- **B**: Toggle afterimage / visual trails state
- **Space (Hold)**: Trigger drop overdrive / speed burst
- **[ / ]**: Decrease / Increase BPM (-1 / +1)
- **Shift + [ / ]**: Decrease / Increase BPM (-10 / +10)
- **z / x**: Halve / Double speed multiplier
- **r**: Reset all parameters and camera offsets
- **Mouse Drag**: Orbit viewport around canyon center
- **Mouse Wheel**: Zoom in/out
- **c**: Open popup control window

## URL Parameters
- `?bpm=138`: Initial master tempo
- `?speed=1.0`: Speed multiplier
- `?width=18`: Canyon floor width
- `?height=5`: Ridge amplitude height
- `?hud=1`: Keep HUD permanently visible
- `?spout=1`: Spout output mode (hides HUD)