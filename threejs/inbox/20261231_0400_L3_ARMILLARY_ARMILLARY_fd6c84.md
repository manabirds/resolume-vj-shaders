# ARMILLARY_fd6c84 - VJ Browser / Resolume Integration Guide

## Visual Concept
Four concentric metallic celestial armillary gimbal rings intersect at skewed orthogonal angles, carrying micro-graduated dials and tick markers that rotate with precision mechanical gyration. Designed explicitly for Trance events, with an open center (radius >= 0.42) for crisp DJ logo readability and dark-dominant background compliance.

## Target Layer & VJ Browser Setup
- **Target Layer**: Layer 3 (Overlay / Additive & Alpha transparent support).
- **Spout Output URL**: Load in Chrome VJ Browser with `?layer=3&spout=1`.
- **Transparent Background**: Fully enabled via `alpha: true` and `clearAlpha: 0`.

## Keyboard & Mouse Controls
- **1, 2, 3**: Switch active color palettes (Cyan/Gold, Magenta/Emerald, Amber/DeepBlue).
- **Space (Hold)**: Overdrive drop boost (multiplies speed temporarily).
- **[ / ]**: Decrease / Increase BPM by 1 (Shift + [ / ] for +/- 10 BPM).
- **z / x**: Decrease / Increase speed multiplier.
- **r**: Reset BPM, speed, camera zoom, and anchor offsets to defaults.
- **Mouse Drag**: Orbit camera view around anchor.
- **Mouse Wheel**: Zoom in/out.
- **Arrow Keys**: Shift anchor position in X/Y (Shift/Ctrl + Up/Down for Z).
- **0**: Reset camera anchor and orientation.
- **c**: Open popup control window.

## URL Parameters
- `?layer=3`: Enables transparent alpha background for Layer 3 overlay.
- `?bpm=138`: Sets base tempo (default 138).
- `?speed=1.0`: Sets initial speed multiplier.
- `?hud=1`: Keeps the on-screen HUD permanently visible.
- `?spout=1`: Hides HUD and launcher UI for clean Spout capture.

## 16-Beat Seamless Loop
All rotations, ring gyrations, and shaders lock precisely to a 16-beat musical loop (`LOOP_BEATS = 16`), ensuring seamless continuous playback suitable for live VJ sets.