# Megastructure_ff013e - Sacred Megastructure Corridor

## Visual Concept
A massive monolithic sacred corridor designed for Layer 4 (Main Visual Loop) in Resolume Arena 7. Features infinite flying perspective through monumental monolithic pillars, sacred geometry glowing arches, and floating crystal monoliths with exponential depth fog and custom fresnel edge glow.

## Target Layer & VJ Setup
- **Target Layer:** Layer 4 (Main Visual Loop).
- **Resolume Arena 7 & Chrome To Spout:** Open this asset in Chrome, use the VJ Browser (Chrome to Spout) extension to capture the canvas stream directly into Resolume.
- **Transparent Background Mode (?layer=3):** Append `?layer=3` to the URL to initialize the renderer with alpha transparency, allowing seamless compositing over lower layers in Resolume.

## Keyboard & Mouse Controls
- **1, 2, 3:** Switch color palettes (Crimson Neon, Violet Emerald, Gold DeepBlue).
- **Space:** Toggle drop overdrive / speed boost multiplier (2.5x).
- **[ / ]:** Decrease / increase BPM by 1 (supports Shift+[`{`] / Shift+[`}`] for +/- 10 BPM).
- **z / Z:** Halve speed multiplier.
- **x / X:** Double speed multiplier.
- **r / R:** Reset BPM, speed multiplier, and camera offsets to defaults.
- **Mouse Drag:** Orbit camera view (yaw/pitch offsets).
- **Mouse Wheel:** Zoom in/out.
- **0:** Reset anchor and camera framing.

## URL Parameters
- `?bpm=138`: Set initial tempo (default 138).
- `?speed=1.0`: Set initial speed multiplier.
- `?layer=3`: Enable transparent canvas background.
- `?hud=1`: Force HUD permanently visible.
- `?spout=1`: Spout output mode (hides launcher and HUD automatically).

## Seamless 16-Beat Loop Architecture
All motion, rotations, and instance recycling cycle perfectly every 16 beats (`LOOP_BEATS = 16`), ensuring flawless synchronization for live Trance VJ performances.

## Control Window Integration
Press **'c'** in the main browser window or open `threejs/control.html` to launch the external control panel. The control panel connects via BroadcastChannel to manage presets, speed, BPM, and palettes without appearing in the Spout capture stream.