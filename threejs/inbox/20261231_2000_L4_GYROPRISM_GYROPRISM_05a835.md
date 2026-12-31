# GYROPRISM_05a835 (ジャイロ・プリズムトラス)

## Visual Concept
Interlocking beveled triangular trusses endlessly counter-rotate against each other down an infinite obsidian corridor, dissolving cleanly into distant exponential fog. Built specifically for Trance music event visuals using Three.js and custom GLSL shaders.

## Target Layer & VJ Setup
- **Target Resolume Layer**: Layer 4 (Main Visual Loop)
- **VJ Browser Spout Capture Setup**: Open the asset in Chrome and use 'Chrome To Spout' or transparent layer configuration (`?layer=3`) for direct compositing inside Resolume Arena 7.

## URL Parameters
- `?bpm=138`: Set reference tempo (default: 138)
- `?speed=1.0`: Playback speed scale multiplier
- `?layer=3`: Enable alpha transparent background mode for web overlay integration
- `?hud=1`: Permanently display the settings heads-up display
- `?spout=1`: Hide HUD completely for clean external texture capture output

## Keyboard Controls
- `1` - `3`: Switch between custom dynamic color palettes (Cyan/Magenta, Emerald/Violet, Gold/Crimson)
- `[` / `]`: Decrease / Increase BPM by 1 (Shift + `[` / `]` for +/- 10)
- `x` / `z`: Double / Halve playback speed multiplier
- `Space`: Toggle drop overdrive boost mode (2.5x speed surge)
- `r`: Reset tempo, speed, camera zoom, and position offsets to defaults
- `Arrow Keys`: Move camera anchor point in X/Y plane (Shift + Up/Down for Z-axis offset)
- `0`: Reset camera orbit, zoom, and anchor position

## Mouse Controls
- **Left Click + Drag**: Orbit view (yaw/pitch adjustments around anchor)
- **Mouse Wheel**: Smooth zoom in/out (clamped between 0.5x and 2.5x)

## Architecture Details
- **16-Beat Seamless Loop**: Synchronized time loops seamlessly every 16 beats.
- **InstancedMesh Frame Recycling**: Renders 56 recursive frames along the -Z axis with alternating counter-rotation.
- **Control Window Integration**: Supports remote control commands via BroadcastChannel and standard runtime handlers.