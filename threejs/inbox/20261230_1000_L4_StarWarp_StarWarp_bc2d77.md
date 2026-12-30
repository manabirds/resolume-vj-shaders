# スターワープ (StarWarp / bc2d77)

## ビジュアルコンセプト
相対論的恒星光収差とブラックボディ放射温度スペクトル（青白い巨星から温かいアンバー色）を取り入れた、超高速ワープトンネル・ビジュアルです。静かな巡航速度からスペースキーのブーストにより、無数の星々が針状の光条（Velocitized Starlight Needles）へと引き伸ばされ、中央の消失点から視覚的ハイパースペースへと突き抜けます。

- **Target Resolume Layer**: Layer 4 (Main Visual Loop)
- **Coordinate System**: 3D Perspective Frustum Cylindrical-Radial Coordinates
- **Core Algorithm**: GPU Vertex-Extruded Velocity Streaks + Blackbody Kelvin Spectrum
- **16-Beat Seamless Loop**: 16拍で完全周期ループし、VJループとして継ぎ目なく動作します。

## VJ Browser / Spout 設定 & Layer 3 透過
- **Spout 直接出力**: `?spout=1` を指定すると HUD および余計な UI は一切描画されず、フルスクリーンのピュア映像として Spout 送出されます。
- **Resolume Layer 3 (Overlay)**: URL末尾に `?layer=3` を付与することで、背景が完全透過（Alpha=0）モードに切り替わります。
- **URL パラメータ例**:
  - 通常メイン再生: `index.html?bpm=138&speed=1`
  - 透過レイヤー & HUD 常時表示: `index.html?layer=3&hud=1`

## 操作ホットキー
| キー | 操作内容 |
|---|---|
| **Space** | ワープ・オーバードライブ（超加速ストリーク伸長）のトグル |
| **1 / 2 / 3** | カラーパレット切り替え (Cyan-Magenta / Violet-Emerald / Gold-DeepBlue) |
| **[ / ]** | BPM を -1 / +1 変更 (Shift押下で -10 / +10) |
| **x / z** | 再生速度を 2倍 / 0.5倍 に変更 (0.125x〜8.0x) |
| **r** | BPM (138) / 速度 (1.0x) / カメラオフセットのリセット |
| **マウスドラッグ** | カメラの周回回転 (Yaw / Pitch) |
| **マウスホイール** | カメラのズームイン / ズームアウト |
| **矢印キー** | 注視点 (Anchor) の XY 移動 (Shift + 上下で Z 移動) |
| **0** | カメラ周回・ズーム・注視点の即時リセット |
| **c** | 外部 VJ コントロールパネル (`control.html`) をポップアップ起動 |
