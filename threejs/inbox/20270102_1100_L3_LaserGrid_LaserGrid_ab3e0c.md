# LaserGrid_ab3e0c - Hyperbolic Laser Lattice

## 概要 (Overview)
LaserGrid_ab3e0c は、トランス音楽イベント向けの極上のWebGLビジュアルです。双曲ポアンカレ座標系に着想を得た非対称レーザーグリッド床面・天井面が、オフセットされた消失点へ向かって収束し、リズミカルなシアン/ネオンビームを放ちます。Resolume Arena 7 などのVJソフトウェアへのインテグレーション（Spout / Layer 3 Additive）に最適化されています。

## ターゲットレイヤー (Target Layer)
- **Resolume Layer 3**: オーバーレイ / 加算合成 (Additive) およびアルファ透過に対応。黒背景を完全に透過し、発光するエッジとレーザーグリッドのみが既存の映像に重畳されます。

## VJ Browser / Spout キャプチャ設定
1. Chrome で本HTMLを開きます (?layer=3 がデフォルト有効)。
2. VJ Browser (Chrome to Spout) を起動し、該当ウィンドウを Spout テクスチャとしてキャプチャします。
3. Resolume Arena 7 の Layer 3 にソースとしてアサインし、合成モードを **Add** もしくは **Screen** に設定します。

## キーボード操作 (Keyboard Controls)
- **1 / 2 / 3**: カラーパレットの切り替え (Cyan/Magenta, Violet/Emerald, Gold/DeepBlue)
- **Space**: ドロップオーバードライブ (速度1.8倍ブースト、トグル)
- **[ / ]**: BPM の微調整 (-1 / +1)
- **Shift + [ / ] (または { / })**: BPM の大幅調整 (-10 / +10)
- **x / z**: 速度倍率 (Speed Multiplier) の倍増 / 半減
- **r**: すべての設定（BPM・速度・カメラ位置）をデフォルトにリセット
- **0**: カメラのアンカー・ズーム位置をリセット
- **矢印キー (Arrow Keys)**: カメラの注視点 (Anchor) をXY平面で移動

## マウス操作 (Mouse Controls)
- **ドラッグ (Drag)**: 視点オービット (Yaw / Pitch 回転)
- **ホイール (Wheel)**: カメラズームイン・アウト (距離スケール変更)

## URL パラメータ (URL Parameters)
- `?bpm=138`: 初期BPMを指定 (デフォルト: 138)
- `?speed=1.0`: 速度倍率を指定
- `?layer=3`: 背景透過アルファモードの有効化
- `?hud=1`: HUD常時表示モード
- `?spout=1`: Spout出力モード（UI・HUDの非表示）

## 16-beat Seamless Loop
16ビート（138 BPM基準）の完全なシームレスループ構造を持ち、ループフェーズごとにすべてのジオメトリ変形および波形運動が滑らかに同期・循環します。