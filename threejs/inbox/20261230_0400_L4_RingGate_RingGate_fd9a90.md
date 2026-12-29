# RingGate_fd9a90 (ConcentricRingPortal)

## Visual Concept
RingGate_fd9a90 is an ultra-high-end VJ visual tailored for Trance music events, featuring nested concentric toroidal portals rotating at differential angular velocities. Spiraling micro-particle vortex streams channel energy straight into the dark aperture center, creating a hypnotic gateway with deep rim contrast and rich neon accents.

## Target Layer
Designed for **Layer 4 (Main Visual Loop)** in Resolume Arena 7.

## VJ Browser & Spout Setup
- Load this asset inside VJ Browser or Chrome.
- Append `?layer=3` to enable transparent background mode for seamless compositing over lower layers.
- Use **Chrome to Spout** plugin or Syphon/Spout sender to pipe the visuals directly into Resolume Arena 7.

## URL Parameters
- `?bpm=138` - Set base tempo (default: 138).
- `?speed=1.0` - Set speed multiplier.
- `?layer=3` - Enable transparent background.
- `?hud=1` - Keep the heads-up display permanently visible.
- `?spout=1` - Hide HUD and launcher buttons for clean Spout output.

## Keyboard Controls
- `1`, `2`, `3` - Switch color palettes (Cyan/Magenta, Violet/Emerald, Gold/DeepBlue).
- `B` - Toggle motion blur afterimage trails.
- `Space` - Toggle overdrive boost (2.5x speed surge).
- `[` / `]` - Decrease / Increase BPM by 1.
- `{` / `}` (Shift + `[` / `]`) - Decrease / Increase BPM by 10.
- `z` / `x` - Halve / Double speed multiplier.
- `r` - Reset all parameters to default state.
- `0` - Recenter camera orientation.

## Mouse & Camera Controls
- **Drag Left/Right/Up/Down** - Orbit camera view around center anchor.
- **Scroll Wheel** - Zoom in/out smoothly (0.5x to 2.5x).

## 16-Beat Seamless Loop
The animation strictly cycles over a 16-beat phase duration (`LOOP_BEATS = 16`), guaranteeing absolute loop perfection for live VJ sets.

## Control Window Integration
Press `c` or open `threejs/control.html` in a popup window to remotely manage palettes, BPM, speed multipliers, and camera parameters without cluttering your Spout output.