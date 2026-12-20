# Megastructure Temple Arches - VJ Visual Guide

## Visual Concept & Architecture
"Megastructure Temple Arches" is an ultra-high-end VJ visual designed exclusively for Layer 4 (Main Visual Loop) in Resolume Arena 7 via VJ Browser Chrome-to-Spout. The scene features infinite sacred geometry arches and floating crystal monoliths receding into a dark, immersive cosmic corridor. Surface bases remain near-black, while precise fresnel rim-lighting and glowing reactive edges deliver extreme visual impact without whiteout.

## Target Layer & Resolume Setup
- **Resolume Layer:** Layer 4 (Main Visual Loop)
- **Spout Capture:** Use VJ Browser to stream to Resolume Arena.
- **Alpha Transparency Mode:** Append `?layer=3` to the URL to enable transparent background rendering for layering workflows.

## URL Parameters
- `?bpm=138`: Sets the initial playback BPM (Default: 138)
- `?speed=1`: Sets the time speed multiplier
- `?layer=3`: Enables transparent WebGL background
- `?hud=1`: Forces the HUD to stay permanently visible
- `?spout=1`: Optimizes mode for Spout output (hides UI/HUD automatically)

## Keyboard Controls
- `[`, `]`: Decrease / Increase BPM by 1
- `Shift + [` / `Shift + ]`: Decrease / Increase BPM by 10
- `x`, `z`: Multiply / Divide speed scale
- `1`, `2`, `3`: Switch Color Palettes (Cyan/Magenta, Violet/Emerald, Gold/DeepBlue)
- `b` / `B`: Toggle Afterimage motion trails
- `Space`: Toggle drop overdrive boost
- `r`: Reset parameters and camera transforms to default
- `Arrow Keys`: Move camera anchor / look offset (`Shift + Up/Down` for Z axis)
- `0`: Reset camera position and anchor

## Mouse & Interaction
- **Click & Drag:** Orbit / Look around the central flight axis
- **Scroll Wheel:** Smooth zoom in/out

## Popup Control Window
Press `c` or open `threejs/control.html` in a separate window to access remote live VJ control without interfering with the main Spout output feed.