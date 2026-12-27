# PrismShard (プリズムシャード) - VJ Browser / Resolume Integration Guide

## Visual Concept
80個の透明な三角プリズム/オクタイドロンクリスタルシャードが中央の空いたエリアを囲む楕円形のリング軌道を同期してトレースし、カスタムアナリティックフレネルシェーダーを介して鋭いスペクトル光を屈折させます。

## Target Resolume Layer
- **Layer 3 (Overlay / Additive & Alpha transparent)**
- ピッチブラック（#000000）の背景、加算合成およびアルファ透過をサポート。

## VJ Browser & Spout Setup
1. ChromeでVJ Browserを開く、または直接URLに `?layer=3&spout=1` を指定して起動。
2. Resolume Arena 7のソースとしてChrome To Spout / Spout Receiverを使用し、Layer 3にルーティング。
3. `?layer=3` パラメータにより背景が完全な透明となり、Resolume側で自在にオーバーレイ合成が可能。

## Keyboard & Mouse Controls
- **1 / 2 / 3**: カラーパレット切替 (Cyan/Magenta, Violet/Emerald, Gold/DeepBlue)
- **Space**: ドロップ・オーバードライブ（ブースト切替）
- **[ / ]**: BPM増減 (Shift併用で±10)
- **z / x**: 速度倍率変更 (x0.5 / x2.0)
- **r**: 状態リセット
- **ドラッグ**: カメラのオービット回転
- **ホイール**: ズームイン/アウト
- **c**: コントロールウィンドウの呼び出し

## URL Parameters
- `?layer=3`: 背景透過モードの有効化
- `?bpm=138`: 初期BPMの設定（デフォルト138）
- `?speed=1`: スピード倍率の設定
- `?hud=1`: 常時HUD表示
- `?spout=1`: Spout出力モード（UI/HUDを自動非表示）