# DataStreamTunnel_9e4fd7 (PhotonDashConduit)

## ビジュアルコンセプト (Visual Concept)
サイバー空間を疾走する光子ダッシュのデータストリームトンネルです。数千個の引き伸ばされた光の破片（ダッシュ粒子）が、円筒形のガイドレールに沿ってカメラに向かって高速で流れ込みます。ダークで硬質な空間と、ネオンカラーの緻密な発光コントラストがトランス楽曲の疾走感を視覚化します。

## ターゲットレイヤーとSpout連携 (Target Layer & Spout Setup)
- **Resolume Arena 7 ターゲット:** Layer 4 (Main Visual Loop)
- **VJ Browser (Chrome to Spout) 設定:** URL末尾に `?layer=3` を付与することで背景が完全な透明モード (`WebGLRenderer({ alpha: true })`) となり、Resolume側での合成がスムーズに行えます。例: `http://localhost:8080/DataStreamTunnel_9e4fd7?layer=3`

## キーボード・マウス操作 (Controls)
- **1 / 2 / 3:** カラーパレットの切り替え (Cyan/Magenta, Violet/Emerald, Gold/DeepBlue)
- **B:** アフターイメージ・トレイル効果のトグル
- **Space:** スピードオーバーードライブ（長押し／トグル加速）
- **[ / ]:** BPM調整 (-1 / +1)
- **Shift + [ / ] (あるいは `{` / `}`)**: BPM大幅調整 (-10 / +10)
- **x / z:** 速度倍率の倍加 / 半減 (0.125x ~ 8.0x)
- **r:** 初期状態へのリセット (BPM, 速度, カメラ位置)
- **マウスドラッグ:** カメラ視点のオービット回転 (Yaw / Pitch)
- **マウスホイール:** ズームイン・アウト
- **矢印キー:** アンカー位置の移動 (Shift + 上下でZ軸移動)
- **0:** カメラおよびアンカー位置のリセット

## URLパラメータ (URL Parameters)
- `?bpm=138`: 初期BPMの設定
- `?speed=1.0`: 速度倍率の設定
- `?layer=3`: 透過背景モードの有効化
- `?hud=1`: 常時HUD表示
- `?spout=1`: Spout出力モード（UI・ランチャー非表示）

## 16拍子シームレスループ (16-Beat Seamless Loop)
すべてのパーティクル運動、リングの鼓動、シェーダーのアニメーションは16拍子を基本サイクルとして完全にループするように構築されています。テンポやBPMを変更しても破綻のない美しい同期ループを維持します。

## 外部コントロールウィンドウ (Control Window)
画面上で **'c'** キーを押すか、`threejs/control.html` を開くことで、独立したコントローラーウィンドウからアセットの切り替えやBPM、パレット、カメラの遠隔操作を行うことが可能です。