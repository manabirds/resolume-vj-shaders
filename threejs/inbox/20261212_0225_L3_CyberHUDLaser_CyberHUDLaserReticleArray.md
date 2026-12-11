# CyberHUDLaserReticleArray - VJ Visual Guide

## ビジュアルコンセプト
サイバーHUD・レーザーマトリクス「レティクルアレイ」は、トランス音楽の疾走感とサイバーパンク美学を融合させた超高精細なWebGLビジュアルです。
中央40%のクリーンな余白を確保しつつ、外周に配置された複数の小型レティクル軌道と極薄のレーザー平面が精密に連動します。

## レイヤー・Spout出力設定 (Resolume Arena 7)
- **対象レイヤー**: Layer 3 (Overlay / Additive & Alpha transparent support)
- **URLパラメータ**: `?layer=3` を付与することで背景が完全に透明化 (`alpha: true`) になり、Resolume側で加算合成（Additive）やアルファ合成として直接重ねることが可能です。
- **VJ Browser (Chrome to Spout)**: ブラウザ画面をSpout経由でResolumeにキャプチャして使用します。

## キーボードコントロール
- **1 / 2 / 3**: カラーパレット切替 (Cyan/Magenta, Violet/Emerald, Gold/DeepBlue)
- **B**: 残像エフェクト (AfterimagePass) のON/OFF
- **Space (長押し/トグル)**: オーバードライブ加速 (スピード2倍)
- **[ / ]**: BPM増減 (±1 BPM)
- **Shift + [ / ] (または { / })**: BPM大幅増減 (±10 BPM)
- **X / Z**: スピード倍率 2倍 / 0.5倍
- **R**: BPM、スピード、カメラ位置のリセット
- **方向キー**: アンカー（中心点）のXY移動（Shift同時押しでZ前後移動）
- **0**: カメラ・アンカー位置のリセット

## マウスコントロール
- **ドラッグ**: 視点の回転 (Yaw / Pitch)
- **ホイール**: ズームイン / アウト (0.5x ～ 2.5x)

## URLパラメータ
- `?bpm=138`: 初期BPMの設定（デフォルト: 138）
- `?speed=1.0`: 速度倍率の設定
- `?layer=3`: 背景透過モードの有効化
- `?hud=1`: 常時HUD表示モード

## シームレスループ仕様
16ビート（LOOP_BEATS = 16）を1周期とする完全なシンクロナイズド・ループ構造になっており、BPMやスピードを変更しても位相がズレることなく完璧に同期し続けます。