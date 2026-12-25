# DOMEORBIT_92d72d - ジオデシック・LEDドーム

## Visual Concept / ビジュアルコンセプト
An architectural geodesic hemisphere clad in beveled obsidian-and-LED mirror plates rotates slowly while projecting razor-sharp inverse-fresnel light shafts into the night. Designed specifically for high-end Trance and Techno VJ performances.

## Target Resolume Layer & VJ Browser Setup
- **Target Layer:** Layer 4 (Main Visual Loop)
- **Spout Capture:** Run inside Chrome via VJ Browser with the URL parameter `?layer=3` enabled to render with transparent background (`alpha: true`), perfect for overlaying composite layers in Resolume Arena 7.
- **Spout Mode:** Pass `?spout=1` to completely hide on-screen HUD elements for clean output capture.

## Keyboard & Mouse Controls
- **[1] / [2] / [3]:** Switch color palettes (Cyan/Violet, Magenta/Emerald, Gold/DeepBlue).
- **Space:** Toggle drop overdrive (speed & pulse boost).
- **[ / ]:** Decrease / Increase BPM (-/+ 1 BPM).
- **{ / } (Shift + [ / ]):** Decrease / Increase BPM (-/+ 10 BPM).
- **x / z:** Double / Halve speed multiplier.
- **r:** Reset BPM, speed, camera angles, and anchor offsets.
- **Mouse Drag:** Orbit camera yaw and pitch around the geodesic dome.
- **Mouse Wheel:** Zoom in and out.
- **Arrow Keys:** Move camera anchor position in X/Y (Shift + Up/Down for Z-axis).
- **0:** Reset camera framing and anchor.

## URL Parameters
- `?bpm=138`: Set initial BPM (default: 138).
- `?speed=1.0`: Set speed multiplier.
- `?layer=3`: Enable transparent background mode for layering.
- `?hud=1`: Force HUD to stay permanently visible.
- `?spout=1`: Hide all HUD and UI elements for clean Spout transmission.

## 16-Beat Seamless Loop
The animation architecture is fully synced to a 16-beat cycle computed from the active BPM, guaranteeing smooth phase looping without jarring jumps during live VJ sets.