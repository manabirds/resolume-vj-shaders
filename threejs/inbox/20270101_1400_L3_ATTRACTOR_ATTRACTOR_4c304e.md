# ATTRACTOR_4c304e - ストレンジ・アトラクター翼 (Strange Attractor Wings)

## ビジュアルコンセプト (Visual Concept)
相空間における相関的なアトラクターの軌道微分方程式（相沢アトラクター）をリアルタイムに事前統合・構築。対称的に左右へ拡張する翼状のワイヤーフレームおよびパーティクルリボンが、完全にクリアなアルファ透過背景のなかで美しく舞い踊ります。中央の垂直コリドー領域 (`abs(x) < 2.2`) は常にダークに保たれ、DJロゴや中央レイヤーの視認性を損ないません。

## ターゲットレイヤーとSpoutキャプチャ (Target Layer & Spout Setup)
- **Resolume Arena 7 ターゲットレイヤー**: Layer 3 (Overlay / Additive & Alpha transparent support)
- **VJ Browser (Chrome To Spout)**: URLに `?layer=3` を付与することで、背景が完全に透明化（`alpha: true`, `clearAlpha: 0`）され、Resolume側のオーバーレイ合成に最適化されます。
- **Spoutモード**: `?spout=1` を付与すると、HUDやランチャーボタンが非表示になり、純粋な映像出力専用モードになります。

## キーボード & マウスコントロール (Controls)
- **1 / 2 / 3**: カラーパレットの切り替え (Cyan/Sapphire/Magenta, Purple/Blue/Emerald, Gold/Red/Violet)
- **[ / ]**: BPMの増減 (-1 / +1)
- **Shift + [ / ] (または `{` / `}`)**: BPMの大幅増減 (-10 / +10)
- **z / x**: スピード倍率の半減 / 倍増 (0.125x ～ 8.0x)
- **Space**: ドロップ・オーバードライブ (一時的なモーションブースト)
- **r**: BPM、スピード、カメラ位置の初期化
- **ドラッグ**: カメラのオービュット回転
- **ホイール**: ズームイン / アウト

## URL パラメータ (URL Parameters)
- `?layer=3`: 透過アルファ背景を有効化
- `?bpm=138`: 初期BPMを指定 (デフォルト: 138)
- `?speed=1.0`: 速度倍率を指定
- `?hud=1`: 常時HUDを表示
- `?spout=1`: Spout出力用クリーンモード

## 16ビート シームレスループ (16-Beat Seamless Loop)
すべての回転・呼吸・ウェーブ運動は、138 BPM基準の16ビート（`LOOP_BEATS = 16`）で完璧にループするように数学的に設計されています。ループの継ぎ目がないため、長時間のトランスセットでもリズムが完全に同期し続けます。

## コントロールウィンドウ (Control Window)
アセットウィンドウ内で **'c'** キーを押すか、`threejs/control.html` を開くことで、別ウィンドウからBPM、スピード、パレットをリモート制御可能です（Spout出力画面には影響しません）。