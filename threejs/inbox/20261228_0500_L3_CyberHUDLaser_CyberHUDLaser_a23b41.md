# CyberHUDLaser_a23b41 - VJ Guide

## Visual Concept
Intricate mechanical telemetry dials spin along peripheral display edges while razor-thin emerald and magenta laser planes slice dynamically across the foreground. Designed exclusively for Layer 3 Overlay/Additive compositing in Resolume Arena.

## Resolume Setup & Spout Capture
1. Open the visual URL inside Chrome (or the VJ Browser Chrome-to-Spout plugin).
2. Append `?layer=3` to enable alpha transparency (`WebGLRenderer({ alpha: true })`).
3. Capture the window output via Spout and route it into Resolume Arena 7 on **Layer 3** with **Additive** or **Screen** blending mode.

## Controls & Hotkeys
- **1 / 2 / 3**: Switch color palettes (Cyan/Magenta, Violet/Emerald, Gold/DeepBlue).
- **[ / ]**: Decrease / Increase BPM (Shift + `[` / `]` for +/- 10 BPM).
- **z / x**: Halve / Double speed multiplier.
- **Space**: Toggle drop overdrive (2x speed boost).
- **r**: Reset camera, BPM, and speed defaults.
- **Mouse Drag**: Orbit camera view around center anchor.
- **Mouse Wheel**: Zoom in/out.
- **c**: Open external control panel window.

## URL Parameters
- `?layer=3`: Enables transparent background mode for overlay compositing.
- `?bpm=138`: Sets initial reference tempo.
- `?speed=1.0`: Sets speed multiplier.
- `?hud=1`: Keeps status HUD permanently visible.
- `?spout=1`: Hides all overlay UI for clean Spout capture.