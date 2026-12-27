# Megastructure / a3c440 - Trance VJ Visual Guide

## Visual Concept
Megastructure_a3c440 features an infinite flying corridor composed of colossal obsidian pylons and floating geometric crystal monoliths. Implemented using Three.js `InstancedMesh` matrices and custom Fresnel edge-glow shaders, the system projects a dark-dominant aesthetic with high-contrast neon accents designed specifically for high-energy trance music events.

## Target Layer & VJ Browser Setup
- **Target Resolume Layer:** Layer 4 (Main Visual Loop)
- **VJ Browser (Chrome to Spout):** Open this visual inside VJ Browser and target it via Spout into Resolume Arena 7.
- **Transparent Background Mode:** Add `?layer=3` to the URL parameter to enable transparent WebGL rendering (`alpha: true`) for overlay compositing.

## Keyboard & Mouse Controls
- **1, 2, 3:** Switch color palettes (Cyan/Magenta, Violet/Emerald, Gold/DeepBlue).
- **Space:** Toggle drop overdrive (accelerates motion speed multiplier).
- **[ / ]:** Decrease / Increase BPM by 1.
- **Shift + [ / ] (or { / }):** Decrease / Increase BPM by 10.
- **z / x:** Halve / Double speed multiplier.
- **r:** Reset BPM, speed, and camera transforms to defaults.
- **Mouse Drag:** Orbit view (yaw / pitch offsets).
- **Mouse Wheel:** Zoom in / out.
- **Arrow Keys:** Move camera anchor in XY plane.
- **0:** Reset camera anchor, zoom, and orientation.

## URL Parameters
- `?bpm=138`: Sets initial reference BPM (default: 138).
- `?speed=1.0`: Sets speed multiplier.
- `?layer=3`: Enables transparent background mode.
- `?hud=1`: Keeps the HUD permanently visible.
- `?spout=1`: Hides HUD and launcher elements for clean Spout output.

## Seamless Loop Architecture
The animation is engineered around a strict 16-beat seamless loop synchronized perfectly to 138 BPM. All oscillations, rotations, and spatial recycling operate on a clean `loopPhase` (0.0 to 1.0) ensuring zero abrupt cuts or drift during long VJ sets.

## Control Window Integration
Press **'c'** to open the separate control window for remote asset switching, BPM/speed management, and palette adjustments without cluttering the main Spout output feed.