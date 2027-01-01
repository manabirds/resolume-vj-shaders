# DataStreamTunnel_cfe7b6 (DashFlowConduit)

## Visual Concept
A dense cylindrical passage of countless short glowing data dashes streams toward a stationary camera position along guide lines. Designed specifically as Layer 4 (Main Visual Loop) for Trance music events in Resolume Arena via VJ Browser Spout.

## Target Layer & VJ Integration
- **Resolume Target:** Layer 4 (Main Visual Loop).
- **Spout Capture:** Use VJ Browser in Chrome with the URL parameter `?spout=1` (hides HUD/launcher automatically) to capture and route directly into Resolume Arena via Spout.
- **Transparent Background Mode:** Add `?layer=3` to enable an `alpha: true` WebGLRenderer context for compositing over lower layers.

## Keyboard & Mouse Controls
- **'1', '2', '3':** Cycle color palettes (Cyan/Magenta, Violet/Emerald, Gold/DeepBlue).
- **'B':** Toggle Afterimage motion trails.
- **'Space':** Toggle drop overdrive speed burst (1.0x <-> 2.5x).
- **'[' / ']':** Decrease / Increase BPM by 1 (range 60-200).
- **Shift + '[' / ']':** Decrease / Increase BPM by 10.
- **'z' / 'x':** Halve / Double speed multiplier (0.125x - 8.0x).
- **'r':** Reset BPM, speed, zoom, and camera anchors to defaults.
- **Mouse Drag:** Orbit camera view (Yaw / Pitch).
- **Mouse Wheel:** Zoom in / out (0.5x - 2.5x).
- **Arrow Keys:** Move anchor point in X/Y axes.
- **'0':** Reset camera anchor and zoom.

## URL Parameters
- `?bpm=138`: Set starting tempo.
- `?speed=1.0`: Set initial speed multiplier.
- `?layer=3`: Transparent background mode.
- `?hud=1`: Keep HUD permanently visible.
- `?spout=1`: Spout output mode (hides UI/HUD).

## Seamless Loop Architecture
Built on a strict 16-beat cycle calculated from the live BPM reference, ensuring seamless mathematical wrapping of particle streams, time uniforms, and spatial oscillators without phase popping.