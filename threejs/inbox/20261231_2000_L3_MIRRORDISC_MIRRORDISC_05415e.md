# MIRRORDISC (05415e) - VJ Visual Guide

## Visual Concept & Theme
**キネティック・ミラーディスク (MIRRORDISC / 05415e)**
空中を漂うような洗練された円形の鏡面ディスクが、非同期のサイン波ジンバル関節に基づいてリズミカルに傾き・スイングします。空間を貫くシャープな加算合成ライトビームを反射・散乱させ、トランス音楽のグルーヴに完全に調和した近未来的な空間を演出します。

## Target Resolume Layer & VJ Browser Capture
- **Target Layer:** Layer 3 (Overlay / Additive & Alpha transparent support)
- **Spout Capture URL:** `http://localhost:[PORT]/index.html?layer=3&spout=1`
- **Alpha Transparency:** Renderer is initialized with `alpha: true` and `setClearColor(0x000000, 0)`, allowing Layer 1 and Layer 2 DJ logos or backgrounds to show cleanly underneath while maintaining crisp additive light shafts and metallic disc reflections.

## Audio Reactivity
- **Bass:** Drives vertical wave elevation and beam pulse intensity.
- **Mid:** Coordinates disc tilt choreography and phase sweep.
- **High:** Sparks sharp specular rim glints.
- *Note:* If no microphone input is active or allowed, a robust synthetic envelope synced precisely to the current BPM takes over automatically without any blocking prompts.

## Keyboard Controls
- `1`, `2`, `3`: Switch between color palettes (Cyan/Magenta, Violet/Emerald, Gold/DeepBlue).
- `[` / `]`: Decrease / Increase BPM by 1.
- Shift + `[` / `]`: Decrease / Increase BPM by 10.
- `x` / `z`: Double / Halve speed multiplier (`speedMul`).
- `r`: Reset BPM, speed, camera zoom, and position offsets to defaults.
- `Space`: Toggle drop overdrive (boosts motion intensity).
- `Arrow Keys`: Pan camera anchor point in X/Y (Shift + Up/Down for Z-axis).
- `0`: Reset camera orbit and anchor offsets.

## Mouse Controls
- **Click & Drag:** Orbit camera yaw and pitch around the central sculpture.
- **Mouse Wheel:** Zoom in and out smoothly.

## URL Parameters
- `?bpm=138`: Set initial reference tempo.
- `?speed=1.0`: Set initial speed multiplier.
- `?layer=3`: Enable transparent background mode for Layer 3 composition.
- `?hud=1`: Force HUD overlay to stay visible constantly.
- `?spout=1`: Hide launcher and UI elements for clean VJ Spout capture.

## 16-Beat Seamless Loop
The core animation sequence operates on a strict 16-beat loop phase (`LOOP_BEATS = 16`), ensuring smooth, mathematically exact loop cycles perfectly synchronized with master Trance tempo.