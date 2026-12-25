# LaserHarp - PrismHarmonicArray (VJ Visual Asset)

## Visual Concept
A circular ring of vertical cyan laser strands vibrates dynamically with acoustic frequency nodes while intersecting translucent chromatic diffraction fans in an empty black void. Optimized for high-end Trance and electronic music VJ performances.

## Target Layer & VJ Integration
- **Target Layer:** Layer 3 (Overlay / Additive & Alpha transparent support).
- **Spout Output:** Designed specifically to be captured via Chrome to Spout and brought directly into Resolume Arena 7.
- **URL Parameters:**
  - `?layer=3`: Enables transparent background mode (`WebGLRenderer({ alpha: true })`).
  - `?bpm=138`: Sets the reference tempo (default: 138 BPM).
  - `?speed=1.0`: Multiplies the base timeline speed.
  - `?gain=1.0`: Controls overall laser intensity.
  - `?hud=1`: Keeps the HUD permanently visible.
  - `?spout=1`: Hides all launcher buttons and HUD for clean Spout capture.

## Keyboard & Mouse Controls
- **`1`, `2`, `3`**: Switch color palettes (Cyan/Magenta, Violet/Emerald, Gold/DeepBlue).
- **`[` / `]`**: Decrease / Increase BPM by 1.
- **`Shift + [` / `Shift + ]` (`{` / `}`)**: Decrease / Increase BPM by 10.
- **`z` / `x`**: Halve / Double speed multiplier.
- **`Space` (Hold)**: Trigger overdrive boost.
- **`r`**: Reset BPM, speed, camera angle, and zoom to defaults.
- **`c`**: Open the dedicated popup control window.
- **Mouse Drag**: Orbit view around the central focal point.
- **Mouse Wheel**: Zoom in / out smoothly.

## 16-Beat Seamless Loop Architecture
The visual progression is anchored to a strict 16-beat cycle calculated via the current BPM and speed multiplier, ensuring zero phase jumps or visual stutters during live VJ mixing.