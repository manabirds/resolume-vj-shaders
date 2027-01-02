# SmokeLaser_121f3e - VJ Visual Guide

## Visual Concept & Architecture
- **Theme:** スモークレーザー (SmokeLaser / 121f3e)
- **Assigned Concept:** StackedSmokeLaserPlanes (Orthographic Stacked Layer Grid with Layered Volumetric Alpha Intersecting Planes)
- **Description:** Ultra-thin white-hot laser beams slice horizontally through slow-drifting translucent smoke layers across a pitch-black abyss.

## Target Resolume Layer
- **Layer 4 (Main Visual Loop):** Designed to composite cleanly over background loops with high-contrast neon accents against absolute dark backgrounds.

## VJ Browser (Chrome To Spout) Setup
- Open Chrome with the VJ Browser extension or capture URL.
- Append `?layer=3` to enable transparent background mode if stacking over lower Resolume layers (`?layer=3`).
- Append `?spout=1` to completely suppress HUD elements for clean Spout transmission.
- Press `'c'` to open the popup control window for remote parameter adjustments.

## Keyboard & Mouse Controls
- **'1', '2', '3':** Switch Color Palettes (Cyan/Magenta, Violet/Emerald, Gold/DeepBlue)
- **'[' / ']':** Decrease / Increase BPM (-1 / +1)
- **Shift + '[' / ']':** Decrease / Increase BPM (-10 / +10)
- **'z' / 'x':** Halve / Double Speed Multiplier
- **'Space':** Toggle Overdrive Boost (Hold/Press)
- **'r':** Reset BPM, speed, camera zoom/yaw/pitch
- **Mouse Drag:** Orbit camera view
- **Mouse Wheel:** Zoom in / out
- **Arrow Keys:** Translate anchor position in X/Y
- **'0':** Reset camera anchor and zoom

## URL Parameters
- `?bpm=138` (default: 138)
- `?speed=1` (default: 1.0)
- `?layer=3` (enables WebGL alpha background)
- `?hud=1` (forces HUD to stay visible)
- `?spout=1` (hides all launcher/HUD UI elements)

## Seamless Loop
- Synchronized perfectly to a 16-beat loop duration at the reference 138 BPM, returning cleanly to its initial state without phase jitter.