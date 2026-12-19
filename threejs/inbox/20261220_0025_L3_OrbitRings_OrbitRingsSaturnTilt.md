# OrbitRingsSaturnTilt - VJ Asset Guide

## ビジュアルコンセプト / Visual Concept
オービットリング「サターン」（SaturnTilt）は、土星の美しい傾斜リングシステムをモチーフにしたトランスVJ用レイヤー3オーバーレイ演出です。
惑星本体の塗りつぶしを排除したクリーンな中央中空構造となっており、同心円状のリング、カッシーニ間隙シェーダー、発光する衛星ポイント、微細なスターダスト粒子群がシームレスに同期・周回します。

## ターゲットレイヤー / Target Layer
- **Resolume Arena Layer 3** (Overlay / Additive & Alpha 透明合成モード)
- 背景が黒・透明透過に対応しているため、Layer 1 / 2 のメイン映像やトンネル・メッシュ表現の上に重ねて使用できます。

## Spout / VJ Browser キャプチャ設定
- `?layer=3` パラメータでWebGLレンダラーを `alpha: true` (透明背景) かつ AfterimagePass非アクティブに自動設定します。
- URL例:
  `http://localhost:8000/?layer=3&bpm=138&hud=0`

## 操作方法 / Controls

### キーボードショートカット / Hotkeys
- **`1` / `2` / `3`**: カラーパレット切り替え
  - `1`: Cyan / Neon Magenta (Classic Trance)
  - `2`: Violet / Emerald (Psy / Tech Trance)
  - `3`: Gold / Deep Blue (Luxe Energy)
- **`B`**: 残像エフェクト（Afterimage）のON/OFF
- **`Space`**: ドロップ/ビルドアップ加速（Overdrive 1.8x）
- **`[` / `]`**: BPM 減速/加速 (-1 / +1 BPM)
- **`Shift` + `[` / `]`** (`{` / `}`): BPM 大幅変化 (-10 / +10 BPM)
- **`z` / `x`**: スピード倍率 0.5x / 2.0x
- **`r`**: BPM / スピード / カメラリセット
- **`0`**: カメラ位置リセット
- **矢印キー (Arrow Keys)**: カメラ視点アンカーの移動（XY軸）
- **`Shift` + 上下矢印キー**: カメラ視点アンカーの移動（Z軸前後）
- **`c`**: コントロールウィンドウ（外部コントロールパネル）の呼び出し

### マウス操作 / Mouse Controls
- **ドラッグ (Drag)**: カメラのアジマス / エレベーション旋回 (Orbit)
- **ホイール (Wheel)**: カメラズームイン / ズームアウト

## URL パラメータ / URL Parameters
- `?bpm=138` : 初期BPM（デフォルト 138）
- `?speed=1.0` : 初期スピード倍率（デフォルト 1.0）
- `?layer=3` : Resolume Layer 3 向け透過背景モード
- `?hud=1` : HUDを常時表示
- `?spout=1` : Spoutキャプチャ用（HUDおよびコントロールボタン非表示）

## ループ仕様 / Loop Specification
- **16ビート シームレスループ** (138 BPM基準 約6.95秒で完全1サイクル)
- すべての回転・波形・粒子軌道は `loopPhase` (0..1) に完全同期し、ループの繋ぎ目で飛ぶことなく永久にスムーズにループします。