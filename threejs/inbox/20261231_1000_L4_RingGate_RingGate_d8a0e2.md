# RingGate (VoidPortalTorus)

## Visual Concept & Architecture
RingGate is an ultra-high-end VJ visual tailored for Layer 4 (Main Visual Loop) in Resolume Arena 7. Featuring concentric glowing bevel rings structured around a deep log-polar vanishing corridor, it emits an obsidian throat aesthetic with amber/cyan plasma ribbons spiraling helically toward a pitch-black event horizon.

## Target Layer & VJ Browser Integration
- **Target Resolume Layer:** Layer 4 (Main Visual Loop)
- **Spout Capture:** Use Chrome to Spout / VJ Browser pointing to this URL.
- **Transparent Background Mode (?layer=3):** Append `?layer=3` to the URL to enable `WebGLRenderer({ alpha: true })` for transparent compositing over lower layers.

## Controls & Keyboard Hotkeys
- **'1', '2', '3':** Switch Color Palettes (Cyan/Magenta, Violet/Emerald, Gold/DeepBlue).
- **'B':** Toggle High-Contrast Visual Trailing Mode.
- **'Space':** Toggle Boost / Overdrive (accelerates particle advection & ring pulsation).
- **'[' / ']':** Decrease / Increase BPM (-1 / +1).
- **Shift + '[' / ']':** Decrease / Increase BPM (-10 / +10).
- **'z' / 'x':** Halve / Double Speed Multiplier (0.125x to 8.0x).
- **'r':** Reset BPM, speed, camera zoom, and anchor offsets to default.
- **Mouse Drag:** Orbit camera yaw and pitch around the focus anchor.
- **Mouse Wheel:** Zoom in/out (clamped between 0.5x and 2.5x).
- **Arrow Keys:** Translate anchor position in X/Y plane (Shift + Up/Down for Z axis).
- **'0':** Reset camera framing and anchor position.

## URL Parameters
- `?bpm=138`: Set starting tempo.
- `?speed=1.0`: Set starting speed multiplier.
- `?layer=3`: Enable transparent background mode.
- `?hud=1`: Keep the BPM/speed HUD permanently visible.
- `?spout=1`: Suppress HUD and browser UI for clean Spout capture.

## Seamless Loop
The animation runs on a locked 16-beat cycle (`LOOP_BEATS = 16`), perfectly looping back to its exact starting state to eliminate any phase jumps during live VJ performances.

## Popup Control Window
Press **'c'** to open the external control popup (or open `threejs/control.html`) to remotely manage BPM, speed, palettes, and camera settings without overlaying UI elements on the Spout output feed.