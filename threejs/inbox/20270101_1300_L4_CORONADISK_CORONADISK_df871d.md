# CORONADISK (df871d) - Layer 4 VJ Visual Guide

## Visual Concept
A dense super-massive dark core sphere engulfed by swirling translucent plasma shells and anchored by glowing symmetric magnetic dipole flux arcs looping through deep space. Built specifically for Trance music events and VJ Browser / Resolume Arena 7 integration.

## Target Resolume Layer
- **Layer 4 (Main Visual Loop)**: Positioned to provide heavy hypnotic central anchor visuals with deep-space black voids and reactive energetic accents.

## VJ Browser & Spout Setup
- Open the asset URL in Chrome via VJ Browser (or OBS browser source).
- Append `?layer=3` to enable transparent background rendering (`WebGLRenderer({ alpha: true })`) for blending directly over lower Resolume layers.
- Use `?spout=1` to hide all HUD elements automatically during live performance capture.

## Keyboard & Mouse Controls
- **`1`, `2`, `3`**: Switch color palettes (Cyan/Cobalt/Gold, Violet/Emerald, Gold/DeepBlue).
- **`Space`**: Toggle overdrive / boost intensity.
- **`[` / `]`**: Decrease / Increase BPM (-1 / +1).
- **`Shift + [` / `Shift + ]`**: Decrease / Increase BPM (-10 / +10).
- **`z` / `x`**: Halve / Double speed multiplier.
- **`r`**: Reset BPM, speed, and camera offsets to defaults.
- **`0`**: Reset camera orbit/zoom.
- **Mouse Drag**: Orbit camera view around the core anchor.
- **Mouse Wheel**: Zoom in/out.

## URL Parameters
- `?bpm=138`: Set initial tempo (default: 138).
- `?speed=1.0`: Set speed multiplier.
- `?layer=3`: Enable transparent background mode.
- `?hud=1`: Permanently display the BPM/speed HUD.
- `?spout=1`: Hide launcher and HUD for clean Spout output.

## 16-Beat Seamless Loop
All rotations, plasma noise advections, and field oscillations are phase-locked to a 16-beat cycle at the reference 138 BPM, ensuring completely seamless looping without cuts or jumps during live sets.

## Control Window
Press `c` on your keyboard or open `threejs/control.html` to bring up the separate popup control window for remote asset and parameter management.