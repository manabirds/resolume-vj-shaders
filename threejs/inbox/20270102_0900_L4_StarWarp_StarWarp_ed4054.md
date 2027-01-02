# StarWarp (ed4054) - VJ Technical & Performance Guide

## Visual Concept & Architecture
StarWarp is an ultra-high-end WebGL starfield warp system built for Trance music event visuals, specifically optimized for Resolume Arena 7 via VJ Browser (Chrome to Spout). 

- **Assigned Concept:** Relativistic Aberration Streaks
- **Coordinate System:** Stereographic Conic
- **Core Algorithm:** Doppler-shifted blackbody line extrusion with dual-layer depth strata separation
- **Composition & Camera:** Wide-angle cockpit drift centered on a calm dark eye with outer-rim barrel elongation
- **Motion Physics:** Logarithmic elastic boost surge transitioning smoothly into inertial coasting decay

## Target Layer & VJ Integration
- **Resolume Layer:** Layer 4 (Main Visual Loop)
- **Transparent Background Mode (?layer=3):** Append `?layer=3` to the URL to enable `WebGLRenderer({ alpha: true })` for overlaying seamlessly on top of lower Resolume layers without a black matte box.

## Keyboard Controls & Live Hotkeys
- **1 / 2 / 3:** Switch color palettes (Tungsten-Sapphire, Violet-Emerald, Gold-DeepBlue)
- **Space:** Toggle Logarithmic boost overdrive (accelerates streak velocity smoothly)
- **[ / ]:** Decrease / Increase BPM by 1
- **Shift + [ / Shift + ]:** Decrease / Increase BPM by 10
- **z / x:** Halve / Double speed multiplier (`speedMul`)
- **r:** Reset BPM, speed, camera zoom, and anchor offsets to defaults
- **0:** Reset camera framing and center anchor

## Mouse & View Navigation
- **Mouse Drag:** Orbit view (Yaw / Pitch offsets around the anchor)
- **Mouse Wheel:** Zoom in / out (Clamped scaling range 0.5x to 2.5x)
- **Arrow Keys:** Translate anchor in X/Y plane

## URL Parameters
- `?bpm=138`: Sets base tempo (default: 138)
- `?speed=1.0`: Sets initial speed scale
- `?layer=3`: Enables transparent alpha background
- `?hud=1`: Keeps status HUD persistently visible
- `?spout=1`: Hides overlay UI elements for clean Spout transmission

## Seamless Loop Structure
The animation follows an exact 16-beat seamless loop cycle (`LOOP_BEATS = 16`), ensuring smooth phase wrapping ideal for continuous VJ clips and automated live show synchronization.