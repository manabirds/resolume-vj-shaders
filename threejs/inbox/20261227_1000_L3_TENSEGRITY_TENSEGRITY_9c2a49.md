# TENSEGRITY (浮遊張力均衡彫刻) - Layer 3 VJ Visuals

## 概要 (Visual Concept)
トレスグリティー（Tensegrity）構造の原理に基づき、剛性圧縮ストラット（圧縮材）と、緊張力によって空間に浮遊する発光テンションケーブル（張力材）のダイナミックな均衡を表現した、ウルトラハイエンドWebGLビジュアルです。

## ターゲットレイヤー (Target Layer)
- **Resolume Arena 7 Layer 3 (Overlay / Additive & Alpha transparent support)**
- `?layer=3` パラメータ（またはデフォルト）により、完全に透明な背景（Alpha: true）でレンダリングされ、Resolumeの合成モード（Additive / Screen）と完璧に調和します。

## VJ Browser / Spout キャプチャ設定
1. VJ Browser (Chrome to Spout) を起動します。
2. URLに `?layer=3&spout=1` を付与して読み込みます（例: `http://localhost:3000/index.html?layer=3&spout=1`）。
3. Resolume Arena 7 のキャプチャソースとしてブラウザーウィンドウを指定し、Layer 3 にアサインします。

## キーボード・マウス操作 (Controls)
- **1 / 2 / 3**: カラーパレットの切り替え（Cyan/Magenta, Violet/Emerald, Gold/DeepBlue）
- **B**: トレイル・エフェクトの切り替え
- **Space**: スピード・オーバードライブ（ブースト）のON/OFF
- **[ / ]**: BPMの増減（Shiftキー併用で±10）
- **z / x**: スピード倍率の縮小・拡大 (x0.5 / x2.0)
- **r**: 設定のリセット（BPM、スピード、カメラ位置）
- **矢印キー**: アンカー（注視点）の移動 (Shift+上下でZ軸移動)
- **0**: カメラ・アンカー位置のリセット
- **マウスドラッグ**: カメラのオービット回転
- **マウスホイール**: ズームイン・アウト
- **c**: コントロールウィンドウの呼び出し（独立したポップアップからリモート操作可能）

## URLパラメータ
- `?bpm=138`: 基準BPMの設定 (60〜200)
- `?speed=1.0`: スピード倍率の設定
- `?layer=3`: 透過背景レイヤーモードの有効化
- `?hud=1`: HUD常時表示
- `?spout=1`: Spout出力モード（HUDおよびUIの自動非表示）

## 16拍子シームレスループ
本ビジュアルは138 BPM基準の16拍子（LOOP_BEATS = 16）で完全に同期したループサイクルを描き、常に自然な起伏と位相の還流を維持します。