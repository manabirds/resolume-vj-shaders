# LaserHarp_2bcd60 - VJ Visual Guide

## Visual Concept & Architecture
LaserHarp_2bcd60 is an ultra-high-end volumetric laser harp simulation designed specifically for trance music VJs using Resolume Arena 7 via Chrome-to-Spout (VJ Browser). Arrayed laser filaments radiate from dual opposing anchor points, intersecting gossamer translucent light sheets that pulse with brisk traveling phase flickers and rhythmic kick envelope modulation.

## Target Layer & Transparency
- **Target Layer**: Layer 3 (Overlay / Additive & Alpha transparent support)
- **Spout Mode / Layer 3**: Activated by appending `?layer=3` to the URL. Uses transparent WebGL rendering (`alpha: true`) against a pitch-black base, allowing seamless additive laser overlays in Resolume.

## VJ Browser & Spout Capture Setup
1. Open the visual in Chrome via VJ Browser with parameters: `?layer=3&spout=1`
2. In Resolume Arena 7, capture the Chrome window/Spout source onto **Layer 3**.
3. Set blend mode to **Additive** or **Screen** for optimal laser bloom over dark underground footage.

## Keyboard Controls
- **1 / 2 / 3**: Switch color palettes (1: Neon Cyan/Emerald, 2: Violet/DeepBlue, 3: Gold/LaserGreen)
- **Space**: Toggle drop overdrive (multiplies simulation speed and intensity temporarily)
- **[ / ]**: Decrease / Increase BPM by 1
- **Shift + [ / Shift + ]** (or `{` / `}`): Decrease / Increase BPM by 10
- **z / Z**: Halve speed multiplier
- **x / X**: Double speed multiplier
- **r / R**: Reset BPM, speed, camera zoom and orbit offsets to defaults
- **Arrow Keys**: Move camera anchor position in X/Y
- **0**: Reset camera orbit and anchor
- **c**: Open external control popup window

## Mouse & Camera Controls
- **Mouse Drag**: Orbit view around the central laser harp structure
- **Mouse Wheel**: Zoom in / out (clamped between 0.5x and 2.5x)

## URL Parameters
- `?layer=3`: Enables transparent background mode for layer blending
- `?bpm=138`: Sets base tempo (default: 138)
- `?speed=1.0`: Sets global speed multiplier
- `?hud=1`: Keeps the VJ status HUD permanently visible
- `?spout=1`: Hides overlay UI for clean Spout capture

## 16-Beat Seamless Loop
The animation strictly synchronizes to a 16-beat cycle at the active BPM, ensuring seamless looping without phase jumps during live performances.