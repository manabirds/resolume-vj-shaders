# RingGate_d27c13 (TorusPortalAperture)

## 概要 (Overview)
トランス音楽イベントやVJパフォーマンスに特化した、超高精細WebGL 3Dビジュアルです。ネストされた複数のトーラスリングが逆方向に回転し、中心のポータルへ向かって吸い込まれるような螺旋状のパーティクルを形成します。

## ターゲットレイヤー (Target Resolume Layer)
- **Layer 4**: メインビジュアルループ (Main Visual Loop)

## VJ Browser (Chrome To Spout) 設定
Resolume Arena 7へキャプチャする際、URLに `?layer=3` を付与することで背景が透明化(`alpha: true`)され、合成レイヤーとして最適に動作します。
- 例: `http://localhost:8080/index.html?layer=3`

## キーボード・マウス操作 (Controls)
- **1 / 2 / 3**: カラーパレットの切り替え (Cyan/Magenta, Violet/Emerald, Gold/DeepBlue)
- **Space**: スピード・オーバードライブ (一時的な倍速ブースト)
- **[ / ]**: BPMの増減 (-1 / +1)
- **Shift + [ / Shift + ]**: BPMの大幅増減 (-10 / +10)
- **z / x**: スピード倍率の半減 / 倍増
- **r**: 設定のリセット
- **マウスドラッグ**: カメラアングルのオービット回転
- **マウスホイール**: ズームイン・アウト
- **c**: コントロールウィンドウの呼び出し

## URLパラメータ (URL Parameters)
- `?bpm=138`: 初期BPMの設定
- `?speed=1.0`: 速度倍率の設定
- `?layer=3`: 透過背景モードの有効化
- `?hud=1`: HUD常時表示
- `?spout=1`: Spout出力モード (UI・HUDを完全非表示化)

## 16-beat Seamless Loop
すべての回転・アニメーション・パーティクル挙動は16ビート（138 BPM基準で約6.95秒）で完全にシームレスにループするように構築されており、VJのライブミックスにおいて不自然な繋ぎ目を発生させません。

## コントロールウィンドウ
独立したポップアップウィンドウ（`threejs/control.html` または 'c' キー）から、Spout出力画面を汚すことなく外部リモートコントロールが可能です。