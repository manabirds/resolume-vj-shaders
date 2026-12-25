# SmokeLaser_70c989

## Visual Concept & Architecture
"SmokeLaser_70c989" is an ultra-high-end WebGL visual designed specifically for Layer 4 (Main Visual Loop) in Resolume Arena 7 via VJ Browser (Chrome to Spout). Razor-sharp white-hot light beams cut diagonally through stratified layers of volumetric drifting smoke, producing chromatic prismatic halos suspended in absolute obsidian darkness.

## Target Layer & VJ Setup
- **Target Resolume Layer**: Layer 4 (Main Visual Loop)
- **Spout Capture**: Use VJ Browser pointing to this asset URL.
- **Transparent Background Mode**: Append `?layer=3` to enable alpha transparency for multi-layer compositing in Resolume.

## Keyboard & Mouse Controls
- **1 / 2 / 3**: Switch color palettes (Cyan/Emerald, Violet/Emerald, Gold/DeepBlue)
- **Space**: Toggle drop overdrive / speed boost
- **[ / ]**: Decrease / Increase BPM (Hold Shift / `{` / `}` for +/- 10 BPM steps)
- **x / z**: Double / Halve speed multiplier
- **r**: Reset BPM, speed multiplier, and camera position
- **Mouse Drag**: Orbit camera yaw and pitch
- **Mouse Wheel**: Zoom in/out
- **Arrow Keys**: Translate anchor point in XY space
- **0**: Reset camera anchor and zoom

## URL Parameters
- `?bpm=138`: Set initial BPM
- `?speed=1.0`: Set initial speed multiplier
- `?layer=3`: Enable alpha transparent background
- `?hud=1`: Keep HUD always visible
- `?spout=1`: Hide HUD and launcher elements for clean Spout output

## 16-Beat Seamless Loop
The visual cycle operates precisely on a 16-beat loop synchronized to the designated BPM, guaranteeing seamless looping and zero phase jumping during live VJ performances.

## Popup Control Window
Press `c` within the visual window or open `threejs/control.html` to access a dedicated remote control popup window for live triggering, palette swapping, and parameter adjustments without interfering with the clean Spout video feed.