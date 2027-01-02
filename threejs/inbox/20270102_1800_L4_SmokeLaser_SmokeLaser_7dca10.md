# SmokeLaser_7dca10 - Visual Guide & Documentation

## Visual Concept: VolumetricHazeSlicer
Thin white-hot laser chords slice straight through drifting translucent haze sheets, illuminating microscopic scattering particles inside deep black gaps. Designed specifically as Layer 4 (Main Visual Loop) for Trance music event VJing.

## Resolume Arena 7 & VJ Browser Setup
- **Target Layer:** Layer 4 (Main Visual Loop)
- **Spout Output Capture:** Open the browser source in VJ Browser (Chrome to Spout) pointing to the local HTML file.
- **Transparent Background Mode:** Add `?layer=3` to the URL (e.g., `http://localhost:8080/index.html?layer=3`) to render with an alpha transparent background for effortless compositing over lower layers in Resolume.

## URL Parameters
- `?bpm=138` : Set base tempo (default: 138)
- `?speed=1.0` : Set global motion speed multiplier
- `?layer=3` : Enable transparent WebGL background mode
- `?hud=1` : Keep the on-screen HUD permanently visible
- `?spout=1` : Hide HUD completely for clean Spout capture

## Keyboard & Mouse Controls
- **1, 2, 3:** Switch color palettes (Cyan/Magenta, Violet/Emerald, Gold/DeepBlue)
- **B:** Toggle Afterimage motion trails
- **Space (Hold):** Trigger drop overdrive (amplifies speed and kick intensity)
- **[ / ]:** Decrease / Increase BPM by 1 (Shift + [ / ] by 10)
- **z / x:** Halve / Double global motion speed
- **r:** Reset BPM, speed, and camera offsets to default
- **Mouse Drag:** Orbit camera view (yaw/pitch)
- **Mouse Wheel:** Zoom in/out
- **Arrow Keys:** Move camera anchor (Shift + Up/Down for Z-axis)
- **0:** Reset camera position and anchor

## 16-Beat Seamless Loop
The visual unfolds on a mathematically precise 16-beat cycle matching 138 BPM, ensuring seamless, glitch-free looping perfect for live electronic music performances.