### LaserGrid_8daf86 - VJ Visual Guide

#### Visual Concept & Architecture
- **Theme:** レーザーグリッド (LaserGrid / 8daf86)
- **Target Layer:** Resolume Layer 3 (Additive / Overlay / Alpha transparent support)
- **Geometry & Shaders:** Perspective laser grid floor and ceiling converging to a distant horizon vanishing point. Features thin glowing neon lines, white-hot luminous node intersections, and reflective dark void space with slow forward motion.

#### VJ Browser & Resolume Spout Setup
1. Launch the asset inside VJ Browser (Chrome to Spout) with the query parameter `?layer=3` (e.g., `http://localhost:port/?layer=3`).
2. In Resolume Arena 7, capture the Spout source on Layer 3 set to **Additive** or **Screen** blend mode to merge seamlessly over your background content.

#### Controls & Hotkeys
- **1, 2, 3:** Switch color palettes (Cyan/Magenta, Emerald/Violet, Gold/DeepBlue).
- **[` / `]** : Decrease / Increase BPM by 1.
- **Shift + `[` / Shift + `]`:** Decrease / Increase BPM by 10.
- **`x` / `z`:** Multiply / Divide playback speed.
- **`Space` (Hold/Toggle):** Overdrive motion boost (2.5x speed).
- **`r`:** Reset BPM, speed, camera position, and orbit parameters.
- **Mouse Drag:** Orbit camera view angles (Yaw/Pitch).
- **Mouse Wheel:** Zoom in/out.
- **Arrow Keys:** Adjust anchor / camera target point.
- **`0`:** Reset camera anchor and zoom.

#### URL Parameters
- `?bpm=138` : Set initial tempo (default: 138).
- `?speed=1.0` : Set initial speed multiplier.
- `?layer=3` : Enable transparent background mode for Layer 3.
- `?hud=1` : Force display the status HUD.
- `?spout=1` : Spout capture mode (hides launcher UI).