# SmokeLaser_462dcd - VJ Visual Guide

## 概要 (Overview)
トランス音楽イベント向けに最適化された高精細WebGLビジュアルアセットです。「スモークレーザー (SmokeLaser / 462dcd)」をテーマに、漆黒の空間を漂うレイヤー状のスモークシートと、空間を切り裂く高輝度レーザービームを描画します。

## Resolume Arena 7 統合手順 (VJ Setup)
- **対象レイヤー**: Layer 4 (Main Visual Loop)
- **Spoutキャプチャ**: VJ Browser (Chrome To Spout) を使用してブラウザ画面をキャプチャし、Resolumeの入力ソースとして取り込みます。
- **透過背景モード (?layer=3)**: URLパラメータに `?layer=3` を付与することで、背景を完全透過(alpha: true)にし、Resolumeの他レイヤーと合成可能です。
  - 例: `http://localhost:[port]/?layer=3`

## キーボードコントロール (Hotkeys)
- **1 / 2 / 3**: カラーパレットの切り替え (Cyan/Magenta, Violet/Emerald, Gold/DeepBlue)
- **Space**: スピードオーバードライブ (演出ブースト)
- **[ / ]**: BPMの微調整 (-1 / +1)
- **Shift + [ / ] ( { / } )**: BPMの大幅調整 (-10 / +10)
- **z / x**: 速度倍率の半減 / 倍増 (0.125x ~ 8.0x)
- **r**: パラメータおよびカメラ位置のリセット

## マウス・カメラ操作
- **ドラッグ**: 視点のオービット回転 (Yaw / Pitch)
- **ホイール**: ズームイン / アウト
- **矢印キー**: アンカー位置の移動
- **0**: カメラ・アンカーのリセット

## URLパラメータ (URL Parameters)
- `?bpm=138`: 初期BPMの設定 (デフォルト: 138)
- `?speed=1.0`: 速度倍率の設定
- `?layer=3`: 透過背景モードの有効化
- `?hud=1`: 常時HUD表示
- `?spout=1`: Spout出力用UI非表示モード

## ループ仕様
本アセットは16ビート（138 BPM基準）のシームレスループ構造を採用しており、ループ境界で完全に同期したアニメーションを展開します。