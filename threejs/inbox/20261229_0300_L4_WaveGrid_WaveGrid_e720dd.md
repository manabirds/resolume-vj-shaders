# WaveGrid (WaveGrid_e720dd)

## ビジュアルコンセプト / Visual Concept
トランス・テクノ向け Layer 4 (Main Visual Loop) 特化のウェーブグリッド映像生成ビジュアルです。高密度なワイヤフレーム地形が、リアルタイムに計算されるサイン波とシンプレックスノイズによりリズミカルに変形しながら、地平線の彼方へ向かって無限にスクロールします。クレスト（頂点）部分の発光とダークな谷間のコントラストにより、圧倒的な奥行きとサイバー空間の疾走感を演出します。

## VJ Browser / Resolume Spout 連携設定
- **レイヤー構成**: Resolume Arena 7 の **Layer 4 (Main Visual Loop)** としてアサイン想定。
- **Spoutキャプチャ**: VJ Browserで本URLを開き、Chrome To Spout / Spout Sender経由でResolumeへ入力します。
- **透過モード**: `?layer=3` パラメータを付与することで、背景をアルファ透過（WebGLRenderer alpha: true）させることが可能です。

## URL パラメータ一覧 / URL Parameters
- `?bpm=138` : 基準BPMの設定 (デフォルト: 138)
- `?speed=1.0` : 全体のアニメーション速度倍率 (デフォルト: 1.0)
- `?layer=3` : レイヤー3用アルファ透過モードの有効化
- `?hud=1` : 常時HUD表示
- `?spout=1` : Spout出力モード（HUDおよびUIを非表示）

## キーボードショートカット / Keyboard Controls
- **1 / 2 / 3**: カラーパレットの切り替え (Cyan/Magenta, Violet/Emerald, Gold/DeepBlue)
- **[ / ]**: BPMの増減 (-1 / +1)
- **Shift + [ / Shift + ]** (または `{` / `}`): BPMの大幅増減 (-10 / +10)
- **x / z**: 速度倍率 (speedMul) の倍速 / 半速切り替え
- **Space**: ドロップ・オーバードライブ（速度とキック変調のブースト切り替え）
- **r**: BPM、速度倍率、カメラ位置のリセット
- **Arrow Keys**: アンカー（注視点）の移動 (Shift + 上下でZ軸移動)
- **0**: カメラ・アンカー位置のリセット
- **c**: 独立したコントロールウィンドウの呼び出し

## マウス操作 / Mouse Controls
- **ドラッグ**: 視点のオービット回転 (Yaw / Pitch)
- **ホイール**: ズームイン / アウト

## 16拍子シームレスループ構造 / 16-Beat Seamless Loop
`LOOP_BEATS = 16` を基準に位相が完全同期しており、BPMに連動してグリッドのうねりやパーティクルのサイクルが寸分違わずループするため、DJセットのロングミックスやビートマッチングに完璧に追従します。