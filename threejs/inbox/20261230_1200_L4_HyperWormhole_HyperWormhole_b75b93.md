# HyperWormhole_b75b93 - Hyperbolic Vortex Throat

## 視覚コンセプト (Visual Concept)
無限に折り重なる位相の咽頭部が自己交差するクラインの壺状ジオメトリへとねじれ、粘性プラズマストリームが漆黒の中心空隙を取り囲む磁力線に沿って歪曲していく、圧倒的なトランス向け3Dビジュアルです。

## ターゲットレイヤーとVJブラウザ設定 (Target Layer & Spout Setup)
- **Resolume Arena 7**: **Layer 4** (メインビジュアルループ) または Layer 3 (透明背景合成用)
- **VJ Browser (Chrome to Spout)**: URLに `?layer=3` を付与することでWebGLRendererが透明背景モードになり、Resolumeでのオーバーレイ合成に最適化されます。また `?spout=1` を付与することでHUDやコントロールUIが完全非表示になり、Spoutキャプチャ専用の出力を得られます。

## キーボード & マウスコントロール (Keyboard & Mouse Controls)
- **1 / 2 / 3**: カラーパレットの切り替え (Cyan/Magenta, Violet/Emerald, Gold/DeepBlue)
- **B**: アフターイメージ(残像)エフェクトのON/OFF切り替え
- **Space**: ドロップ・オーバードライブ (一時的なスピード/強度のブースト)
- **[ / ]**: BPMの微調整 (-1 / +1)
- **Shift + [ / ] (または { / })**: BPMの大幅調整 (-10 / +10)
- **z / x**: 速度倍率の半減 / 倍増 (0.125x - 8.0x)
- **r**: BPM、速度、カメラ位置のリセット
- **マウスドラッグ**: 視点のオービット回転 (Yaw / Pitch)
- **マウスホイール**: ズームイン / アウト
- **c**: 独立したポップアップコントロールウィンドウを開く

## URLパラメータ (URL Parameters)
- `?bpm=138`: 初期BPMの設定
- `?speed=1.0`: 速度倍率の設定
- `?layer=3`: 透明背景モードの有効化
- `?hud=1`: HUDの常時表示
- `?spout=1`: Spout出力モード (UI・HUD完全非表示)

## 16拍子シームレスループ (16-Beat Seamless Loop)
すべての回転・アニメーション・パーティクル挙動は16拍子サイクル（138 BPM基準）に完全同期しており、継ぎ目のない完璧なループを実現しています。

## ポップアップコントロールウィンドウ (Popup Control Window)
資産ウィンドウ内で 'c' キーを押すか、`threejs/control.html` を開くことで、Spout出力画面を汚さずに独立したウィンドウからアセット切替やBPM・スピード・カメラをリアルタイム制御できます。