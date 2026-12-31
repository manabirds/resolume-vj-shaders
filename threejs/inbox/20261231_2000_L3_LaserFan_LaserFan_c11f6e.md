# LaserFan_c11f6e VJ Visual Guide

## Visual Concept & Theme
LaserFan_c11f6e is an ultra-high-end VJ visual tailored for Trance music events and optimized for Resolume Arena 7 via VJ Browser (Chrome To Spout). A compact emitter sweeps a razor-thin fan of white-hot laser beams across volumetric haze cones in a hypnotic, pendulum-like mechanical scanning arc. Center remains clean and punchy, maintaining pitch-black contrast.

## Target Layer & Resolume Setup
- **Target Layer:** Layer 3 (Overlay / Additive & Alpha transparent support)
- **Spout Integration:** Open VJ Browser, point it to the local asset URL with `?layer=3&spout=1`. Set Resolume Blend Mode to **Additive** or **Screen** on Layer 3 for gorgeous glowing overlays.

## Keyboard Controls
- **1, 2, 3:** Switch color palettes (Cyan/Magenta, Violet/Emerald, Gold/DeepBlue)
- **[ / ]:** Decrease / Increase BPM (-1 / +1)
- **Shift + [ / ] (or { / }):** Decrease / Increase BPM by 10
- **x / z:** Multiply / Divide speed multiplier (0.125x to 8x)
- **Space:** Toggle drop overdrive (momentary intensity boost)
- **r:** Reset BPM, speed, camera orientation, and offsets
- **c:** Open standalone control window

## Mouse & Camera Controls
- **Click & Drag:** Orbit camera yaw and pitch around the center anchor
- **Mouse Wheel:** Zoom in and out
- **Arrow Keys:** Translate camera anchor point
- **0:** Reset camera anchor and zoom

## URL Parameters
- `?layer=3`: Enables transparent WebGL canvas background for Alpha / Additive compositing.
- `?bpm=138`: Sets initial BPM (default: 138).
- `?speed=1.0`: Sets speed multiplier.
- `?hud=1`: Keeps the Heads-Up Display permanently visible.
- `?spout=1`: Hides HUD for clean Spout capture output.

## 16-Beat Seamless Loop Architecture
The visual timing is anchored strictly to a 16-beat seamless loop cycle driven by `loopPhase`, guaranteeing perfect musical looping without phase drift or jumps when parameters change.