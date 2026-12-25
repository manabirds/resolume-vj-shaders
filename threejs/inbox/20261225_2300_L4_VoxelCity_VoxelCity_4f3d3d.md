# VoxelCity_4f3d3d - ボクセルシティ (Orthogonal Neon Grid City)

## Visual Concept / ビジュアルコンセプト
An isometric metropolis of glowing dark-matter blocks featuring vertical laser strips pulsing rhythmically across rigid brutalist skyscraper facades. Designed for Layer 4 (Main Visual Loop) in Resolume Arena 7.

## Target Layer & VJ Browser / VJブラウザ連携
- **Target Resolume Layer:** Layer 4 (Main Visual Loop)
- **Chrome to Spout Capture:** Load the URL with `?layer=3` (e.g., `?layer=3&spout=1`) to activate WebGL transparent alpha background mode (`WebGLRenderer({ alpha: true })`), allowing seamless compositing over lower layers in Resolume Arena via Spout.

## Keyboard Hotkeys / キーボードショートカット
- `1`, `2`, `3`: Switch color palettes (Cyan/Magenta, Violet/Emerald, Gold/DeepBlue).
- `[` / `]`: Decrease / Increase BPM (-1 / +1, or Shift + `[`/`]` for ±10).
- `z` / `x`: Halve / Double playback speed multiplier (`speedMul`).
- `Space`: Toggle drop overdrive boost (2.5x speed surge).
- `r`: Reset BPM, speed multiplier, camera angles, and anchor point to defaults.
- `c`: Open external control popup window.

## Mouse & Camera Controls / マウス・カメラ操作
- **Mouse Drag:** Orbit camera yaw and pitch around the city center anchor.
- **Mouse Wheel:** Zoom in / out (distance scale).
- **Arrow Keys:** Pan anchor coordinates in XY plane (Shift + ArrowUp/Down for Z depth).
- `0`: Reset camera orbit and framing.

## URL Parameters / URLパラメータ
- `?bpm=138`: Set initial tempo (default: 138).
- `?speed=1.0`: Set initial speed multiplier.
- `?layer=3`: Enable transparent background mode for Spout compositing.
- `?hud=1`: Keep the status HUD permanently visible.
- `?spout=1`: Hide launcher buttons and HUD for clean Spout capture output.

## 16-Beat Seamless Loop / 16拍子シームレスループ
All orbital precession, camera drift, and pulsating rhythm patterns are bound to a strict 16-beat cycle (`LOOP_BEATS = 16`), ensuring perfect loop synchronization for live VJ performances.