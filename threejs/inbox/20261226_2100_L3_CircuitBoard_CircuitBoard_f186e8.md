# CircuitBoard_f186e8 - VJ Circuit Board Visuals

## Visual Concept & Theme
Thin glowing circuit traces with right-angle Manhattan routing weave along the perimeter of an additive overlay plane, dispatching pulsing data dots along orthogonal pathways. Designed for Trance music events with a dark dominant frame and high-contrast glowing neon data accents.

## Target Layer
- **Resolume Layer 3 (Overlay / Additive & Alpha transparent support)**
- When loaded with `?layer=3`, the WebGL renderer initializes with a transparent background (`alpha: true`), allowing seamless stacking over underlying video and generative layers in Resolume Arena 7.

## VJ Browser & Spout Capture Setup
1. Open the visual in Chrome or VJ Browser.
2. Append `?layer=3` to the URL for alpha transparency.
3. Capture the browser window via Spout in Resolume Arena 7 and route it to Layer 3 set to **Add** or **Screen** blend mode.

## Keyboard & Mouse Controls
- **1 / 2 / 3**: Switch active color palettes (Cyan/Electric Blue, Violet/Emerald, Gold/Deep Blue).
- **[` / `]** (or **{ / }** with Shift): Decrease / Increase BPM (60 - 200).
- **Shift + [` / `]**: Fine-tune or coarse-adjust BPM by 10.
- **z / x**: Halve / Double speed multiplier (0.125x - 8.0x).
- **Space**: Toggle overdrive / boost factor.
- **r**: Reset BPM, speed, camera zoom, and position defaults.
- **Mouse Drag**: Orbit camera view (Yaw / Pitch).
- **Mouse Wheel**: Zoom in/out.
- **c**: Open popup control window.

## URL Parameters
- `?bpm=138`: Set initial tempo.
- `?speed=1.0`: Set initial speed multiplier.
- `?layer=3`: Enable alpha transparent background mode.
- `?hud=1`: Keep the status HUD permanently visible.
- `?spout=1`: Hide launcher and UI elements for Spout output mode.

## 16-Beat Seamless Loop
The animation strictly adheres to a 16-beat seamless loop cycle (`LOOP_BEATS = 16`), ensuring that all oscillations, pulsing data dots, and geometric rotations loop perfectly without phase jumps.

## Control Window Integration
Pressing **'c'** or opening `threejs/control.html` launches a separate control panel for remote triggering of palettes, BPM, speed, and reset commands without interfering with the Spout output window.