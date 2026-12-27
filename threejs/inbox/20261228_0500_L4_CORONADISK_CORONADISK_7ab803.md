# CORONADISK_7ab803 (コロナ・ダイポールディスク)

## 概要
Trance music event向け高精度WebGLビジュアル。漆黒のステラコア（#020308 void）をEddingtonリム・ダークニング・リムシェーダーと3重の透過フレネルプラズマシェルで包み込んだ、対称形磁気ダイポール構造を持つメインビジュアルループ（Resolume Layer 4）です。

## VJ Browser / Resolume Arena 7 連携
- **Target Layer**: Layer 4 (Main Visual Loop)
- **Spout Capture**: VJ Browserにて本URLをキャプチャし、Resolume Arena 7へ入力。
- **Transparent Mode**: `?layer=3` パラメータを付与することでWebGLRendererの背景を透過 (alpha: true) させることができます。

## キーボードショートカット
- **1 / 2 / 3**: カラーパレットの切り替え (Cyan/Cobalt/Gold, Emerald/Blue/Purple, Gold/Crimson)
- **Space**: オーバードライブ（モーション速度 2.5倍加速）のトグル
- **[ / ]**: BPMの増減 (-1 / +1), Shift+[ / ] (-10 / +10)
- **z / x**: 速度倍率の半減 / 倍加
- **r**: カメラ位置、BPM、速度倍率のリセット
- **Arrow Keys**: アンカー（注視点）の移動 (Shift+Up/DownでZ軸移動)
- **0**: カメラ・アンカー位置のリセット
- **c**: 外部コントロールウィンドウを開く

## マウス操作
- **ドラッグ**: カメラのオービット回転（視点操作）
- **ホイール**: ズームイン / ズームアウト

## URL パラメータ
- `?bpm=138`: 基準BPMの設定
- `?speed=1.0`: 速度倍率の初期値
- `?layer=3`: 透過背景モードの有効化
- `?hud=1`: 常時HUD表示
- `?spout=1`: Spout出力モード（HUD自動非表示）

## 16-beat Seamless Loop
本ビジュアルは16ビート（138 BPM基準）での完全シームレスループを実装しており、ループ境界でのカクつきや不連続な変化が一切発生しない堅牢な設計になっています。