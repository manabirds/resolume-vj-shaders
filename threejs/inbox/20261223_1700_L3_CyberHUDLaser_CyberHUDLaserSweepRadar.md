# CyberHUDLaserSweepRadar - Guide

## Visual Concept
A high-end cybernetic HUD and laser matrix interface featuring a rotating sweeping radar wedge, sharp concentric vector tracking rings, and volumetric additive laser planes. Optimized for trance event visuals and heavy VJ environments.

## Target Layer & VJ Setup
- **Target Resolume Layer**: Layer 3 (Overlay / Additive & Alpha transparent support)
- **VJ Browser (Chrome to Spout) Setup**: Open the browser with `?layer=3&spout=1` parameters to enable transparent background mode and hide UI elements. Capture the Chrome window directly into Resolume Arena via Spout.

## Keyboard Controls
- `1`, `2`, `3`: Switch color palettes (Cyan/Magenta, Violet/Emerald, Gold/DeepBlue)
- `B`: Toggle Afterimage trails (off by default to prevent white fog)
- `Space`: Toggle motion overdrive boost (2.5x speed multiplier)
- `[` / `]`: Decrease / Increase BPM (-1 / +1)
- `Shift` + `[` / `]`: Decrease / Increase BPM (-10 / +10)
- `x` / `z`: Multiply / Divide speed factor
- `r`: Reset parameters to default
- Arrow Keys: Move camera anchor position (X/Y)
- `0`: Reset camera anchor and zoom

## Mouse Controls
- **Drag**: Orbit camera view around anchor
- **Scroll**: Zoom in/out

## URL Parameters
- `?layer=3`: Enables transparent alpha background
- `?bpm=138`: Sets reference BPM (default 138)
- `?speed=1`: Sets initial speed multiplier
- `?hud=1`: Keeps BPM/speed HUD permanently visible
- `?spout=1`: Hides all UI elements for clean Spout capture

## 16-Beat Seamless Loop
The core visuals are rigorously synchronized to a 16-beat loop structure matching the 138 BPM trance reference tempo, ensuring zero phase jumps or visual stutters over time.

## Popup Control Window
Press `c` to open the external control panel popup window, allowing real-time parameter tuning and asset switching isolated from the main Spout output feed.