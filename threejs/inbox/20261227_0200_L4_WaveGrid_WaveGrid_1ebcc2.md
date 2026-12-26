# WaveGrid (WaveGrid_1ebcc2) - VJ Visual Guide

## Visual Concept & Architecture
WaveGrid_1ebcc2 is an ultra-high-end VJ visual tailored for **Resolume Arena 7 Layer 4 (Main Visual Loop)**. It renders an isometric undulating wireframe ocean terrain driven by multi-octave Simplex noise. Bright emissive neon crests roll rhythmically toward a distant vanishing point with pitch-black valleys, delivering absolute contrast and clean dark-dominant frames optimized for professional electronic music events.

## Target Layer & VJ Browser / Spout Setup
- **Target Layer:** Layer 4 (Main Visual Loop)
- **Spout Capture:** Load this visual inside Chrome via VJ Browser, append `?layer=3` or `?spout=1` to cleanly enable transparent background alpha rendering and suppress the on-screen HUD for Spout/Syphon streaming directly into Resolume Arena.

## Controls & Keyboard Shortcuts
- **`1` / `2` / `3`:** Switch color palettes (Cyan/Teal, Violet/Emerald, Gold/DeepBlue).
- **`[` / `]`:** Decrease / Increase BPM by 1 (Hold Shift for +/- 10).
- **`z` / `x`:** Halve / Double speed multiplier.
- **`Space`:** Trigger overdrive drop boost (hold down).
- **`r`:** Reset BPM, speed, camera zoom, and position offsets.
- **`Arrow Keys` / `Shift+Arrow Keys`:** Translate camera anchor offset in X, Y, and Z.
- **`0`:** Reset camera orientation and zoom.
- **`Mouse Drag`:** Orbit view (Yaw / Pitch).
- **`Mouse Wheel`:** Zoom in / out.
- **`c`:** Open popup control window.

## URL Parameters
- `?bpm=138`: Set starting tempo (default: 138).
- `?speed=1.0`: Set time speed scale multiplier.
- `?layer=3`: Enable transparent background mode (`WebGLRenderer({alpha:true})`).
- `?hud=1`: Force-display the HUD permanently.
- `?spout=1`: Spout output mode (hides launcher/HUD automatically).

## 16-Beat Seamless Loop
All wave displacements, camera sweeps, and particle flows synchronize precisely over a 16-beat loop duration (`LOOP_BEATS = 16`), ensuring perfectly seamless looping ideal for live trance and techno sets.