# LaserGrid_6b0078 (Orthogonal Cubic Plinth Grid)

## Visual Concept
An isometric stepped matrix of glowing cubic plinths marching along a skewed orthogonal ground plane, transmitting bright cascading logic pulses across intersecting vertical copper-tinted wiring channels. Built specifically for Trance music visuals with dark-dominant aesthetics, precise phosphor edge glows, and white-hot intersections.

## Target Layer & VJ Integration
- **Target Resolume Layer:** Layer 3 (Overlay / Additive & Alpha transparent support).
- **Spout Capture Setup:** Load the URL with `?layer=3&spout=1` in VJ Browser (Chrome to Spout) to output directly into Resolume Arena 7 with transparent background blending.

## URL Parameters
- `?layer=3`: Enables transparent WebGL background mode.
- `?bpm=138`: Sets initial reference tempo (default: 138).
- `?speed=1.0`: Sets motion speed multiplier.
- `?hud=1`: Keeps the status HUD permanently visible.
- `?spout=1`: Hides overlay UI elements for clean Spout capture.

## Keyboard Controls
- **1, 2, 3**: Switch between color palettes (Cyan/Magenta, Violet/Emerald, Gold/DeepBlue).
- **[ / ]**: Decrease / Increase BPM by 1 (Shift + [ / ] for +/- 10).
- **z / x**: Halve / Double motion speed multiplier.
- **Space**: Toggle drop overdrive (2.5x speed boost).
- **r**: Reset BPM, speed, camera zoom, and orbit orientation to defaults.

## Mouse & Camera Controls
- **Click & Drag**: Orbit camera view around anchor point.
- **Mouse Wheel**: Zoom in/out (distance scale clamp 0.5x to 2.5x).
- **Control Window**: Press 'c' or open `threejs/control.html` to manage parameters externally.