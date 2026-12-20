# PrismShardPrismBeam

## Visual Concept
A high-end VJ visual tailored for Trance music events, featuring an array of 100 orbiting iridescent crystal shards and a central prism dispersing a spectrum beam. Designed around a pitch-black background with dynamic audio-reactive modulation.

## Target Layer & VJ Setup
- **Target Resolume Layer:** Layer 3 (Overlay / Additive & Alpha transparent support).
- **Spout Capture:** Use Chrome to Spout in VJ Browser with the URL parameter `?layer=3` to enable transparent background mode.

## URL Parameters
- `?bpm=138`: Sets the base tempo (default: 138).
- `?speed=1.0`: Speed multiplier.
- `?layer=3`: Enables WebGL alpha transparency for Layer 3 overlay in Resolume.
- `?hud=1`: Keeps the tiny BPM/speed HUD permanently visible.
- `?spout=1`: Hides HUD and launcher buttons for clean Spout output.

## Controls & Keyboard Hotkeys
- **1, 2, 3:** Switch color palettes (Cyan/Magenta, Violet/Emerald, Gold/DeepBlue).
- **B:** Toggle Afterimage trails.
- **Space (Hold):** Overdrive boost (multiples rotation, orbit speed, and kick envelope intensity).
- **[ / ]:** Decrease / Increase BPM by 1.
- **Shift + [ / ] (or { / }):** Decrease / Increase BPM by 10.
- **z / x:** Halve / Double speed multiplier.
- **r:** Reset BPM, speed, camera angles, and anchor point to defaults.
- **Arrow Keys:** Move camera anchor point in XY (Shift + Up/Down for Z depth).
- **0:** Reset camera anchor and zoom.
- **Mouse Drag:** Orbit camera view.
- **Mouse Wheel:** Zoom in / out.

## 16-Beat Seamless Loop
The visual cycle runs deterministically over a 16-beat loop period at the reference BPM, guaranteeing flawless seamless looping for live VJ sets.

## Popup Control Window
Press **c** in the asset window to open the external control popup window for remote management of parameters and palette switching without obstructing the Spout output.