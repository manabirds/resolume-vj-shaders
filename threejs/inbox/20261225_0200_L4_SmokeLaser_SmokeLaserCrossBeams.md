# SmokeLaserCrossBeams - VJ Browser Visual Guide

## Visual Concept & Architecture
SmokeLaserCrossBeams provides a heavy club/rave aesthetic designed for Trance and Techno events. It features volumetric smoke strata drifting slowly through 3D space, pierced by sharp, cross-cutting laser beams with reactive white-hot cores and neon halos.

## Target Resolume Layer
- **Layer 4 (Main Visual Loop)**: Ideal for blending with foreground generative layers or underneath high-speed motion graphics.

## VJ Browser & Spout Capture Setup
- Open the visual in Chrome via VJ Browser or standard browser wrapper.
- Append `?layer=3` to enable transparent background mode for seamless layering in Resolume Arena 7.
- Append `?spout=1` to cleanly hide all on-screen UI elements and headers for clean capture output.

## Controls & Hotkeys
- **1, 2, 3**: Switch color palettes (Cyan/Magenta, Violet/Emerald, Gold/DeepBlue).
- **B**: Toggle Afterimage trail post-processing.
- **Space**: Trigger Drop Overdrive (speeds up multiplier temporarily).
- **[ / ]**: Decrease / Increase BPM (Hold Shift for +/- 10).
- **z / x**: Decrease / Increase Speed Multiplier.
- **r**: Reset BPM, speed, camera, and anchors to defaults.
- **Arrow Keys**: Move camera anchor in X/Y plane (Hold Shift for Z axis).
- **0**: Reset camera position and anchor.
- **Mouse Drag**: Orbit view around anchor point.
- **Mouse Wheel**: Zoom in/out.
- **c**: Open the external Control Window.

## URL Parameters
- `?bpm=138`: Set initial BPM (default: 138).
- `?speed=1.0`: Set initial speed multiplier.
- `?layer=3`: Enable transparent canvas background.
- `?hud=1`: Keep HUD persistently visible.
- `?spout=1`: Hide HUD and launcher elements completely.

## 16-Beat Seamless Loop
The visual cycle is structurally locked to a 16-beat loop at the 138 BPM reference. All rotational paths and shader phase parameters reset cleanly at loop boundary, making it perfect for looping VJ clips.