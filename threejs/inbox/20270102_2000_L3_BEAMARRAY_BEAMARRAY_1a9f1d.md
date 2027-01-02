# BEAMARRAY_1a9f1d - ステージ・ビームアレイ

## Visual Concept & Architecture
ステージ・ビームアレイ (BEAMARRAY_1a9f1d) は、トランス音楽イベント向けに設計された最先端のVolumetric Beam演出システムです。左右および上部のカーブ・トラスアレイから放射される16-24基のムービング・ヘッドライト・コーンが、機械的かつリズミカルにダイナミックなスイープ描画を行います。
中央の水平回廊は完全にダークかつクリアに保たれており、Layer 1 / Layer 2のDJロゴやVJ素材の視認性を損なわずに、Layer 3（オーバーレイ／加算合成）として完璧に調和します。

## Target Resolume Layer
- **Layer 3 (Overlay / Additive & Alpha Transparent Mode)**
- `?layer=3` パラメータを指定することで、WebGLレンダラーが透明背景（Alpha: true）で動作し、Resolume Arena 7の加算・アルファ合成レイヤーとして直感的に統合されます。

## VJ Browser (Chrome To Spout) Setup
1. Google Chromeで本HTMLファイルをオープンします（推奨解像度: 1080pまたは4K）。
2. URL末尾に `?layer=3&spout=1` を付与することで、不要なHUDやUIが自動非表示になり、Spoutキャプチャに最適化されます。
3. Chrome To Spout拡張機能または専用キャプチャツールを使用し、Resolume Arena 7のSourceソースとしてキャプチャ映像を取り込みます。

## Keyboard & Mouse Controls
- **[1] / [2] / [3]**: カラーパレットの切り替え（Cyan/Magenta、Emerald/Violet、Gold/Red）
- **[[] / []]**: BPMの増減（Shiftキー併用で±10）
- **[z] / [x]**: スピード倍率の半分 / 倍増 (0.125x - 8.0x)
- **[Space]**: ドロップ・オーバードライブ（一時的な演出ブースト）
- **[B]**: トレイル・エフェクト切り替え
- **[r]**: すべての設定（BPM、スピード、カメラ）をデフォルトにリセット
- **[Arrow Keys]**: カメラの注視点アンカー移動（Shift + 上下で前後移動）
- **[0]**: カメラ・アンカー位置のリセット
- **Mouse Drag**: ビューのオービット回転
- **Mouse Wheel**: ズームイン / ズームアウト

## URL Parameters
- `?bpm=138`: 基準BPMの設定（デフォルト: 138）
- `?speed=1.0`: 速度倍率の設定
- `?layer=3`: 透過背景レイヤーモード有効化
- `?hud=1`: HUD常時表示モード
- `?spout=1`: Spout配信用UI隠しモード

## 16-Beat Seamless Loop Architecture
すべての回転・スイープ・アニメーションは、138 BPM基準の16拍（LOOP_BEATS = 16）サイクルに厳密に同期しており、継ぎ目のないシームレスなループ再生を実現しています。

## Control Window Integration
演奏ウィンドウ上で **[c]** キーを押すか、外部コントロールパネル (`threejs/control.html`) を開くことで、別ウィンドウからBPM、スピード、パレット、カメラをリアルタイムに一元制御可能です。