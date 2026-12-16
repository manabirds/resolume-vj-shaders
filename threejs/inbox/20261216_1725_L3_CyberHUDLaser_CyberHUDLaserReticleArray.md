# CyberHUDLaserReticleArray - VJ Visual Guide

## Visual Concept
サイバーHUD・レーザーマトリクス「レティクルアレイ」は、トランス音楽向けに特化した超高精細なSF・HUD・レーザー演出レイヤーです。中央に配置された精密なメインレティクルリングと、その周囲を公転する複数のサブレティクル、さらに極薄かつ鋭利なボリューメトリック・レーザープレーンが、暗黒の空間（Layer 3アルファ背景）に重層的に展開されます。中央40%はロゴやVJミキサーのレイヤー合成用に視覚的クリーンエリアを確保しつつ、外周部で緻密なサイバーグリッドが回転・脈動します。

## Target Resolume Layer
- **Layer 3 (Overlay / Additive & Alpha transparent support)**
- 推奨ブレンダーモード: `Add` または `Screen`、`Alpha` 透過合成。ピッチブラック背景を維持しつつ、レーザーとエッジのネオン発光のみを美しく重ね合わせます。

## VJ Browser (Chrome To Spout) Setup
1. VJ Browserで本HTMLを開きます。
2. URLパラメータに `?layer=3&spout=1` を付加することで、Spoutキャプチャモードが有効になり、HUDやローカルUIが自動非表示になります。
3. Resolume Arena 7のSources/Capturesから本ウィンドウをキャプチャし、Layer 3にルーティングします。

## Keyboard & Mouse Controls
- **1 / 2 / 3**: カラーパレット切替 (1: Cyan/Magenta, 2: Violet/Emerald, 3: Gold/DeepBlue)
- **B**: アフターイメージ (モーションブラー) トグル
- **Space**: ドロップ・オーバードライブ (スピード・発光ブースト)
- **[ / ]**: BPM増減 (Shift + `[` / `]` で±10)
- **x / z**: スピード倍率倍加 / 半減
- **r**: BPM、スピード、カメラ位置のリセット
- **0**: カメラのアンカー・ズームリセット
- **マウスドラッグ**: カメラの視点オービット (回転)
- **マウスホイール**: ズームイン / アウト
- **矢印キー**: アンカー位置の移動

## URL Parameters
- `?bpm=138`: 基準BPMの設定
- `?speed=1.0`: 速度倍率の指定
- `?layer=3`: 背景を透明化 (`alpha: true`)
- `?hud=1`: HUD常時表示
- `?spout=1`: Spoutキャプチャ向けUI完全非表示モード

## 16-Beat Seamless Loop
すべての回転、オシレーション、シェーダーアニメーションは16ビート（138 BPM基準で約6.96秒）で完全にシームレスにループするように設計されており、長時間のライブセットでもループの継ぎ目が一切発生しません。

## Popup Control Window
メイン画面で **`c`** キーを押すか、別ウィンドウで `threejs/control.html` を開くことで、離れた場所からでもアセットの切替、BPM、カラーパレット、エフェクトをリアルタイムに制御可能です。