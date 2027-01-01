# WaveGrid - 6372bd VJ Guide

## Visual Concept
A sparse monochromatic planar grid tilts diagonally away from a low-slung lens, lifting razor-thin white geometric ridges while absolute darkness blankets the plunging spatial hollows. Built specifically for Trance music mainstage performances.

## Target Layer
- **Resolume Arena Layer 4 (Main Visual Loop)**
- Designed for heavy additive blending, dark dominant aesthetics, and sharp glowing neon wave ridges.

## VJ Browser & Spout Setup
- Open the visual via Chrome pointing to `http://localhost:port/...`
- Use **VJ Browser (Chrome to Spout)** to capture the window and route it directly into Resolume Arena as a live texture source.
- Append `?layer=3` to the URL if transparent background mode is required for layering over background loops.

## Keyboard & Mouse Controls
- **1, 2, 3**: Switch between color palettes (Cyan/Magenta, Violet/Emerald, Gold/DeepBlue)
- **[ / ]**: Decrease / Increase BPM (-/+ 1 BPM, Shift+[ / Shift+] for +/- 10 BPM)
- **z / x**: Halve / Double playback speed multiplier
- **Space**: Toggle overdrive boost (2x speed burst)
- **r**: Reset BPM, speed, and camera orientation to default
- **Mouse Drag**: Orbit / rotate camera angle around the central anchor
- **Mouse Wheel**: Zoom in / out
- **c**: Open popup control window

## URL Parameters
- `?bpm=138`: Set starting reference tempo
- `?speed=1.0`: Set initial speed multiplier
- `?layer=3`: Enable alpha transparency for VJ layering
- `?hud=1`: Permanently display the on-screen HUD
- `?spout=1`: Hide HUD for clean Spout capture mode

## Seamless Loop Architecture
Engineered around a strict 16-beat loop phase calculation, ensuring uninterrupted synchronization with master BPM clocks and perfect seamless looping across transitions.