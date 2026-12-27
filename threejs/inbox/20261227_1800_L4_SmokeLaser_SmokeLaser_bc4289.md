# SmokeLaser_bc4289 - VJ Visual Guide

## 概要 (Visual Concept)
Razor-sharp cerulean laser rays cut through stratified layers of low-alpha volumetric fog floating diagonally across an otherwise absolute black expanse. Designed specifically for high-end Trance events, emphasizing deep void separation and crisp additive white-hot beams.

## ターゲットレイヤー (Target Resolume Layer)
- **Layer 4 (Main Visual Loop)**: Overlay mode or Additive blending over underlying generative background loops.

## VJ Browser (Chrome To Spout) & Resolume Arena 7 Setup
1. Launch the asset in VJ Browser or Google Chrome with GPU acceleration enabled.
2. Use the URL parameter `?layer=3` (`index.html?layer=3`) if you require a transparent WebGL canvas background to composite directly over lower Resolume layers.
3. Capture the browser window using Chrome to Spout capture utility.
4. Route the resulting Spout stream into Resolume Arena 7 on **Layer 4**.

## キーボード・マウス操作 (Keyboard & Mouse Controls)
- **`1` / `2` / `3`**: Switch color palettes (Cyan/Magenta, Violet/Emerald, Gold/DeepBlue).
- **`[` / `]`**: Decrease / Increase BPM (-1 / +1).
- **`Shift` + `[` / `]`** (or `{`/`}`): Fine/Coarse BPM adjustment.
- **`x` / `z`**: Multiply speed x2 / Divide speed /2.
- **`r`**: Reset BPM, speed multiplier, camera position, and zoom to defaults.
- **`Space`**: Toggle drop overdrive (boosts animation multiplier temporarily).
- **Mouse Drag**: Orbit camera view around the central anchor.
- **Mouse Wheel**: Zoom in/out smoothly.
- **Arrow Keys**: Translate the camera look-at anchor in X/Y axes (Hold `Shift` + Up/Down for Z-axis depth).
- **`0`**: Reset camera anchor offsets and zoom.

## URL パラメータ (URL Parameters)
- `?bpm=138`: Set initial BPM (default: 138).
- `?speed=1`: Set initial speed multiplier.
- `?layer=3`: Enable transparent background mode (`alpha: true`).
- `?hud=1`: Keep the status HUD permanently visible.
- `?spout=1`: Hides launcher UI elements for Spout capture.

## 16-Beat Seamless Loop
All geometric transformations, vertex distortion noise phases, and laser oscillations strictly synchronize to a 16-beat loop (`LOOP_BEATS = 16`), ensuring flawless cyclical playback matching professional VJ workflow requirements at any assigned BPM.

## コントロールウィンドウ (Popup Control Window)
Press `c` in the main asset window or open `threejs/control.html` to launch a secondary control panel. It communicates via BroadcastChannel to trigger palette changes, speed adjustments, and preset resets remotely without obstructing the Spout video output stream.