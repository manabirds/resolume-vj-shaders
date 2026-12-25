# PrismShard (プリズムシャード - 29d712)

## 概要
Toroidal Polar座標系とInstanced Frustum Scatteringをベースにした、トランスイベント向け超高品位WebGLビジュアルです。中央のセーフゾーンを取り囲むように楕円軌道を描くトランスペアレントなオクタイドロン（正八面体）のクリスタルシャード群が、周辺の環境光を鋭い幾何学エッジで屈折させながら美しく回転します。

## ターゲットレイヤー
- Resolume Arena 7: **Layer 3 (Overlay / Additive & Alpha transparent support)**
- WebGL背景透過モード（`?layer=3`）により、黒背景が完全に透明化され、Resolumeの合成レイヤーとして直感的に重ね合わせが可能です。

## VJブラウザ / Spout キャプチャ設定
- Chrome To Spout拡張機能を使用し、本HTMLをブラウザで表示させながらResolumeのSpoutソースとしてキャプチャしてください。
- 起動URLパラメータ: `?layer=3&bpm=138&speed=1`

## キーボードコントロール
- `1` / `2` / `3`: カラーパレット切り替え（Cyan/Magenta, Violet/Emerald, Gold/DeepBlue）
- `[` / `]`: BPMの減少 / 増加 (-1 / +1)
- Shift + `[` / `]`: BPMの減少 / 増加 (-10 / +10)
- `z` / `x`: スピード倍率の半減 / 倍増
- `Space`: ブーストオーバードライブ（一時的なモーション加速）
- `r`: BPM・スピード・カメラ位置のリセット
- `c`: コントロールウィンドウの表示

## マウスコントロール
- ドラッグ: カメラの回転（アングル調整）
- ホイール: ズームイン / アウト

## URL パラメータ
- `?bpm=138`: 初期BPMの設定
- `?speed=1.0`: 速度倍率の設定
- `?layer=3`: 背景透過モードの有効化
- `?hud=1`: 常時HUD表示
- `?spout=1`: Spout出力モード（HUDおよびUIの非表示）