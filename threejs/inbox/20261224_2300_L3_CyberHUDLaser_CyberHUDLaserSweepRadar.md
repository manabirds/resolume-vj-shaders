# CyberHUDLaserSweepRadar

## Visual Concept
サイバーHUD・レーザーマトリクス「スイープレーダー」は、トランス音楽イベントやライブVJパフォーマンスに向けて設計された、超高精細かつダーク＆シャープなWebGLビジュアルです。中央の40%エリアを完全にクリア（黒）に保ち、周囲に精密なHUDレティクル、同心円、ティックマーク、およびボリューメトリックなレーダー回転スキャンビームを配置しています。

## Target Layer & VJ Capture Setup
- **Target Resolume Layer**: Layer 3 (Overlay / Additive & Alpha transparent support)
- **Spout Capture (Chrome to Spout)**: VJ Browserで本アセットを開き、URLパラメータに `?layer=3&spout=1` を付与することで、背景を完全透過（Alpha transparent）にして Resolume Arena 7 の Layer 3 に入力できます。
- **Dark-Dominant Engineering**: 画面全体の50%以上をディープブラックに維持し、高コントラストで焼き付くようなネオン発光とシャープなエッジを実現。Bloomの閾値を高く設定しているため、不自然な画面全体のホワイトアウトを防ぎます。

## Keyboard & Mouse Controls
- **1, 2, 3**: カラーパレットの切り替え (1: Cyan/Magenta, 2: Violet/Emerald, 3: Gold/DeepBlue)
- **B**: アフターイメージ（残像トレイル）エフェクトのON/OFF切り替え
- **Space (長押し)**: ドロップ・オーバードライブ（スピード2倍増幅）
- **[ / ]**: BPMの微調整 (-1 / +1)
- **Shift + [ / ] ({{ / }})**: BPMの大幅調整 (-10 / +10)
- **z / x**: スピード倍率の半減 / 倍増 (0.125x ～ 8.0x)
- **r**: すべての設定（BPM、スピード、カメラ位置）をデフォルトにリセット
- **0**: カメラのアンカー・ズームをリセット
- **マウスドラッグ**: ビューのオービット回転（ヨー / ピッチ）
- **マウスホイール**: ズームイン / ズームアウト (0.5x ～ 2.5x)
- **矢印キー**: アンカー（注視点）のXY平面移動

## URL Parameters
- `?bpm=138`: 基準BPMの設定 (デフォルト: 138)
- `?speed=1.0`: 速度倍率の指定
- `?layer=3`: 背景透過モードの有効化
- `?hud=1`: 常時HUD表示
- `?spout=1`: Spout出力モード（UI・HUDを非表示化）

## 16-Beat Seamless Loop
すべての回転、スキャン位相、オシレーションは16ビート（LOOP_BEATS = 16）の正確な整数サイクルでループするように設計されており、生配信やクラブのロングセットでも継ぎ目のない完全な同期ループを実現します。

## Popup Control Window
アセットウィンドウ上で `c` キーを押すか、付属の `threejs/control.html` を開くことで、独立したコントロールポップアップウィンドウを呼び出すことができます。Spout出力画面にUIが映り込むことなく、別ウィンドウからリアルタイムにBPMやパレット、カメラを制御可能です。