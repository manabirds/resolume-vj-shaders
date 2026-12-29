# DOMEORBIT_024ec3 (ジオデシック・LEDドーム)

## Visual Concept
A colossal segmented hemisphere composed of beveled reflective facets projects razor-sharp volumetric light arrays across a dark floor. The core architecture uses an icosahedral subdivision instanced mesh combined with inverse-Fresnel volumetric light shafts and reactive floor grids.

## Target Resolume Layer
Layer 4 (Main Visual Loop)

## VJ Browser Spout Capture Setup
- To use transparent background mode for layering in Resolume Arena 7 via Spout, append `?layer=3` to the browser source URL.
- Ensure GPU acceleration is enabled in Chrome/VJ Browser.

## Keyboard & Mouse Controls
- **1 / 2 / 3**: Switch active color palettes (Cyan/Gold, Magenta/Emerald, Gold/Deep Blue)
- **B**: Toggle Afterimage motion trails
- **Space**: Toggle drop overdrive (2x motion intensity)
- **[ / ]**: Decrease / Increase BPM by 1
- **Shift + [ / Shift + ]**: Decrease / Increase BPM by 10
- **z / x**: Halve / Double speed multiplier
- **r**: Reset BPM, speed, camera, and palette to defaults
- **Mouse Drag**: Orbit camera view around anchor
- **Mouse Wheel**: Zoom in/out
- **Arrow Keys / 0**: Camera anchor adjustments and reset

## URL Parameters
- `?bpm=138`: Initial BPM sync target (default 138)
- `?speed=1`: Speed multiplier (default 1)
- `?layer=3`: Transparent background mode for alpha compositing
- `?hud=1`: Keep HUD permanently visible
- `?spout=1`: Spout output mode (hides launcher/UI)

## 16-Beat Seamless Loop
All core orbital motions, geometry displacement oscillations, and lighting cycles are phase-locked to an exact 16-beat loop architecture derived from the active BPM, guaranteeing glitch-free seamless VJ loops.

## Popup Control Window
Press **c** in the asset window to open the external control panel for real-time remote triggering of all parameters without cluttering the main Spout output.