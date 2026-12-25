# LaserGrid_314b9f - VJ Visual Guide

## Visual Concept
LaserGrid_314b9f is an ultra-high-end WebGL 3D visual built for Trance music events and VJ performances. It features a symmetrical floor-ceiling vault constructed from orthogonal perspective laser grids. Crimson vector lines converge sharply toward a central vanishing axis, punctuated by bright white-hot intersections over a glossy dark reflective void.

## Target Layer & Resolume Integration
- **Target Layer:** Layer 3 (Overlay / Additive & Alpha transparent support)
- **VJ Browser Setup:** Open the asset URL with `?layer=3` inside VJ Browser (Chrome to Spout) to enable true transparent background blending directly into Resolume Arena 7.

## Keyboard & Mouse Controls
- **1, 2, 3:** Switch color palettes (Crimson Matrix, Cyber Violet, Gold Horizon)
- **B:** Toggle afterimage / trail processing (if enabled)
- **Space:** Toggle drop overdrive (speed & intensity multiplier)
- **[ / ]:** Decrease / Increase BPM (-/+ 1)
- **Shift + [ / ]:** Decrease / Increase BPM in steps of 10
- **z / Z:** Halve speed multiplier
- **x / X:** Double speed multiplier
- **r / R:** Reset all parameters and camera positions to default
- **Mouse Drag:** Smoothly orbit camera yaw and pitch
- **Mouse Wheel:** Zoom in and out
- **0:** Reset camera and anchor offsets

## URL Parameters
- `?layer=3`: Enables transparent WebGL canvas rendering for Layer 3 composition.
- `?bpm=138`: Sets initial base tempo (default: 138).
- `?speed=1.0`: Sets initial motion speed multiplier.
- `?hud=1`: Forces HUD text to remain permanently visible.
- `?spout=1`: Hides overlay UI elements for clean Spout capture mode.

## 16-Beat Seamless Loop
All animations, grid scrolling, particle regeneration, and shader timing loop perfectly every 16 beats, ensuring continuous, seamless transitions during live sets.

## Popup Control Window
Press **'c'** in the visual window to open the external control popup panel, allowing full remote manipulation of BPM, speed, palettes, and camera without cluttering your Spout output.