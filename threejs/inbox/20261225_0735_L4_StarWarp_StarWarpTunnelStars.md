# StarWarp TunnelStars - VJ Visual Guide

## Visual Concept
StarWarp「トンネルスター」は、トランス音楽に特化した高密度なスターフィールド・ワープ空間です。円筒状のトンネル内を高速で疾走する星々のストリークと、BPMに完全に同期したキック感・カラーパレードが、圧倒的な没入感とサイケデリックなドライブ感を生み出します。

## Target Layer & VJ Setup
- **Target Resolume Layer**: Layer 4 (Main Visual Loop)
- **VJ Browser (Chrome to Spout) Setup**: 
  - URLパラメータに `?layer=3` を付与することで、背景が透明化（alpha: true）され、Resolumeのマルチレイヤー合成に最適化されます。
  - Spoutキャプチャ時は `?spout=1` を付与することで、HUDおよびUIが無効化され、クリーンな映像のみをキャプチャできます。

## URL Parameters
- `?bpm=138` : 基準BPMの設定（デフォルト: 138）
- `?speed=1.0` : 速度倍率の設定
- `?layer=3` : 透過背景モードの有効化
- `?hud=1` : 常時HUD表示
- `?spout=1` : Spout出力モード（UI非表示）

## Keyboard Controls
- **1 / 2 / 3**: カラーパレットの切り替え (Cyan/Magenta, Violet/Emerald, Gold/DeepBlue)
- **Space**: スピードブースト（押している間オーバードライブ加速）
- **B**: アフターイメージ（残像）エフェクトのON/OFF
- **[ / ]**: BPMの増減 (Shift併用で±10)
- **x / z**: 速度倍率の倍速 / 半速
- **r**: BPM・速度・カメラ位置のリセット
- **0**: カメラのアンカー・ズームリセット
- **矢印キー**: カメラアンカーの移動 (Shift + 上下で前後移動)
- **c**: コントロールポップアップウィンドウのオープン

## Mouse Controls
- **ドラッグ**: カメラの視点（ヨー・ピッチ）オービット回転
- **ホイール**: ズームイン・アウト

## Loop Architecture
16拍（16 Beats）のシームレスループ構造を採用しており、BPMに完全に同期した周期的なモーションとリズムのうねりが途切れることなく持続します。