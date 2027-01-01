# スターワープ (StarWarp / 98b57a) VJ Guide

## Visual Concept & Architecture
StarWarp is an ultra-high-end WebGL visual designed specifically for trance music events and VJ performances. Based on the **DopplerParallaxVectors** dynamic concept and **Radial Stereographic Escape Projection**, it renders high-density starfield streak lines bursting radially outward from a central vanishing point. 

- **Core Algorithm**: Line-Segment Velocity Tail Extrusion combined with Kelvin color temperature shift.
- **Composition**: Zero-Point Forward Thrust Alignment with an escape core accent ring.
- **Motion Physics**: Elastic Boost Impulse with Calm Cruise Decay.

## Target Resolume Layer
- **Layer 4 (Main Visual Loop)**: Ideal for stacking over ambient background loops or driving primary foreground hyperspace motion.
- **Spout & VJ Browser Setup**: Open the visual in Chrome via VJ Browser, append `?layer=3` for transparent alpha blending over Resolume background layers, or use `?spout=1` for clean output capture.

## Keyboard & Mouse Controls
- **1 / 2 / 3**: Switch color palettes (Cyan/Magenta, Sage/Steel-Blue, Gold/DeepBlue).
- **Space**: Toggle Drop Overdrive (Boosts star streak velocity by 2.5x).
- **B**: Toggle Afterimage trails.
- **[ / ]**: Decrease / Increase BPM (-/+ 1 BPM, or -/+ 10 BPM with Shift).
- **x / z**: Double / Halve speed multiplier.
- **r**: Reset BPM, speed, palette, and camera position to defaults.
- **Mouse Drag**: Orbit camera view around the central anchor.
- **Mouse Wheel**: Zoom in and out (0.5x - 2.5x).
- **Arrow Keys / Shift+Arrow Keys**: Shift camera anchor in X, Y, and Z axes.
- **0**: Reset camera anchor and zoom.
- **c**: Open popup control window.

## URL Parameters
- `?bpm=138`: Set initial BPM (default: 138).
- `?speed=1.0`: Set initial speed multiplier.
- `?layer=3`: Enable transparent background mode for Layer 3/4 overlay.
- `?hud=1`: Keep HUD permanently visible.
- `?spout=1`: Spout output mode (hides launcher and automatic HUD unless forced).

## 16-Beat Seamless Loop
The animation strictly follows a 16-beat seamless loop structure at 138 BPM, ensuring perfectly synced periodic oscillations and zero phase drift over extended live performances.