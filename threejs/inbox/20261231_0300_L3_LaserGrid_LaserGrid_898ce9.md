# LaserGrid (898ce9) - VJ Guide

## Visual Concept
A low-angle perspective grid of thin glowing lines and white-hot intersections scrolls forward continuously toward an infinite horizon vanishing point. Built explicitly for Layer 3 Additive Overlay in Resolume Arena.

## Target Layer
- **Resolume Layer 3**: Set blend mode to **Additive** or **Screen** with alpha transparency enabled for seamless integration over background loops.

## VJ Browser Spout Setup
- Open the visual in Chrome via VJ Browser or run with `?layer=3&spout=1` parameter.
- Capture the window texture directly into Resolume Arena 7 via Spout.

## Controls & Hotkeys
- **1, 2, 3**: Switch color palettes (Cyan/Magenta, Violet/Emerald, Gold/DeepBlue).
- **B**: Toggle afterimage / trail effect.
- **Space**: Trigger drop overdrive (speed multiplier boost).
- **[ / ]**: Decrease / Increase BPM by 1.
- **Shift + [ / ]**: Decrease / Increase BPM by 10.
- **z / x**: Halve / Double speed multiplier.
- **r**: Reset BPM, speed, and camera position to defaults.
- **Mouse Drag**: Orbit camera view.
- **Mouse Wheel**: Zoom in/out.
- **Arrow Keys**: Move anchor point.
- **0**: Reset camera orbit and zoom.

## URL Parameters
- `?bpm=138`: Set base tempo.
- `?speed=1.0`: Set initial speed multiplier.
- `?layer=3`: Enable transparent background mode for Layer 3.
- `?hud=1`: Force HUD to stay permanently visible.
- `?spout=1`: Hide launcher and UI elements for clean Spout capture.

## 16-Beat Seamless Loop
Animations synchronize perfectly to a 16-beat loop cycle derived from the active BPM reference, guaranteeing zero phase jumps during live VJ sets.

## Control Window
Press **c** in the asset window to open the external popup control window for remote parameter management.