# MegastructureGateCorridor

## Visual Concept
神殿・メガストラクチャー飛行「ゲートコリドー」は、ダークで重厚なメガストラクチャーの間を無限に疾走するトランス向けVJ映像です。極限まで切り詰められたシャドウと、エッジに走る鮮烈なネオン発光が生み出すコントラストが、フロアを圧倒的なサイバー空間へと誘います。

## Target Layer & Resolume Integration
- **Target Resolume Layer:** Layer 4 (Main Visual Loop)
- **Spout Capture:** VJ Browser (Chrome To Spout) を使用して Resolume Arena 7 に取り込みます。
- **Transparent Mode (?layer=3):** URLパラメータに `?layer=3` を付与することで背景を透過させ、合成レイヤーとして活用できます。

## Keyboard & Mouse Controls
- **1 / 2 / 3:** カラーパレット切り替え (Cyan/Magenta, Violet/Emerald, Gold/DeepBlue)
- **B:** 残像エフェクト (AfterimagePass) の有効/無効切り替え
- **Space:** ドロップ・オーバードライブ (速度バースト) の切り替え
- **[ / ]:** BPMの増減 (1単位、Shift併用で10単位)
- **x / z:** スピード倍率の倍加 / 半減
- **r:** BPM、スピード、カメラ位置のリセット
- **ドラッグ:** カメラアングル (ヨー/ピッチ) のオービット操作
- **ホイール:** ズームイン/アウト
- **矢印キー:** アンカー位置の移動 (Shift+上下で前後)
- **0:** カメラ・アンカーのリセット
- **c:** 外部コントロールウィンドウを開く

## URL Parameters
- `?bpm=138`: 初期BPMを指定
- `?speed=1.0`: 初期スピード倍率を指定
- `?layer=3`: 背景を透明にする
- `?hud=1`: HUD常時表示
- `?spout=1`: Spout出力モード (HUDおよびUIを非表示)

## Technical Architecture
- **16-Beat Seamless Loop:** すべてのアニメーションとループフェーズは16拍で完全に同期・循環し、シームレスなVJループを実現します。
- **InstancedMesh & Custom GLSL:** 多数の柱構造を `InstancedMesh` とカスタムGLSLシェーダーで描画し、60fpsの滑らかなパフォーマンスを維持します。
- **Anti-Whiteout:** ACES Filmic ToneMapping と厳格な露出・ブルーム調整により、画面全体が白飛びする現象を完全に防止しています。