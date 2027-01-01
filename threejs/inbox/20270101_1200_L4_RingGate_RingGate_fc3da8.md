# RingGate_fc3da8 - VJ Visual Guide

## Visual Concept & Architecture
RingGate_fc3da8 is an ultra-high-end WebGL visual designed specifically for Layer 4 (Main Visual Loop) in Resolume Arena 7 via VJ Browser (Chrome to Spout). 

Featuring nested luminous torus rings rotating at competing differential angular velocities around a central aperture, this visual creates a deep hypnotic gate/portal effect. High-contrast spiral particle dust streams are advected directly into the dark core using cylindrical polar coordinates, maintaining strict dark-dominant framing (black background with vibrant neon rim contrasts).

## Target Layer
- **Resolume Arena Layer**: Layer 4 (Main Visual Loop)
- **Blend Mode**: Additive / Screen
- **Alpha Mode**: Supports `?layer=3` transparent mode for compositing.

## VJ Browser & Spout Capture Setup
1. Open the visual in Chrome or VJ Browser.
2. Append `?spout=1` or use the popup control window to manage output without UI clutter.
3. Capture the window in Resolume Arena using Spout/Syphon input on Layer 4.

## Interactive Controls & Hotkeys
- **1, 2, 3**: Switch color palettes (Cyan/Magenta, Violet/Emerald, Gold/DeepBlue).
- **Space**: Toggle drop overdrive / speed boost multiplier (1.0x <-> 2.2x).
- **[ / ]**: Decrease / Increase BPM (Shift + [ / ] for +/- 10 BPM).
- **z / x**: Halve / Double global motion speed multiplier.
- **r**: Reset BPM, speed, camera anchor, yaw, pitch, and zoom to defaults.
- **Mouse Drag**: Orbit camera view around the anchor.
- **Mouse Wheel**: Zoom in/out.
- **Arrow Keys**: Move camera anchor in X/Y plane.
- **0**: Reset camera anchor and framing.
- **c**: Open popup control window.

## URL Parameters
- `?bpm=138`: Set initial BPM.
- `?speed=1.0`: Set speed multiplier.
- `?layer=3`: Enable transparent background mode.
- `?hud=1`: Force-display the HUD permanently.
- `?spout=1`: Enable Spout broadcast mode (hides launcher/HUD).

## 16-Beat Seamless Loop
All rotations, particle advections, and shader uniform evolutions are mathematically phase-locked to a seamless 16-beat cycle calculated at the active BPM, guaranteeing glitch-free VJ loop playback.