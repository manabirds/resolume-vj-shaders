# MegastructureCrystalMonoliths - Trance VJ Visuals Guide

## Visual Concept
MegastructureCrystalMonoliths is an ultra-high-end WebGL visual designed specifically for Layer 4 (Main Visual Loop) in Resolume Arena 7 via VJ Browser (Chrome To Spout). It portrays an infinite sacred geometry corridor flanked by massive floating crystal monoliths and intricate megalithic pillars.

The aesthetic strictly adheres to dark-dominant HDR contrast rules: surfaces remain near-black with sharp, neon-edged fresnel glow reflecting dynamic color palettes, ensuring it never blooms out or washes the screen in white.

## Target Layer & Resolume Integration
- **Target Layer**: Layer 4 (Main Visual Loop)
- **Spout Integration**: Use VJ Browser in Chrome pointing to this URL with `?spout=1` or `?layer=3` to enable alpha transparency mode for seamless composition over lower layers in Resolume.

## Keyboard Controls
- **1 / 2 / 3**: Switch color palettes (Cyan/Magenta, Violet/Emerald, Gold/DeepBlue)
- **B**: Toggle Afterimage motion trails
- **Space**: Toggle Drop Overdrive (2.5x speed boost)
- **[ / ]**: Decrease / Increase BPM by 1
- **Shift + [ / Shift + ]** (or `{` / `}`): Decrease / Increase BPM by 10
- **z / x**: Halve / Double speed multiplier
- **r**: Reset BPM, speed, camera, and offsets
- **0**: Reset camera anchor and zoom
- **Arrow Keys**: Move camera anchor in X/Y plane (Shift + Up/Down for Z axis)

## Mouse Controls
- **Click & Drag**: Orbit / rotate view yaw and pitch
- **Mouse Wheel**: Zoom in and out (clamped between 0.5x and 2.5x)

## URL Parameters
- `?bpm=138`: Set initial BPM (default: 138)
- `?speed=1`: Set speed multiplier (default: 1)
- `?layer=3`: Enable transparent background (alpha: true)
- `?hud=1`: Keep HUD permanently visible
- `?spout=1`: Hide HUD and launcher UI for clean Spout capture

## 16-Beat Seamless Loop
The visual is synchronized to a precise 16-beat cycle (`LOOP_BEATS = 16`). All motion, crystal positioning, particle recycling, and shader phases seamlessly wrap around every 16 beats, making it perfect for looping VJ clips in Resolume.

## Popup Control Window
Press **'c'** in the visual window to open the dedicated control popup window for remote VJ triggering, asset switching, and live parameter tweaking without touching the main output.