# EchoRidge (d1227d) - VJ Visual Guide

## Visual Concept
A 3D terrain of log-frequency spectrum history scrolling into the depth axis featuring edge-emphasized wireframe ridges and a flat mirror valley floor in the center. Designed specifically for Layer 4 Main Visual Loop in Resolume Arena 7.

## Target Layer & VJ Setup
- **Target Layer**: Layer 4 (Main Visual Loop)
- **VJ Browser Setup**: Capture via VJ Browser (Chrome To Spout) for Resolume Arena 7.
- **Transparent Mode**: Append `?layer=3` to the URL for transparent canvas background integration.

## 16-Beat Seamless Loop
The visual choreography runs on a locked 16-beat loop synchronized to 138 BPM. All oscillations, terrain scrolls, and particle cycles seamlessly wrap back to their initial state without jumps.

## Keyboard & Mouse Controls
- **1 / 2 / 3**: Switch color palettes (Cyan/Violet, Emerald/Deep Blue, Gold/Crimson)
- **`[` / `]`**: Decrease / Increase BPM (Hold Shift for +/- 10 BPM)
- **`z` / `x`**: Halve / Double motion speed multiplier
- **Space**: Toggle overdrive boost
- **`r`**: Reset camera, BPM, and speed defaults
- **Mouse Drag**: Orbit view around camera anchor
- **Mouse Wheel**: Zoom in / out

## URL Parameters
- `?bpm=138`: Set initial base BPM
- `?speed=1.0`: Set initial speed multiplier
- `?layer=3`: Enable transparent background mode
- `?hud=1`: Keep status HUD permanently visible
- `?spout=1`: Enable Spout optimization mode (hides launcher UI)

## Control Window Integration
Press 'c' in the main window or open `threejs/control.html` to access the dedicated popup control panel for remote VJ triggering without cluttering Spout output.