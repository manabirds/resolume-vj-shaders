# キネティック・オーブマトリクス (ORBMATRIX_24ee26)

## Visual Concept / ビジュアルコンセプト
Metallic orbs suspended on ultra-thin vertical filaments ripple in synchronized traveling waves above a pitch-black void. Designed specifically for Trance music VJ performances, featuring a clean center framing gap for DJ logos and high-performance InstancedMesh architecture.

## Target Resolume Layer
- **Layer 3 (Overlay / Additive & Alpha Transparent Support)**
- Background is fully transparent (`alpha: true`), allowing seamless blending over background visuals or live camera feeds in Resolume Arena 7.

## VJ Browser / Spout Setup
1. Open the visual in Chrome (or VJ Browser).
2. Append `?layer=3&spout=1` to hide UI elements and enable transparent background mode.
3. Capture the window via Spout in Resolume Arena 7 and route it to Layer 3 with Additive or Alpha blending.

## Keyboard & Mouse Controls
- **1 / 2 / 3**: Switch color palettes (Cyan/Magenta, Violet/Emerald, Gold/DeepBlue).
- **Space**: Toggle drop overdrive / speed boost multiplier.
- **[ / ]**: Decrease / Increase BPM by 1.
- **Shift + [ / Shift + ]**: Decrease / Increase BPM by 10.
- **z / x**: Halve / Double motion speed multiplier.
- **r**: Reset camera, BPM, and speed defaults.
- **b**: Toggle afterimage / trail effect state.
- **Mouse Drag**: Orbit camera around the matrix.
- **Mouse Wheel**: Zoom in/out.
- **c**: Open popup control window.

## URL Parameters
- `?bpm=138`: Set initial tempo (default: 138).
- `?speed=1`: Set speed multiplier.
- `?layer=3`: Enable transparent background mode.
- `?hud=1`: Force HUD visibility.
- `?spout=1`: Spout capture mode (hides launcher and HUD).

## Seamless Loop
Animations are fully synchronized to a 16-beat seamless loop cycle based on the active BPM, ensuring smooth continuous performance without jumps or pops.