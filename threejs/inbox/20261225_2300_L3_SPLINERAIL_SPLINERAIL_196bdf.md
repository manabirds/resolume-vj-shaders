# SPLINERAIL_196bdf - Trance VJ Visual Guide

## Visual Concept & Architecture
SPLINERAIL_196bdf is an ultra-high-end WebGL 3D visual engineered for trance music events and VJ performances. Built around the **ToroidalSplineCage** dynamic concept featuring interlocked toroidal ribbon frames with KIFS folding and gold-wire aesthetics. It renders 6 outer perimeter rails outside the central safe ellipse (radius >= 0.55) to ensure Layer 1/2 DJ logos remain completely unobstructed.

## Target Layer & VJ Browser Setup (Resolume Arena 7)
- **Target Layer**: Layer 3 (Overlay / Additive & Alpha Transparent Support)
- **URL Parameter**: Append `?layer=3` to enable alpha transparency (`background: transparent`).
- **Spout Capture**: Use VJ Browser (Chrome to Spout) capturing the browser window at 60fps and route into Resolume Arena 7 Layer 3 with Additive or Alpha blending.

## Keyboard & Mouse Controls
- **1 / 2 / 3**: Switch color palettes (Cyan/Gold, Violet/Emerald, Gold/DeepBlue)
- **B**: Toggle afterimage / trail aesthetics
- **Space**: Trigger overdrive / boost mode
- **[ / ]**: Decrease / Increase BPM by 1 (Shift + [ / ] for +/- 10)
- **x / z**: Multiply / Divide speed multiplier
- **r**: Reset all parameters and camera defaults
- **Mouse Drag**: Orbit view (yaw/pitch)
- **Mouse Wheel**: Zoom in/out
- **Arrow Keys**: Move camera anchor in XY (Shift + Up/Down for Z)
- **0**: Reset camera anchor and zoom

## URL Parameters
- `?layer=3`: Enables transparent background for Layer 3 overlay
- `?bpm=138`: Sets base reference BPM
- `?speed=1.0`: Sets speed multiplier
- `?hud=1`: Keeps HUD permanently visible
- `?spout=1`: Hides HUD and launcher buttons for pure Spout output

## Seamless Loop
Animations are locked to a 16-beat seamless loop synchronized precisely with the reference 138 BPM, ensuring pristine zero-jump looping for live VJ sets.

## Control Window
Press **c** to open the companion control window for remote asset switching, BPM, speed, and palette management.