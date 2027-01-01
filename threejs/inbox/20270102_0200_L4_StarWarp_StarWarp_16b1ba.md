# StarWarp (StarWarp_16b1ba) - VJ Visual Guide

## Visual Concept & Architecture
StarWarp is a high-intensity Hyperbolic Streak Field designed specifically for Trance music events. Utilizing a Log-Polar Spherical coordinate system and custom GLSL velocity vector scaling shaders, stellar points elongate into luminous radial streaks bursting from a central focal point to express intense forward hyperspace velocity. The asset maintains a dark-dominant, high-contrast visual footprint to prevent washout in Resolume Arena 7.

## Target Resolume Layer
- **Layer 4 (Main Visual Loop)**: Positioned to provide deep spatial velocity and energetic background/midground motion behind foreground elements.

## VJ Browser & Spout Capture Setup
- Open in Chrome / VJ Browser for Resolume.
- Use `?layer=3` URL parameter if transparency capture is needed (e.g., `?layer=3` enables alpha background support).
- Use `?spout=1` to hide all UI elements during live Spout texture sharing.

## Keyboard & Mouse Controls
- **`1` / `2` / `3`**: Switch color palettes (Cyan/Magenta, Violet/Emerald, Gold/DeepBlue).
- **`Space`**: Toggle hyperspace speed overdrive boost (2.5x velocity multiplier).
- **`[` / `]`**: Decrease / Increase BPM by 1 (Hold `Shift` for +/- 10 BPM).
- **`x` / `z`**: Multiply / Divide speed scale (range: 0.125x to 8.0x).
- **`r`**: Reset BPM, speed multiplier, camera position, and offsets to defaults.
- **`Arrow Keys`**: Move the camera anchor point in X/Y axes (Shift + Up/Down for Z-axis depth).
- **`0`**: Reset camera anchor, orbit, and zoom.
- **Mouse Drag**: Orbit camera view around the focal anchor.
- **Mouse Wheel**: Zoom in/out.

## URL Parameters
- `?bpm=138`: Set initial BPM (default: 138).
- `?speed=1.0`: Set initial speed multiplier.
- `?layer=3`: Enable alpha transparent background mode.
- `?hud=1`: Force HUD overlay to stay visible constantly.
- `?spout=1`: Hide HUD and launcher elements for clean Spout capture.

## 16-Beat Seamless Loop
The visual cycle is mathematically locked to a 16-beat loop (`LOOP_BEATS = 16`), ensuring smooth periodic resets and zero phase drifting over long DJ sets.

## Popup Control Window Integration
Press **`c`** inside the main browser window or open `threejs/control.html` to launch a dedicated secondary control panel for remote asset management, BPM tuning, and palette switching during live performances.