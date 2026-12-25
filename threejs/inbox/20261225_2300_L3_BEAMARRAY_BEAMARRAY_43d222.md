# BEAMARRAY_43d222 VJ Visual Guide

## Visual Concept
ステージ・ビームアレイ (BEAMARRAY) is an ultra-high-end WebGL stage beam array designed specifically for trance music events. It features symmetrical festival truss arches with moving-head volumetric light cones sweeping diagonally across a pitch-black stage, maintaining a pristine dark center corridor for optimal Layer 1/2 DJ logo visibility in Resolume Arena 7.

## Target Layer & VJ Browser Spout Setup
- **Target Resolume Layer:** Layer 3 (Overlay / Additive & Alpha transparent support)
- **URL Parameters:** Append `?layer=3` to enable transparent background mode for Spout capturing in Chrome VJ Browser.
- **Spout Mode:** Use `?spout=1` to hide all UI overlays and HUD elements automatically.

## Keyboard Controls
- `1`, `2`, `3`: Switch color palettes (Cyan/Blue/Magenta, Violet/Emerald/Blue, Gold/Red/Blue).
- `Space` (Hold): Trigger drop overdrive / intensity boost.
- `[` / `]`: Decrease / Increase BPM (-/+ 1).
- `Shift + [` / `Shift + ]` (`{` / `}`): Decrease / Increase BPM (-/+ 10).
- `z` / `x`: Halve / Double simulation speed multiplier.
- `r`: Reset camera, BPM, and speed settings to defaults.
- `c`: Open separate popup control window.

## Mouse Controls
- **Drag:** Orbit view (yaw / pitch offsets around center anchor).
- **Scroll Wheel:** Zoom in / out smoothly.

## URL Parameters Reference
- `?layer=3`: Transparent background mode for Layer 3 overlay.
- `?bpm=138`: Set reference tempo (default 138).
- `?speed=1.0`: Set speed multiplier.
- `?hud=1`: Keep HUD visible permanently.
- `?spout=1`: Spout output mode (hides HUD and launcher buttons).