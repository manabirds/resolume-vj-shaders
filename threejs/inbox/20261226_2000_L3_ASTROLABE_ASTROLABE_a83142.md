# ASTROLABE_a83142 - Trance VJ Visualizer

## Visual Concept & Architecture
ASTROLABE_a83142 is an ultra-high-end WebGL 3D visual designed specifically for trance music events and VJ performances. It features a multi-axis nested armillary astrolabe gimbal mechanism with procedural zodiac/meridian etching, ecliptic orbital star-pointers, and audio-reactive light pulses. The core structure is engineered with an entirely open dark central void (`uCenterGap >= 0.35`), ensuring a clean framing area for DJ logos and foreground overlays.

## Target Layer & Resolume Spout Capture
- **Target Layer:** Layer 3 (Overlay / Additive & Alpha transparent support).
- **Usage with VJ Browser (Chrome To Spout):** Load the visual with `?layer=3` in the query string. The WebGL renderer initializes with `alpha: true` and a transparent background (`setClearColor(0x000000, 0)`), perfectly tailored for additive blending and overlay composition over underlying VJ loops in Resolume Arena 7.

## URL Parameters
- `?layer=3` — Enables transparent background mode for overlay compositing.
- `?bpm=138` — Sets the reference tempo (default 138 BPM).
- `?speed=1.0` — Sets the global speed multiplier.
- `?hud=1` — Forces the status HUD to remain visible.
- `?spout=1` — Hides the launcher and HUD for clean Spout capture mode.

## Keyboard & Mouse Controls
- **`1`, `2`, `3`** — Switch between color palettes (Cyan/Magenta, Violet/Emerald, Gold/Deep Blue).
- **`[` / `]`** — Decrease / Increase BPM (-/+ 1 BPM).
- **`z` / `x`** — Halve / Double speed multiplier.
- **`Space`** — Toggle drop overdrive boost.
- **`r`** — Reset BPM, speed, zoom, and camera offsets to default.
- **`c`** — Open the popup control window.
- **Mouse Drag** — Orbit / pan view angles.
- **Mouse Wheel** — Zoom in / out (clamped between 0.5x and 2.5x).

## 16-Beat Seamless Loop
The visual execution relies on a rigorous 16-beat seamless loop architecture synchronized to 138 BPM. All rotation cycles, orbital paths, and shader time functions map cleanly onto an invariant mathematical phase cycle to prevent temporal drift during extended live sets.