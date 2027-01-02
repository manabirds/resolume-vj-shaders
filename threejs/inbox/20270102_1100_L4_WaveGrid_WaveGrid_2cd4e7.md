# WaveGrid_2cd4e7 - SteepSineTerrain

## 概要 (Overview)
WaveGrid_2cd4e7は、Trance音楽イベントやレゾリューム(Resolume Arena 7)でのライブビジュアル運用を想定した、高品位なWebGL 3Dワイヤーフレームテレインビジュアルです。
- **アセットスラッグ**: `WaveGrid_2cd4e7`
- **ターゲットレイヤー**: Layer 4 (メインビジュアルループ)
- **コアアルゴリズム**: Domain Warping (ドメインワーピングによる正弦波地形変形)

---
## VJ Browser / Spout キャプチャー設定
Resolume Arena 7への取り込みには、Chrome to Spout (VJ Browser) を使用します。
- **透過レイヤーモード**: URLパラメータに `?layer=3` を付与することで、`WebGLRenderer` が背景透過(`alpha: true`)で動作します。
- **Spout配信時**: `?spout=1` を指定すると、Spout出力画面上のHUDやランチャーが非表示になります。

---
## キーボードショートカット (Keyboard Controls)
- **1 / 2 / 3**: カラーパレットの切り替え (Cyan/Magenta, Violet/Emerald, Gold/DeepBlue)
- **[ / ]**: BPMの増減 (-1 / +1) ※Shift併用で ±10
- **x / z**: スピード倍率の倍加 / 半減 (`x` で高速化、乾燥したビートへのドロップに最適)
- **Space**: スピードオーバードライブ (ブースト) のトグル
- **r**: すべての設定（BPM、スピード、カメラオフセット）をデフォルトにリセット
- **c**: コントロールウィンドウのポップアップを開く

---
## マウス・カメラ操作 (Camera & Mouse Controls)
- **ドラッグ**: カメラの視点（ヨー / ピッチ）オービット回転
- **ホイール**: ズームイン / ズームアウト
- **0**: カメラアンカーのリセット

---
## URL パラメータ一覧
- `?bpm=138`: 基準BPMの設定 (デフォルト: 138)
- `?speed=1.0`: 速度倍率の設定
- `?layer=3`: 背景透過モードの有効化
- `?hud=1`: 常時HUD表示
- `?spout=1`: Spout出力向けUI完全非表示モード

---
## 16ビート・シームレスループ
本アセットは138BPM基準の16ビート（`LOOP_BEATS = 16`）で完全にループするよう設計されており、Tranceのロングブレイクやドロップの周期に完璧に同期します。