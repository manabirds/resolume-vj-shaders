# LaserFan_68f9d9 - VJ Visual Guide

## Visual Concept & Architecture
LaserFan_68f9d9 is an ultra-high-end WebGL visual asset built exclusively for Trance music live events and VJ performances. Designed specifically for **Resolume Arena 7 Layer 3 (Overlay / Additive Blend Mode)**, this asset projects a mesmerizing, razor-thin array of laser beams sweeping rhythmically from a clean focal emitter point through a volumetric haze.

## Resolume Arena 7 & VJ Browser Integration
1. Open VJ Browser (Chrome to Spout) and point it to the local or hosted URL with `?layer=3` enabled.
2. In Resolume Arena 7, capture the Spout stream on **Layer 3**.
3. Set the blend mode to **Additive** or **Screen** with alpha transparency support for seamless integration over background loops.

## URL Parameters
- `?layer=3`: Enables transparent WebGL canvas background for Layer 3 composition.
- `?bpm=138`: Sets the reference tempo (default: 138).
- `?speed=1.0`: Sets the internal speed multiplier.
- `?hud=1`: Keeps the status HUD permanently visible.
- `?spout=1`: Hides all built-in UI elements for clean Spout capture.

## Keyboard & Mouse Controls
- **1 / 2 / 3**: Switch between distinct color palettes (Cyan/Magenta, Violet/Emerald, Gold/Deep Blue).
- **Space**: Toggle drop overdrive mode (doubles motion speed and intensity instantly).
- **[ / ]**: Decrease / Increase BPM by 1.
- **Shift + [ / Shift + ]**: Decrease / Increase BPM by 10.
- **x / z**: Multiply / Divide playback speed.
- **r**: Reset all parameters, camera angles, and offsets to defaults.
- **Mouse Drag**: Orbit camera around the central emitter.
- **Mouse Wheel**: Zoom in and out smoothly.
- **c**: Open the popup control window for remote parameter management.