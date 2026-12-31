# HexTunnel_f7e106 - ヘックストンネル

## Visual Concept
HexTunnel_f7e106 は、サイリウムカラーに輝くハニカム（六角形）セル構造の無限回廊を直進する、トランス向けハイエンドWebGLビジュアルです。深遠なディープフォグ、厳密に同期された16ビートのシームレスサイクル、およびシャープなモノクロームエッジライティングが、Resolume Arena 7 への出力において圧倒的な没入感をもたらします。

## Target Resolume Layer
- **Layer 4 (Main Visual Loop)** または **Layer 3 (Transparent Overlay Mode)** に最適化されています。

## VJ Browser / Spout Capture Setup
1. Chrome または専用の VJ Browser でこのHTMLを開きます。
2. URLパラメータに `?layer=3` を付与することで、背景が透明化され Resolume 側での合成が容易になります（例: `?layer=3&bpm=138`）。
3. Spout Sender プラグイン等を経由して Resolume Arena 7 の映像入力ソースとしてキャプチャします。

## Keyboard & Mouse Controls
- **1, 2, 3**: カラーパレットの切り替え (Gold/Dark, Cyan/Magenta, Violet/Emerald)
- **B**: 残像・エフェクトの切り替え
- **Space**: スピードオーバードライブ (ブースト) のトグル
- **[ / ]**: BPM の微調整 (-1 / +1)
- **Shift + [ / ] (または { / })**: BPM の大幅調整 (-10 / +10)
- **z / x**: スピード倍率の半減 / 倍増
- **r**: デフォルト設定へリセット
- **0**: カメラ位置・アンカーのリセット
- **矢印キー**: アンカー位置の移動 (XY平面)
- **マウスドラッグ**: 視点のヨー・ピッチ回転
- **マウスホイール**: ズームイン・アウト

## URL Parameters
- `?bpm=138`: 初期BPMの設定
- `?speed=1`: 初期スピード倍率の設定
- `?layer=3`: 透過背景モードの有効化
- `?hud=1`: HUD常時表示
- `?spout=1`: Spout出力モード（UI・HUDを完全非表示）

## 16-Beat Seamless Loop
すべてのカメラワーク、パーティクル循環、およびアニメーション位相は、138 BPM 基準の 16 ビート（LOOP_BEATS = 16）で完全にループするように計算されており、継ぎ目のない VJ クリップループを実現します。

## Control Window Runtime
独立したポップアップコントローラー（`threejs/control.html` またはアセットウィンドウ内で `c` キー押下）からのリモート制御に対応しており、Spout出力画面を汚すことなく、別ウィンドウからBPMやパレット、スピードをリアルタイムに操作可能です。