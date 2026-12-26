# AuroraVeil_0c4e9e (オーロラヴェール)

## Visual Concept & Architecture
- **Concept Key**: EtherialAuroraCurtains
- **Target Resolume Layer**: Layer 4 (Main Visual Loop)
- **Coordinate System**: Curved Parametric Mesh
- **Core Algorithm**: Domain Warped Perlin Shading
- **Composition & Camera**: High-Angle Sky Panorama
- **Motion Physics**: Turbulent Fluid Advection
- **Description**: Towering translucent ribbons of green and violet light undulate slowly across a star-dusted night sky, casting soft additive glow across the deep darkness.

## VJ Browser & Spout Setup
- Optimized for Chrome to Spout capture into Resolume Arena 7.
- Use `?layer=3` in the URL query string to activate transparent background mode (`WebGLRenderer({ alpha: true })`) when layering over background loops.

## Keyboard & Mouse Controls
- **1 / 2 / 3**: Switch Palettes (Cyan-Magenta, Emerald-Violet, Gold-DeepBlue).
- **[ / ]**: Decrease / Increase BPM (Hold Shift for +/- 10).
- **z / x**: Halve / Double Speed Multiplier.
- **Space**: Toggle Drop Overdrive (2x speed boost).
- **r**: Reset BPM, speed, camera zoom, and angles.
- **Mouse Drag**: Orbit view (Yaw / Pitch).
- **Mouse Wheel**: Zoom in/out.
- **Arrow Keys**: Move camera anchor point in XY plane.
- **0**: Reset camera anchor/orbit.

## URL Parameters
- `?bpm=138`: Sets base tempo (default: 138).
- `?speed=1.0`: Sets speed multiplier.
- `?layer=3`: Transparent background mode for layer compositing.
- `?hud=1`: Keeps HUD permanently visible.
- `?spout=1`: Spout output mode (hides launcher/UI elements).

## Seamless Loop
- Synchronized to a 16-beat seamless loop cycle (`LOOP_BEATS = 16`). All oscillations and vertex movements wrap perfectly to prevent any abrupt jumps.

## Control Window Integration
- Press `c` or open `threejs/control.html` to launch a dedicated remote control window for live VJ triggering without affecting Spout output.