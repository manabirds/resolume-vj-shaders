# CircuitBoardNodeNetwork VJ Visual Guide

## Visual Concept
サーキットボード「ノードネットワーク」(CircuitBoard NodeNetwork) はトランス音楽向けに特化した高密度な3DノードネットワークとサーキットパターンのWebGLビジュアルです。暗い背景と強烈なネオン発光のコントラストを活かし、Resolume Arenaでの合成に最適化されています。

## Target Layer
- **Layer 3 (Overlay / Additive & Alpha Transparent Support)**
- URLパラメータ `?layer=3` を付与することで背景が透明になり、Resolumeの加算合成レイヤーとして直接重ね合わせることが可能です。

## VJ Browser Spout Setup
Resolume Arena 7のSpoutキャプチャ機能を利用し、Chrome To SpoutなどのVJ Browser経由でリアルタイムに映像を取り込みます。`?spout=1` を指定するとHUDや不要なUIが非表示になります。

## Keyboard & Mouse Controls
- **1 / 2 / 3**: カラーパレットの切り替え (Cyan/Magenta, Violet/Emerald, Gold/DeepBlue)
- **B**: アフターイメージ(残像)エフェクトの有効/無効切り替え
- **Space**: スピードオーバーード(一時加速)
- **[ / ]**: BPMの増減 (-1 / +1)
- **x / z**: スピード倍率の倍加 / 半減
- **r**: BPM、スピード、カメラ位置のリセット
- **ドラッグ**: カメラのオービット回転 (視点移動)
- **ホイール**: ズームイン/アウト
- **矢印キー**: アンカー位置の移動
- **0**: カメラ・アンカーのリセット

## URL Parameters
- `?bpm=138`: 初期BPMの設定
- `?speed=1`: スピード倍率の設定
- `?layer=3`: 透過背景モードの有効化
- `?hud=1`: 常時HUD表示
- `?spout=1`: Spout出力用クリーンモード

## 16-Beat Seamless Loop
このアセットは16拍子（LOOP_BEATS = 16）の完全シームレスループを維持するように設計されており、BPMやスピードが変化してもループの整合性が保たれます。