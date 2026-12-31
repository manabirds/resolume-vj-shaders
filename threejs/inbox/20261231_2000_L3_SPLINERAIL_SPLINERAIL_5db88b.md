# SPLINERAIL_5db88b - VJ Visual Guide

## Visual Concept & Architecture
- **Theme**: スプラインレイル・フレーム (SPLINERAIL / 5db88b)
- **Assigned Concept**: SplineRailPerimeterEscarpment (Catmull-Rom Tube Lofting with Smoothstep Masking)
- **Composition**: Lateral flank framing with outer perimeter glowing rails that preserve a clean, open center for DJ logos and Layer 1/2 compositions.
- **Lighting & Aesthetics**: Pitch-black background dominant framing paired with HDR ACESFilmic ToneMapping, glowing photon beads, and acoustic displacement wave escarpment walls.

## Target Resolume Layer
- **Layer 3**: Optimized for Overlay / Additive & Alpha transparent support (`?layer=3`).

## VJ Browser / Spout Capture Setup
1. Open Chrome/Chromium VJ Browser.
2. Navigate to the asset URL with parameters, e.g., `http://localhost:8080/index.html?layer=3&bpm=138`.
3. Capture the window in Resolume Arena 7 via Chrome To Spout plugin on Layer 3.

## Keyboard & Mouse Controls
- **1, 2, 3**: Switch Color Palettes (Cyan/Gold, Violet/Emerald, Gold/DeepBlue).
- **B**: Toggle Afterimage trails.
- **Space**: Toggle Drop Overdrive (Boost intensity & speed multiplier).
- **[ / ]**: Decrease / Increase BPM by 1.
- **Shift + [ / Shift + ]**: Decrease / Increase BPM by 10.
- **x / z**: Double / Halve speed multiplier.
- **r**: Reset BPM, speed, camera zoom, and rotation offsets.
- **Mouse Drag**: Orbit camera around anchor.
- **Mouse Wheel**: Zoom in/out.
- **0**: Reset camera position.

## URL Parameters
- `?layer=3`: Enables transparent alpha background mode.
- `?bpm=138`: Sets initial BPM reference (range 60-200).
- `?speed=1.0`: Sets speed multiplier.
- `?hud=1`: Forces permanent HUD display.
- `?spout=1`: Hides launcher UI for Spout capture.

## 16-Beat Seamless Loop
The visual cycle runs on a synchronized 16-beat loop phase, guaranteeing completely seamless looping perfectly matched to Trance set tempos.

## Control Window
Press **'c'** to open the companion control window for live MIDI/browser remote parameter management.