# AstralPlasmaOrbVeinCore VJ Guide

## Visual Concept
アストラル流体・プラズマオーブ「ベインコア」は、ダークな空間の中央に配置された高精細イコサヘドロンベースのプラズマオーブです。カスタム3Dシンプレックスノイズ変位シェーダーとエネルギー脈動するヴェイン（血管状発光）構造、さらに周囲を旋回する微細なルミナスダストが特徴です。

## Target Layer
- Resolume Arena 7: **Layer 4 (Main Visual Loop)**

## VJ Browser (Chrome To Spout) Setup
1. Launch VJ Browser and load this asset URL.
2. Add `?layer=3` to the URL parameters to activate transparent background mode (`WebGLRenderer({ alpha: true })`).
3. Capture the browser window via Spout and map it to Layer 4 in Resolume Arena 7 with Add or Screen blend mode.

## URL Parameters
- `?bpm=138`: Set base tempo (default: 138)
- `?speed=1`: Set speed multiplier
- `?layer=3`: Enable transparent background
- `?hud=1`: Keep HUD permanently visible
- `?spout=1`: Hide launcher buttons and UI for clean Spout capture

## Keyboard Controls
- **1 / 2 / 3**: Switch color palettes (Cyan/Magenta, Violet/Emerald, Gold/DeepBlue)
- **B**: Toggle Afterimage trail post-processing pass
- **Space**: Toggle overdrive boost (speed x2.5)
- **[ / ]**: Decrease / Increase BPM by 1
- **Shift + [ / Shift + ]**: Decrease / Increase BPM by 10
- **z / x**: Halve / Double speed multiplier
- **r**: Reset camera, BPM, and speed to defaults
- **Arrow Keys**: Move camera anchor in XY (Shift + Up/Down for Z depth)
- **0**: Reset camera anchor and zoom
- **c**: Open popup control window

## Mouse Controls
- **Drag**: Orbit view around anchor
- **Scroll**: Zoom in/out

## 16-Beat Seamless Loop
Animation cycles are precisely bound to a 16-beat loop duration (`LOOP_BEATS = 16`), ensuring seamless transitions and loopability suitable for live Trance VJing.