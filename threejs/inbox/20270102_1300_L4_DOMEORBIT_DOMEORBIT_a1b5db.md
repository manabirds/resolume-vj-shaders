# DOMEORBIT (ジオデシック・LEDドーム) - Guide

## Visual Concept
A colossal faceted obsidian hemisphere dome pulses with hidden internal LED light shafts radiating through precise beveled mirror joints. Designed specifically as Layer 4 (Main Visual Loop) for Trance music events in Resolume Arena 7 via VJ Browser (Chrome to Spout).

## Target Layer
- **Layer 4**: Main Visual Loop

## VJ Browser & Spout Setup
- Open the visual in Chrome or VJ Browser.
- Append `?layer=3` to enable transparent background mode if stacking over background layers.
- Use Chrome to Spout capture to stream directly into Resolume Arena 7 Layer 4.
- Append `?spout=1` to cleanly hide all HUD elements for clean output.

## Keyboard Controls
- **1 / 2 / 3**: Switch active color palettes (Cyan/Gold/Violet, Violet/Emerald, Gold/DeepBlue).
- **[ / ]**: Decrease / Increase BPM (-/+ 1, Shift for +/- 10).
- **x / z**: Multiply / Divide speed multiplier.
- **Space**: Toggle drop overdrive / boost mode (2x speed intensity).
- **r**: Reset BPM, speed, camera orientation, and offsets to defaults.

## Mouse & Camera Controls
- **Click & Drag**: Orbit view azimuth and pitch around the core anchor.
- **Mouse Wheel**: Zoom in/out smoothly.

## URL Parameters
- `?bpm=138`: Set initial BPM.
- `?speed=1.0`: Set initial speed multiplier.
- `?layer=3`: Enable transparent background mode for layering.
- `?hud=1`: Keep HUD persistently visible.
- `?spout=1`: Hide HUD and launcher elements for Spout output.

## 16-Beat Seamless Loop
The core animation sequence executes a mathematically exact 16-beat loop synchronized to the reference 138 BPM, ensuring seamless VJ mixing and looping without phase jumps.

## Control Window Integration
Press `c` or open `threejs/control.html` in a secondary window to remote control asset switching, BPM, speed, and palette configurations without cluttering the main Spout output feed.