# CircuitBoard_de00d9 - Trance VJ Visual Guide

## Visual Concept
サーキットボード (CircuitBoard / de00d9) is an ultra-high-end WebGL visual designed specifically for Layer 3 (Overlay / Additive & Alpha transparent support) in Resolume Arena 7 via VJ Browser (Chrome to Spout).

- **Core Aesthetic**: Clean orthogonal 2D grid with right-angle trace routing, dark aesthetic borders, and pulsing data packets traveling along electronic pathways.
- **Composition**: Border framing leaving the center readable, featuring central processor chip outlines and dynamic data node instances.

## Target Resolume Layer
- **Layer 3**: Additive / Screen / Alpha Transparent mode.
- **Background**: Pure black (#000000) for seamless layering over background loops.

## VJ Browser / Spout Setup
1. Run the asset inside VJ Browser or Chrome with `?layer=3&spout=1` parameter.
2. Capture the window in Resolume Arena 7 via Spout source.
3. Set blend mode in Resolume to **Additive** or **Screen** for optimal luminous overlay output.

## Keyboard & Mouse Controls
- **'1', '2', '3'**: Switch color palettes (Cyan/Magenta, Violet/Emerald, Gold/DeepBlue).
- **Space**: Toggle overdrive / boost multiplier (1.0x <-> 2.0x).
- **'[' / ']'**: Decrease / Increase BPM (-/+ 1 BPM).
- **Shift + '[' / ']'**: Decrease / Increase BPM (-/+ 10 BPM).
- **'x' / 'z'**: Double / Halve speed multiplier.
- **'r'**: Reset BPM, speed, camera rotation, and zoom to default.
- **'c'**: Open separate popup control window for live performance management.
- **Mouse Drag**: Orbit view (yaw/pitch).
- **Mouse Wheel**: Zoom in/out.
- **Arrow Keys / '0'**: Adjust anchor position and reset camera framing.

## URL Parameters
- `?bpm=138`: Initial BPM setting (default: 138).
- `?speed=1.0`: Speed multiplier.
- `?layer=3`: Enable alpha transparency for Layer 3.
- `?hud=1`: Keep HUD permanently visible.
- `?spout=1`: Spout output mode (hides HUD and launcher buttons).