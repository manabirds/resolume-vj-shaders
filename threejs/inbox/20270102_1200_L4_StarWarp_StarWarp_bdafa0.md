# StarWarp (StarWarp_bdafa0)

## Visual Concept
StarWarp はトランス音楽イベント向けのハイエンドな WebGL ビジュアルです。Log-polar 座標系を用いたドメインワーピングにより、吸光影（Accretion Shadow）に向かって吸い込まれるような対数螺旋状の星雲ストリーム（LogarithmicSpiralNebulaStream）を構築します。多色な光の粒子が磁気渦電流に沿って流れるような、深みのあるダークベースの空間をレンダリングします。

## Target Layer & VJ Integration
- **Target Layer**: Resolume Arena 7 - Layer 4 (Main Visual Loop)
- **Spout Capture**: Chrome to Spout 経由で Resolume に映像を入力する場合は、URL パラメータ `?layer=3` を付与することで背景が透明化 (`alpha: true`) されます。

## Controls & Keyboard Shortcuts
- **1, 2, 3**: カラーパレットの切り替え (Gold/Warm Grey, Cyan/Magenta, Violet/Emerald)
- **Space**: スピードのブースト (2.5倍速オーバードライブ、押しっぱなしまたはトグル)
- **[ / ]**: BPM の減算 / 加算 (Shift + `[` / `]` で ±10)
- **x / z**: 速度倍率 (speedMul) の 2倍 / 1/2 倍
- **r**: すべての設定（BPM、スピード、カメラ位置）をデフォルトにリセット
- **Mouse Drag**: カメラのアングル（Yaw / Pitch）をオービット回転
- **Mouse Wheel**: ズームイン / アウト
- **Arrow Keys**: アンカー（注視点）の XY 移動
- **0**: アンカーおよびカメラ位置のリセット

## URL Parameters
- `?bpm=138`: 基準 BPM の指定 (デフォルト: 138)
- `?speed=1.0`: 速度倍率の初期値
- `?layer=3`: 透過背景モードの有効化
- `?hud=1`: 常時 HUD 表示
- `?spout=1`: Spout 出力モード (HUD やランチャーの非表示)

## 16-Beat Seamless Loop
本アセットは 16 ビート（138 BPM 基準で約 6.95 秒）の完全シームレスループ構造を維持しており、DJ ミックスや Resolume のループクリップとしても完璧に同期します。