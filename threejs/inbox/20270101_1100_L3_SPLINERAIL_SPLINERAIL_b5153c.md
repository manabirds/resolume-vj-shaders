# SPLINERAIL_b5153c (Centripetal Tube Frame)

## Visual Concept & VJ Philosophy
SPLINERAIL_b5153c is an ultra-high-end WebGL 3D visual optimized for Trance music events and live VJing via Chrome-to-Spout into Resolume Arena 7. Featuring 7 interlocking Catmull-Rom perimeter rails channeled strictly around the extreme outer edges of the display area, this visual channels rhythmic streams of glowing photon beads along closed centripetal paths. The central area is kept completely unobstructed (normalized radius >= 0.55), ensuring DJ logos, lower-third overlays, and Layer 1/2 video mixes remain perfectly readable.

## Target Layer (Layer 3)
- Designed specifically for **Resolume Layer 3 (Additive / Alpha Transparent Mode)**.
- Supports `?layer=3` URL parameter to enforce transparent WebGL canvas rendering (`alpha: true`, `clearAlpha: 0`).

## VJ Browser / Spout Capture Setup
1. Open the asset in Chrome with `?layer=3&spout=1` (hiding UI overlays for clean capture).
2. Capture the Chrome window in **Resolume Arena 7** via Spout / Syphon plugin.
3. Set Layer 3 blend mode to **Additive** or **Screen** to overlay photon rails and glowing light pulses cleanly over your background mix.

## Keyboard Hotkeys & Controls
- **1, 2, 3**: Switch color palettes (Cyan/Gold/Violet, Violet/Emerald/Blue, Gold/Blue/Pink).
- **B**: Toggle background trail effects.
- **Space**: Overdrive boost (multiplies simulation speed and pulse intensity while held).
- **[ / ]**: Decrease / Increase BPM (-1 / +1).
- **Shift + [ / ]**: Decrease / Increase BPM in steps of 10.
- **x / z**: Multiply / Divide speed scale (0.125x to 8.0x).
- **r**: Reset BPM, speed multiplier, camera zoom, and anchor offsets to defaults.
- **Arrow Keys**: Move camera anchor / target center in XY space (Shift + Up/Down for Z depth).
- **0**: Reset camera anchor and zoom.
- **Mouse Drag**: Orbit camera view around center.
- **Mouse Wheel**: Zoom in/out.
- **c**: Open popup control window.

## URL Parameters
- `?layer=3`: Enables transparent background mode for Layer 3 compositing.
- `?bpm=138`: Sets reference BPM (default 138).
- `?speed=1.0`: Sets initial speed multiplier.
- `?hud=1`: Forces HUD visible continuously.
- `?spout=1`: Hides launcher UI and HUD for clean Spout capture.

## 16-Beat Seamless Loop Architecture
The entire motion graphics timeline is locked to a 16-beat seamless loop synchronized to 138 BPM, ensuring zero jitter or phase jumps when looping clips in Resolume.