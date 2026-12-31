# パーティクルギャラクシー (ParticleGalaxy_cb55e7)

トランス音楽イベントおよびResolume Arena 7によるVJパフォーマンスに特化した、超高精度WebGLパーティクルギャラクシービジュアルです。

## ターゲットレイヤー
- **Layer 4 (Main Visual Loop)** または **Layer 3 (Alpha Spout Capture)**

## VJ Browser (Chrome To Spout) セットアップ
- `?layer=3` パラメータを付与することでWebGLの背景が透明になり、Resolume Arena 7へ綺麗にSpoutキャプチャ統合できます。
- 例: `http://localhost/index.html?layer=3`

## URLパラメータ
- `?bpm=138` (デフォルト: 138)
- `?speed=1.0` (スピード倍率)
- `?layer=3` (背景透過モード)
- `?hud=1` (常時HUD表示)
- `?spout=1` (Spout出力時UI非表示)

## コントロール (キーボード & マウス)
- **1 / 2 / 3**: カラーパレットの切り替え (Amber/DeepSpace, Violet/Emerald, Gold/DeepBlue)
- **[ / ]**: BPMの微調整 (-1 / +1)
- **Shift + [ / ]**: BPMの大幅調整 (-10 / +10)
- **z / x**: スピード倍率の半減 / 倍加
- **Space**: ドロップ・オーバードライブ (演出ブースト切替)
- **r**: 設定のリセット (BPM, スピード, カメラ)
- **矢印キー**: アンカー(注視点)の移動 (Shift+上下でZ軸移動)
- **0**: カメラ・アンカー位置のリセット
- **ドラッグ**: カメラのオービット回転
- **ホイール**: ズームイン/アウト

## ループ構造
- 16ビート（138 BPM基準）のシームレス・ループ構造を採用しており、視覚的・音楽的な位相が完璧に同期します。