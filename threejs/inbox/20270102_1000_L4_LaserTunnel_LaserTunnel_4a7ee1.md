# LaserTunnel_4a7ee1 - HelicalPolygonLaserLoom

## Visual Concept
十三本のカイラル状レーザー弦が、無限に深化する双曲線状の螺旋トンネルを形作り、交点ノードが白熱して発光します。漆黒のオイルフリックベースプレーンに、鏡面のようなコースティックラインが反射する、トランス向けハイエンドVJビジュアルです。

## Target Layer & VJ Integration
- **Target Layer**: Resolume Arena 7 - Layer 4 (Main Visual Loop)
- **VJ Browser Spout Setup**: `?layer=3` パラメータを付与することでWebGLRendererが背景透過(alpha: true)になり、ResolumeのSpoutキャプチャ機能を通して別レイヤーとの合成が可能です。

## Controls & Hotkeys
- **'1', '2', '3'**: カラーパレット切替 (Cyan/Magenta, Violet/Emerald, Gold/DeepBlue)
- **'B'**: アフターイメージ（残像）エフェクトの有効/無効切替
- **'Space'**: ドロップ・オーバードライブ（スピード2倍ブースト、トグル式）
- **'[' / ']'**: BPMの微調整 (-1 / +1)
- **Shift + '[' / ']'**: BPMの大幅調整 (-10 / +10)
- **'x' / 'z'**: 速度倍率の倍増 / 半減
- **'r'**: BPM、速度、カメラ位置のリセット
- **マウスドラッグ**: 視点オービット（ヨー／ピッチ）
- **マウスホイール**: ズームイン／アウト
- **矢印キー / '0'**: アンカー位置移動およびカメラリセット

## URL Parameters
- `?bpm=138`: 初期BPMを指定
- `?speed=1.0`: 初期スピード倍率を指定
- `?layer=3`: 背景透過モード（Spout用）
- `?hud=1`: 常時HUD表示モード
- `?spout=1`: Spout出力モード（UI・HUD完全非表示）

## 16-Beat Seamless Loop
ビジュアルおよびシェーダーの全アニメーションサイクルは16拍（16 Beats）で完全に同期・ループするように設計されており、BPMが変わってもシームレスなループを維持します。

## Control Window
アセット画面上で `c` キーを押すか、別ウィンドウで `threejs/control.html` を開くことで、独立したコントロールパネルからアセット切替、BPM、スピード、カメラなどをリモート操作できます（Spout出力時には自動で隠されます）。