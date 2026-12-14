# CircuitBoardChipGrid (サーキットボード「チップグリッド」)

## Visual Concept
エレクトロニカ・トランス向けに最適化した、高密度なサーキットボードとチップグリッドの3Dビジュアルです。規則正しく並んだチップ群の間を直角にルーティングされた配線トレースと、その上を明滅しながら疾走するデータパルスが特徴です。

## Target Resolume Layer
- **Layer 3 (Overlay / Additive & Alpha transparent support)**: `?layer=3` パラメータを指定することで背景が完全透過になり、Resolume Arena 7 のレイヤー合成に最適化されます。

## VJ Browser Spout Setup
Chrome To Spout (VJ Browser) を使用してレンダリング画面を Spout テクスチャとしてキャプチャし、Resolume Arena の入力ソースとして利用します。
- URL 例: `http://localhost:3000/index.html?layer=3&spout=1`

## Keyboard & Mouse Controls
- **1 / 2 / 3**: カラーパレットの切り替え (Cyan/Magenta, Violet/Emerald, Gold/DeepBlue)
- **B**: 残像効果 (Afterimage) の有効/無効切り替え
- **Space**: スピード・オーバードライブ（ブースト）のトグル
- **[ / ]**: BPM の減算 / 加算 (Shift + [ / ] で ±10)
- **x / z**: 再生速度 (speedMul) の倍増 / 半減
- **r**: BPM、速度、カメラ位置のリセット
- **マウスドラッグ**: カメラのオービット回転 (Yaw / Pitch)
- **マウスホイール**: カメラのズームイン / アウト
- **矢印キー**: アンカー（注視点）の移動 (Shift + 上/下で Z 軸移動)
- **0**: カメラ位置・アンカーのリセット
- **c**: 外部コントロールウィンドウのオープン

## URL Parameters
- `?bpm=138`: 初期BPMの設定
- `?speed=1`: 速度倍率の設定
- `?layer=3`: 透過背景モードの有効化
- `?hud=1`: 常時HUD表示
- `?spout=1`: Spout出力モード（UI・HUDの非表示）

## 16-Beat Seamless Loop
ビジュアル全体およびアニメーションは 138 BPM 基準の 16 ビートで完全にシームレスループするように構築されています。