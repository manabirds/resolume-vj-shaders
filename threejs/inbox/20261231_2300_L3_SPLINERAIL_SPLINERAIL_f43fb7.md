# SPLINERAIL_f43fb7 - VJ Visual Guide

## Visual Concept & Architecture
SPLINERAIL_f43fb7 is a high-end Trance WebGL visual featuring an 8-tube outer perimeter structural cage built using Centripetal Catmull-Rom splines. The central 55% of the screen remains completely empty and transparent, protecting Layer 1/2 DJ logos and visual elements. Glowing photon beads travel at constant arc-length speeds along the perimeter rails with subtle kick-reactive scaling.

## Target Layer & VJ Browser Setup
- **Target Layer:** Layer 3 (Overlay / Additive & Alpha transparent support).
- **Spout Capture:** Configure Chrome To Spout / VJ Browser with `?layer=3&spout=1` to run with a transparent alpha background, optimized for real-time composition in Resolume Arena 7.

## URL Parameters
- `?layer=3` - Enables transparent WebGL clear color.
- `?bpm=138` - Sets the internal reference tempo (default 138).
- `?speed=1` - Multiplier for overall animation velocity.
- `?hud=1` - Forces the status HUD to remain visible.
- `?spout=1` - Hides UI overlays for clean Spout capture mode.

## Keyboard & Mouse Controls
- `1` / `2` / `3` - Switch color palettes (Cyan/Magenta, Violet/Emerald, Gold/DeepBlue).
- `Space` - Toggle overdrive/boost intensity.
- `[` / `]` - Decrease / Increase BPM (-/+ 1 BPM).
- Shift + `[` / `]` - Decrease / Increase BPM (-/+ 10 BPM).
- `z` / `x` - Halve / Double speed multiplier.
- `r` - Reset BPM, speed, and camera transforms.
- `c` - Open separate control popup window.
- **Mouse Drag** - Orbit camera yaw and pitch around anchor.
- **Mouse Wheel** - Zoom in/out.
- **Arrow Keys** - Shift camera anchor point in X/Y (Shift + Up/Down for Z).
- `0` - Reset camera orbit and anchor.

## 16-Beat Seamless Loop
The visual engine strictly cycles every 16 beats at the reference 138 BPM, ensuring seamless VJ loop sync without phase drift.