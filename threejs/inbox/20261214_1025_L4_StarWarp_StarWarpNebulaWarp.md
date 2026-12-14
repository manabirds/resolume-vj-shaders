# StarWarp「ネビュラワープ」 (StarWarp / NebulaWarp)

トランス音楽イベントやVJパフォーマンスに特化した、超高精細WebGLビジュアルアセットです。ChromiumブラウザのSpoutキャプチャ機能（VJ Browser (Chrome To Spout)）を介して、Resolume Arena 7へダイレクトに出力することを前提に設計されています。

## ターゲットレイヤー
- **Layer 4 (Main Visual Loop)**: メインの空間ワープ・ループ背景ビジュアルとして最適です。

## 主な特徴
- 放射状に疾走するスターフィールドストリークと、微かにたなびくネビュラ（星雲）ワープの融合。
- 16ビート完全シームレスループ構造により、BPMに完全に同期した心地よい疾走感。
- 暗部をしっかりと引き締めたHDR調のダーク・ドミナント設計（ACES Filmic ToneMapping & UnrealBloomPass）。

## URL パラメータ
- `?bpm=138`: 基準BPMの設定（デフォルト: 138）
- `?speed=1.0`: 速度倍率の設定
- `?layer=3`: 背景透過モード（`alpha: true`）の有効化
- `?hud=1`: HUD常時表示
- `?spout=1`: Spout出力モード（UI・HUDの完全非表示）

## キーボードショートカット
- **1 / 2 / 3**: カラーパレット切替 (Cyan/Magenta, Violet/Emerald, Gold/DeepBlue)
- **B**: 殘像エフェクト (AfterimagePass) のON/OFF切替
- **Space**: スペース・オーバードライブ（スピード一時ブースト、押している間加速）
- **[ / ]**: BPM -1 / +1 (Shift+[ / Shift+] で -10 / +10)
- **z / x**: スピード倍率半分 / 倍増
- **r**: すべての状態（BPM、スピード、カメラ位置）をリセット
- **矢印キー**: カメラのアンカー（注視点中心）移動 (Shift + 上下でZ軸移動)
- **0**: カメラ位置・ズーム・アンカーのリセット
- **c**: 外部コントロールウィンドウを開く

## マウス操作
- **ドラッグ**: 視点のオービット回転
- **ホイール**: カメラのズームイン・アウト

## VJ Browser (Spout) セットアップ
1. ブラウザで本HTMLファイルを開き、必要に応じて `?layer=3&spout=1` などのパラメータを付与します。
2. VJ Browser / Chrome To Spoutを起動し、該当ウィンドウをSpoutテクスチャとしてキャプチャします。
3. Resolume Arena 7のLayer 4のソースとしてSpout入力先を指定し、合成モードを調整して使用します。