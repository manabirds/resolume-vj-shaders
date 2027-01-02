# SmokeLaser_eb392a - VJ Visual Guide

## Visual Concept & Architecture
- **Theme**: スモークレーザー (SmokeLaser / eb392a)
- **Assigned Concept**: VolumetricHazeBeams (Stereographic Volumetric Slice / Volumetric Ray Marching)
- **Composition**: Razor-thin laser vectors slice through drifting horizontal particulate clouds, creating vivid chromatic halos inside a pitch-black studio space.
- **Target Layer**: Resolume Arena 7 - **Layer 4 (Main Visual Loop)**

## VJ Browser & Spout Setup
1. Open the visual inside Chrome via VJ Browser or set up with Chrome To Spout.
2. Use `?layer=3` URL parameter to enable WebGL transparent background mode if stacking above background layers.
3. Use `?spout=1` to automatically hide on-screen HUD elements for clean Spout texture sharing into Resolume Arena 7.

## Keyboard & Mouse Controls
- **1, 2, 3**: Switch live color palettes (Cyan/Magenta, Violet/Emerald, Gold/DeepBlue).
- **[` / `]** (or **{ / }**): Decrease / Increase BPM (-/+ 1 or Shift for 10).
- **z / x**: Halve or Double speed multiplier.
- **Space**: Toggle Drop Overdrive (2.2x speed boost).
- **r**: Reset BPM, speed, and camera position to defaults.
- **Arrow Keys**: Shift anchor offset in XY plane.
- **Mouse Drag**: Orbit camera view around center anchor.
- **Mouse Wheel**: Zoom in/out.
- **0**: Reset camera orbit, zoom, and anchor.

## URL Parameters
- `?bpm=138`: Set initial tempo (default 138).
- `?speed=1.0`: Set initial speed multiplier.
- `?layer=3`: Enable transparent background mode.
- `?hud=1`: Force-display HUD even in Spout mode.
- `?spout=1`: Hide HUD for Spout capture.

## 16-Beat Seamless Loop
The visual cycles perfectly every 16 beats at 138 BPM, ensuring zero phase jumps or visual jarring during long Trance live sets.

## Control Window
Press **'c'** to open the popup control window for remote asset switching, BPM adjustment, and live parameter management away from the primary Spout output feed.