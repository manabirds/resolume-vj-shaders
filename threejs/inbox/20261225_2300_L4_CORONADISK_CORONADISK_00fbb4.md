# CORONADISK (00fbb4) - VJ Browser / Resolume Integration Guide

## Visual Concept
StellarDipoleCorona core architecture featuring a deep-space dark core sphere (#020308 void) with Eddington limb-darkening rim shaders, surrounded by concentric translucent Fresnel plasma shells and magnetic dipole field arc curves with twin synchrotron cones.

## Target Resolume Layer
Layer 4 (Main Visual Loop)

## VJ Browser & Spout Setup
- Load this asset directly inside Chrome / VJ Browser.
- Append `?layer=3` to enable transparent background rendering when compositing via Spout into Resolume Arena 7.
- Use `?spout=1` to automatically hide UI badges for clean capture output.

## Keyboard & Mouse Controls
- **1 / 2 / 3**: Switch color palettes (Cyan/Cobalt, Violet/Slate, Gold/Amber).
- **Space**: Toggle drop overdrive / speed boost.
- **[ / ]**: Decrease / Increase BPM by 1 (Shift + [ / ] for 10 BPM steps).
- **z / x**: Halve / Double playback speed multiplier.
- **r**: Reset BPM, speed, camera zoom, and rotation offsets.
- **Arrow Keys**: Pan anchor point in XY space.
- **0**: Reset camera and anchor.
- **Mouse Drag**: Orbit view angles.
- **Mouse Wheel**: Zoom in/out.
- **c**: Open popup control window.

## URL Parameters
- `?bpm=138`: Initial tempo reference.
- `?speed=1.0`: Playback speed multiplier.
- `?layer=3`: Transparent alpha rendering for Layer 3/4 compositing.
- `?hud=1`: Force-display the tempo/speed HUD overlay.
- `?spout=1`: Spout output mode (hides HUD and launcher buttons).