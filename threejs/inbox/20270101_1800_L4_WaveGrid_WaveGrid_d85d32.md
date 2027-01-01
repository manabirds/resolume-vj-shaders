# ウェーブグリッド (WaveGrid / d85d32) - VJ Guide

## Visual Concept (トップグラフィック・アイソメトリック・メッシュ)
トランスイベント向けに最適化されたハイエンドなWebGL 3Dビジュアル。Standing-Wave Interference（定常波干渉）アルゴリズムに基づき、起伏に富んだアイソメトリックなワイヤーフレーム地形が有機的かつシンクロナイズドにうねります。ネオンに輝くリッジ（稜線）と暗い谷のコントラストが、ダーク・ドメインの美学を維持しながら重厚な空間を演出します。

## Target Layer
- **Resolume Arena 7**: `Layer 4` (Main Visual Loop)
- **Spout Integration**: Chrome to Spout 経由でのリアルタイムキャプチャに完全対応。

## VJ Browser & Spout Setup
1. Chrome等のブラウザで本HTMLを開きます。
2. 透過背景モードで出力する場合は URL パラメータに `?layer=3` を付与してください（例: `?layer=3&bpm=138`）。
3. Chrome to Spout 拡張機能 / アプリを用いて Resolume の Layer 4 に映像をルーティングします。
4. `?spout=1` を付与すると、HUDおよびUI要素が完全に非表示になり、純粋な映像出力を得られます。

## Keyboard & Mouse Controls
- **1 / 2 / 3**: カラーパレットの切り替え (Cyan/Magenta, Violet/Emerald, Gold/DeepBlue)
- **[ / ]**: BPMの増減 (-1 / +1)
- **x / z**: 再生速度の倍速 / 半速切り替え
- **Space**: ドロップ・オーバードライブ（一時的なスピード加速）
- **r**: 初期状態（BPM、スピード、カメラ位置）へのリセット
- **Mouse Drag**: カメラアングルのオービット回転
- **Mouse Wheel**: ズームイン / アウト
- **c**: 外部コントロールウィンドウの呼び出し（※別ウィンドウからのリモート操作に対応）

## URL Parameters
- `?bpm=138`: 初期BPMの設定
- `?speed=1.0`: 速度倍率の設定
- `?layer=3`: 透過背景モードの有効化
- `?hud=1`: 常時HUD表示
- `?spout=1`: Spout出力向けUI完全非表示モード

## 16-Beat Seamless Loop
本ビジュアルは16ビート（138BPM基準）の完全シームレス・ループ構造を採用しており、トラックの展開に同期した自然な循環モーションを保証します。