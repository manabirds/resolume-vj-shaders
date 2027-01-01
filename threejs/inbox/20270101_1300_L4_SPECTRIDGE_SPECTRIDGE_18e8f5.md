# SPECTRIDGE_18e8f5 (スペクトラム・リッジ渓谷)

## Visual Concept / ビジュアルコンセプト
A symmetric dual-horizon audio spectrum canyon rendered on a subdivided plane mesh, featuring towering faceted ridges that leave a pitch-black flight corridor straight down the middle. Deep royal blue valleys transition smoothly through electric cyan contours into hot magenta and cyan peaks, fully reactive to kick drums and audio frequencies.

## Target Layer / ターゲットレイヤー
- **Resolume Arena 7 Layer:** Layer 4 (Main Visual Loop)

## VJ Browser & Spout Setup
To capture this visual into Resolume via Chrome To Spout:
1. Open the URL in Google Chrome with `?layer=3` parameter if transparent overlay is desired (e.g. `?layer=3&spout=1`).
2. Configure Chrome To Spout capture to target the browser window.
3. In Resolume Arena 7, select the Spout source on Layer 4 (or Layer 3 depending on compositing workflow).

## Keyboard Controls / キーボード操作
- **[ / ]**: Decrease / Increase BPM (Hold Shift for +/- 10)
- **z / x**: Halve / Double speed multiplier
- **1, 2, 3**: Switch color palettes (Cyan/Magenta, Violet/Emerald, Gold/DeepBlue)
- **Space**: Toggle drop overdrive boost (2.5x speed surge)
- **r**: Reset BPM, speed, camera zoom, and rotation offsets to defaults
- **Mouse Drag**: Orbit view (Yaw / Pitch)
- **Mouse Wheel**: Zoom in / out

## URL Parameters / URLパラメータ
- `?bpm=138`: Set base tempo (default: 138)
- `?speed=1.0`: Set speed multiplier
- `?layer=3`: Enable transparent background mode (`alpha: true` for WebGLRenderer)
- `?hud=1`: Force-display the HUD overlay permanently
- `?spout=1`: Spout mode (hides launcher and UI elements)

## 16-Beat Seamless Loop Architecture
The animation sequence is mathematically bound to a strict 16-beat loop phase (`LOOP_BEATS = 16`), ensuring flawless synchronization and cyclical looping without phase drift during live VJ sets.