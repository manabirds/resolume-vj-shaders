# AstralPlasmaOrb - VJ Visual Guide (Layer 4)

## Visual Concept
A high-subdivision icosahedral sphere pulses at the center with a custom shader-driven chromatic fresnel rim and internal energy veins writhing through displaced geometric topology. Designed specifically as the primary loop layer (Layer 4) for Trance music performances.

## Target Layer
- **Resolume Arena 7:** Layer 4 (Main Visual Loop)
- **Composition:** Centered Macro Focal Frame occupying 40-55% screen height with pitch-black surround.

## VJ Browser & Spout Capture Setup
- Run the browser instance pointing to this asset.
- Append `?layer=3` to enable WebGL transparent background mode if stacking layers in Resolume (`?layer=3&bpm=138`).
- Append `?spout=1` to hide the on-screen HUD completely during Spout capture into Resolume Arena.

## Keyboard Controls & Hotkeys
- **1 / 2 / 3:** Switch color palettes (Cyan/Magenta, Violet/Emerald, Gold/DeepBlue).
- **Space:** Toggle drop overdrive (doubles simulation speed temporarily).
- **[ / ]:** Decrease / Increase BPM by 1 (clamped 60-200).
- **Shift + [ / Shift + ] (or { / }):** Decrease / Increase BPM by 10.
- **z / x:** Halve / Double speed multiplier (0.125x to 8.0x).
- **r:** Reset BPM, speed multiplier, camera position, and offsets to default.
- **Arrow Keys:** Translate anchor in XY space (Shift + Up/Down for Z-depth).
- **0:** Reset camera anchor and zoom.

## Mouse & Orbit Controls
- **Click & Drag:** Orbit camera yaw and pitch around the central anchor.
- **Scroll Wheel:** Zoom in and out (range 0.5x to 2.5x).

## URL Parameters
- `?bpm=138`: Sets base tempo (default: 138).
- `?speed=1.0`: Sets speed multiplier.
- `?layer=3`: Enables transparent alpha canvas mode.
- `?hud=1`: Keeps HUD permanently visible.
- `?spout=1`: Hides launcher UI and HUD for clean Spout output.

## 16-Beat Seamless Loop Architecture
The animation synchronizes perfectly to a 16-beat loop structure mapped precisely to the reference BPM, ensuring zero phase slipping or jarring cuts during live VJ sets.

## Popup Control Window
Press **'c'** in the asset window to open the external control panel (`threejs/control.html`) for remote trigger capability without overlay interference on the Spout output.