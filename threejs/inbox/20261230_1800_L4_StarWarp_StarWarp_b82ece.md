# StarWarp (StarWarp_b82ece) - VJ Guide

## Visual Concept
Starfield warp optimized for Trance events. Thousands of starlight vectors elongate radially from an absolute central vanishing point into piercing luminous spears under high-energy hyperspace throttle.

## Target Layer
- **Resolume Layer:** Layer 4 (Main Visual Loop)
- **Blend Mode:** Add / Screen

## VJ Browser & Spout Capture Setup
- Open Chrome with URL: `http://localhost:port/StarWarp_b82ece.html?layer=3&spout=1`
- Use `?layer=3` to enable transparent WebGL background rendering.
- Capture the Chrome window via Spout in Resolume Arena 7.

## Keyboard & Mouse Controls
- **1, 2, 3:** Switch palettes (Cyan/Magenta, Violet/Emerald, Gold/DeepBlue)
- **Space:** Toggle Hyperspace Boost overdrive (2.5x speed surge)
- **[ / ]:** Decrease / Increase BPM by 1
- **Shift + [ / ]:** Decrease / Increase BPM by 10
- **x / z:** Double / Halve speed multiplier
- **r:** Reset BPM, speed, camera zoom, and rotation offsets
- **Mouse Drag:** Orbit camera yaw/pitch
- **Mouse Wheel:** Zoom in/out
- **0:** Reset camera anchor

## URL Parameters
- `?bpm=138` : Set initial tempo
- `?speed=1.0` : Set speed multiplier
- `?layer=3` : Transparent canvas mode
- `?hud=1` : Keep HUD permanently visible
- `?spout=1` : Hide launcher UI for Spout capture

## 16-Beat Seamless Loop
The visual engine synchronizes all warp motion and camera banking strictly across a 16-beat loop cycle (`LOOP_BEATS = 16`), ensuring flawless VJ loop transitions.