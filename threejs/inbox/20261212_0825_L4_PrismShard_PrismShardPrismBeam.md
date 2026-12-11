# PrismShard - PrismBeam (VJ Visual Guide)

## Visual Concept & Architecture
PrismShard「PrismBeam」は、トランス音楽のエネルギーと同期して浮遊・回転する結晶シャードと、中央の巨大なプリズムから放射されるスペクトルビーム群を特徴とするハイエンドWebGLビジュアルです。
- **Resolume Layer Target**: Layer 4 (Main Visual Loop)
- **Spout Capture Integration**: `?layer=3` をURLパラメータに付与することで透過背景モードに切り替わり、Resolume側での合成に最適化されます。

## VJ Browser & Spout Setup
Chrome (またはVJ Browser) で本HTMLを開き、Spout/SyphonサーバーとしてResolume Arena 7に取り込みます。
- 背景を透過して合成する場合: `http://localhost/path/to/index.html?layer=3`

## Controls & Keyboard Hotkeys
- **1, 2, 3**: カラーパレットの切り替え (1: Cyan/Magenta, 2: Violet/Emerald, 3: Gold/DeepBlue)
- **B**:残像エフェクト (AfterimagePass) のON/OFF
- **Space**: ドロップ・オーバードライブ (演出のスピードとキック強度を一時的にブースト)
- **[ / ]**: BPMの増減 (±1)
- **Shift + [ / ] (`{` / `}`)**: BPMの高速増減 (±10)
- **x / z**: 再生スピードの倍加 / 半減
- **r**: すべての設定（BPM・スピード・カメラ位置）をデフォルトにリセット
- **0**: カメラのアンカーとズームをリセット
- **矢印キー**: カメラの注視点 (Anchor) を上下左右に移動
- **マウドラッグ**: カメラのオービット回転
- **マウスホイール**: カメラのズームイン・アウト

## URL Parameters
- `?bpm=138`: 初期BPMの設定 (デフォルト: 138)
- `?speed=1.0`: 再生スピード倍率の設定
- `?layer=3`: 透過背景モードの有効化
- `?hud=1`: 常時HUD表示

## 16-Beat Seamless Loop
すべての回転・モーションは16拍 (LOOP_BEATS = 16) のサイクルで完全に同期・ループするように設計されており、VJプレイ中のシームレスなループ素材としてそのまま活用できます。