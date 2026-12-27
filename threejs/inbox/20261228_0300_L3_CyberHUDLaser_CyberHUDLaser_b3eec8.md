# CyberHUDLaser (CyberHUDLaser_b3eec8)

Trance & Electronic VJ visual featuring precise mechanical telemetry dials rotating lazily along the display perimeter while razor-sharp emerald laser sheets slice laterally through the transparent foreground.

## Target Layer & VJ Integration
- **Target Layer**: Layer 3 (Overlay / Additive & Alpha transparent support).
- **Spout Capture**: Use Chrome to Spout / VJ Browser with `?layer=3` parameter for real-time alpha/additive blending directly into Resolume Arena 7.

## Controls & Keyboard Hotkeys
- **1 / 2 / 3**: Switch color palettes (Cyan/Deep Blue, Violet/Emerald, Gold/Deep Blue).
- **[` / `]** (or Shift + `{` / `}`): Decrease / Increase BPM (-1 / -10, +1 / +10).
- **`z` / `x`**: Halve / Double speed multiplier.
- **`r`**: Reset BPM, speed, camera rotation, and anchor offsets to default.
- **Space**: Toggle overdrive boost (speed multiplier 2.5x).
- **Mouse Drag**: Orbit view around the central anchor.
- **Mouse Wheel**: Zoom in/out.
- **Arrow Keys**: Move camera look target anchor in X/Y plane.
- **`0`**: Reset camera orbit and position offsets.
- **`c`**: Open the popup control window.

## URL Parameters
- `?layer=3`: Enables transparent WebGL background mode.
- `?bpm=138`: Sets starting reference BPM.
- `?speed=1.0`: Sets initial speed multiplier.
- `?hud=1`: Forces the HUD overlay to stay visible.
- `?spout=1`: Spout output mode (hides HUD and launcher buttons).

## Technical Architecture
- Built on Three.js r169 with custom GLSL shaders optimized for high-performance 60fps additive blending.
- Features a 16-beat seamless loop architecture synchronized with external BPM clocks.