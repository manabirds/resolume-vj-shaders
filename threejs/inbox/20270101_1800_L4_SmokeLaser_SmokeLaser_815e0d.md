# SmokeLaser_815e0d (VolumetricHazeSlicer)

## Visual Concept
Ultra-thin laser focal blades cut through drifting horizontal smoke sheets, illuminating prismatic scattering halos suspended in absolute darkness. Designed exclusively for Layer 4 (Main Visual Loop) in Resolume Arena 7 via VJ Browser Spout capture.

## Target Layer
- **Layer 4**: Main Visual Loop (Additive blending over deep shadows).

## VJ Browser & Spout Capture Setup
- Open in Chrome via VJ Browser with `?layer=3` parameter for clean transparent background overlaying downstream layers.
- Use `?spout=1` to hide all HUD overlays during live output.

## Keyboard & Mouse Controls
- **'1', '2', '3'**: Cycle color palettes (Cyan/Magenta, Violet/Emerald, Gold/DeepBlue).
- **Space**: Toggle boost / overdrive mode.
- **'[' / ']'**: Decrease / Increase BPM by 1.
- **Shift + '[' / ']'**: Decrease / Increase BPM by 10.
- **'z' / 'x'**: Halve / Double speed multiplier.
- **'r'**: Reset BPM, speed, and camera transforms.
- **Mouse Drag**: Orbit camera view around center anchor.
- **Mouse Wheel**: Zoom in/out.

## URL Parameters
- `?bpm=138`: Set initial tempo.
- `?speed=1`: Set initial speed multiplier.
- `?layer=3`: Transparent background mode for alpha layering.
- `?hud=1`: Force-display the runtime HUD.
- `?spout=1`: Hide HUD and launcher buttons for Spout output.

## Seamless Loop
- Fully synchronized 16-beat loop architecture ensuring zero phase jumps or visual stutters across transitions.

## Control Window
- Press `c` or open `threejs/control.html` in a popup window for remote palette, BPM, and speed control.