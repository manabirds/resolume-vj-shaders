# EchoRidge (エコーリッジ) - VJ Guide

## Visual Concept & Architecture
EchoRidge is a high-end VJ visual tailored for Trance music events, optimized for Resolume Arena 7 via VJ Browser (Chrome To Spout). It features a 3D log-frequency spectrum terrain scrolling continuously toward the horizon. The central valley acts as an ink-black mirror floor, flanked by towering crystalline ridges with glowing turquoise/violet wireframe edges.

## Target Resolume Layer
- **Layer 4 (Main Visual Loop)**: Best layered with additive blending over background motion loops or geometric tunnel loops.

## VJ Browser & Spout Setup
1. Open the asset in Chrome via VJ Browser with `?layer=3` parameter for alpha transparency support if required (`?layer=3&spout=1`).
2. Capture the Chrome window using the Spout receiver inside Resolume Arena 7.
3. The control HUD auto-hides when `?spout=1` is active.

## Keyboard & Mouse Controls
- **1, 2, 3**: Switch color palettes (Cyan/Violet, Violet/Emerald, Gold/DeepBlue).
- **Space**: Trigger drop overdrive (temporary speed boost).
- **[ / ]**: Decrease / Increase BPM (Shift + [ / ] for +/- 10 BPM).
- **x / z**: Double / Halve speed multiplier.
- **r**: Reset BPM, speed, and camera position.
- **c**: Open popup control window.
- **Mouse Drag**: Orbit camera view.
- **Mouse Wheel**: Zoom in/out.
- **0**: Reset camera anchor.

## URL Parameters
- `?bpm=138`: Set initial BPM (default: 138).
- `?speed=1.0`: Set speed multiplier.
- `?layer=3`: Enable transparent background mode (`WebGLRenderer` alpha).
- `?hud=1`: Force-display the speed/BPM HUD.
- `?spout=1`: Hide HUD for clean Spout output.
- `?peakHeight=1.0`: Adjust mountain ridge height.
- `?gain=1.0`: Adjust spectrum gain intensity.

## 16-Beat Seamless Loop
The visual cycle locks perfectly onto a 16-beat loop duration at 138 BPM, ensuring seamless VJ loops without jarring phase jumps.