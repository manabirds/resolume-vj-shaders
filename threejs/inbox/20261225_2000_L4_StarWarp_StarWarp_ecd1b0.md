# StarWarp (StarWarp_ecd1b0) - VJ Guide

## Visual Concept
StarWarp is an ultra-high-end WebGL visual designed specifically for Layer 4 (Main Visual Loop) in Resolume Arena 7 via VJ Browser (Chrome to Spout). Brilliant star needles stretch outward from a dead-center focal point into dynamic light streaks that elongate dramatically during high-speed surges and beat kicks, maintaining deep pitch-black space aesthetics with vibrant gold and amber temperature modulation (#ecd1b0).

## Target Resolume Layer
- **Layer 4: Main Visual Loop**
- **Blend Mode:** Additive or Screen
- **Opacity:** 100%

## VJ Browser & Spout Setup
1. Open the visual in Chrome or VJ Browser.
2. Append `?layer=3` to enable transparent canvas mode if layering over background footage, or run standalone.
3. Use Chrome to Spout capture to stream the canvas directly into Resolume Arena 7 as an external video source.

## Keyboard & Mouse Controls
- **[ / ]**: Decrease / Increase BPM (-1 / +1)
- **Shift + [ / Shift + ]**: Decrease / Increase BPM (-10 / +10)
- **z / x**: Halve / Double speed multiplier
- **Space (Hold/Toggle)**: Drop overdrive boost (2.5x speed surge & intensity boost)
- **1, 2, 3**: Switch color palettes (0: Gold/Amber, 1: Cyan/Magenta, 2: Violet/Emerald)
- **b**: Toggle motion trails / afterimage
- **r**: Reset BPM, speed, camera, and rotation
- **Mouse Drag**: Orbit camera view around center anchor
- **Mouse Wheel**: Zoom in / out
- **c**: Open popup control window

## URL Parameters
- `?bpm=138`: Set starting tempo (default: 138)
- `?speed=1`: Set initial speed multiplier
- `?layer=3`: Enable transparent background mode
- `?hud=1`: Keep VJ control HUD permanently visible
- `?spout=1`: Hide HUD for clean Spout output

## Seamless Loop Architecture
Engineered around a strict 16-beat seamless loop synchronized to 138 BPM. All rotation cycles, particle trajectories, and shader time variables wrap cleanly with zero phase drift, ensuring perfect compatibility with automated VJ clip triggering.