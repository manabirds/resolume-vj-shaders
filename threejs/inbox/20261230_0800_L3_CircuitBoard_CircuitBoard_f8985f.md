# CircuitBoard_f8985f - VJ Visual Guide

## Visual Concept & Architecture
"CircuitBoard_f8985f" is an ultra-high-end WebGL visual designed specifically for Layer 3 (Overlay / Additive) integration in Resolume Arena 7 via VJ Browser (Chrome to Spout). 

- **Concept**: Precision glowing pathways form right-angle electronic schematics along the extreme screen borders while micro-pulses travel rhythmically across the dark substrate.
- **Composition**: Flat Peripheral Margin Framing keeps the center perfectly readable while electronic traces and micro-data packets stream along orthogonal 2D-planes.
- **Dark-Dominant Engineering**: Strict HDR contrast control ensures pitch-black background spaces, avoiding screen whiteouts.

## Target Resolume Layer
- **Layer 3 (Overlay / Additive)**: Rendered with alpha transparency enabled (`?layer=3`). Ideal for blending over background loops with Additive or Screen transfer modes.

## VJ Browser & Spout Setup
1. Open the asset inside VJ Browser or Chrome pointing to your local/remote server.
2. Add `?layer=3&spout=1` to the URL parameters to enable transparent background mode and hide UI/HUD overlays.
3. Capture the Chrome window via Spout in Resolume Arena 7 and route it to Layer 3.

## Keyboard & Mouse Controls
- **[1, 2, 3]**: Switch color palettes (Cyan/Magenta, Violet/Emerald, Gold/DeepBlue).
- **[ / ]**: Decrease / Increase BPM (Shift + [ / ] for +/- 10 BPM).
- **[z / x]**: Halve / Double speed multiplier.
- **[Space]**: Overdrive speed boost (held down).
- **[r]**: Reset BPM, speed, camera, and anchors to default.
- **[Arrow Keys]**: Shift anchor position in X/Y plane.
- **[0]**: Reset camera and anchor.
- **[Mouse Drag]**: Orbit yaw/pitch around anchor.
- **[Mouse Wheel]**: Zoom in / out.

## URL Parameters
- `?bpm=138`: Set base tempo (default: 138).
- `?speed=1.0`: Set speed multiplier.
- `?layer=3`: Enable alpha transparency for Layer 3 overlay.
- `?hud=1`: Force-display the speed/BPM HUD.
- `?spout=1`: Hide HUD and launcher elements for clean Spout capture.

## Seamless Loop
Built on a precise 16-beat cycle (`LOOP_BEATS = 16`), ensuring flawless integration with live electronic music sets and seamless visual looping.