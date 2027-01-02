# RingGate (ConcentricPortalVortex) - VJ Guide

## Visual Concept
RingGate is an ultra-high-end WebGL portal visual designed for Resolume Arena 7 via VJ Browser / Chrome To Spout. Nested torus rings spin at competing speeds to form a glowing gateway portal, drawing streaming spark particles into its dark focal center with precise mathematical harmony.

## Target Resolume Layer
- **Layer 4**: Main Visual Loop (Additive blending over background layers).

## VJ Browser & Spout Setup
1. Open the visual in Chrome or VJ Browser.
2. Append `?layer=3` to enable transparent background mode if stacking over background layers (`?layer=3`).
3. Capture the window using Spout in Resolume Arena 7.
4. Use `?spout=1` to completely hide all HUD elements and launcher buttons for a pristine output stream.

## Keyboard & Mouse Controls
- **'1' / '2' / '3'**: Switch color palettes (Cyan/Magenta, Violet/Emerald, Gold/DeepBlue).
- **'B'**: Toggle motion trails / afterimage buffer.
- **Space (Hold)**: Trigger drop overdrive (temporary speed & particle intensity boost).
- **'[' / ']'**: Decrease / Increase BPM by 1.
- **Shift + '[' / 'Shift + ']'**: Decrease / Increase BPM by 10.
- **'z' / 'x'**: Halve / Double speed multiplier.
- **'r'**: Reset BPM, speed, camera zoom, and rotation offsets.
- **Mouse Drag**: Orbit view around portal anchor center.
- **Mouse Wheel**: Zoom in/out.
- **'0'**: Reset camera position.

## URL Parameters
- `?bpm=138`: Set base tempo (default: 138).
- `?speed=1.0`: Set speed multiplier.
- `?layer=3`: Enable transparent background mode.
- `?hud=1`: Keep HUD persistently visible.
- `?spout=1`: Spout output mode (hides HUD and controls).

## 16-Beat Seamless Loop Architecture
All angular velocities, shader uniforms, and particle trajectories are anchored mathematically to a strict 16-beat loop cycle (`LOOP_BEATS = 16`), ensuring seamless transitions and zero phase drift during live VJ performances.

## Popup Control Window
Press **'c'** to open the dedicated control window for remote asset switching, BPM tuning, and parameter manipulation without interrupting the Spout output.