# TENSEGRITY_8c7ea1 - Trance VJ Visuals

浮遊張力均衡彫刻 (Tensegrity Kinetic Sculpture) をテーマにした、トランス音楽イベント向け高精度WebGLビジュアル。硬い圧縮ストラット（棒）が接触せずに浮遊し、発光する張力ケーブル（ワイヤー）によって動的均衡を保つ構造を表現。

## Resolume Arena 7 連携 (Layer 3)
- **Target Layer**: Layer 3 (Overlay / Additive & Alpha transparent support)
- **URL Parameter**: `?layer=3` を付与することで背景が完全透過 (`alpha: true`) となり、Resolume側での合成に最適化されます。
- **Spout Capture**: VJ Browser (Chrome To Spout) を用いてキャプチャし、Resolumeのアドバンスド・スクリーンやレイヤーエフェクトと組み合わせて使用。

## キーボードショートカット
- **1 / 2 / 3**: カラーパレットの切り替え (Cyan/Violet, Emerald/Blue, Gold/Amber)
- **B**: 残像・トレイル効果の切り替え
- **Space**: スピード・オーバードライブ（一時的な倍速ブースト）のON/OFF
- **[ / ]**: BPMの増減 (-1 / +1)
- **Shift + [ / ]**: BPMの大幅増減 (-10 / +10)
- **z / x**: 速度倍率の半減 / 倍増 (0.125x - 8.0x)
- **r**: すべての設定（BPM、速度、カメラ位置）をデフォルトにリセット
- **矢印キー**: アンカー位置（注視点）の移動（Shift同時押しで前後移動）
- **0**: カメラおよびアンカー位置のリセット
- **C**: コントロールウィンドウの表示

## URL パラメータ
- `?bpm=138`: 基準BPMの設定 (デフォルト: 138)
- `?speed=1.0`: 速度倍率の設定
- `?layer=3`: 透過背景モードの有効化
- `?hud=1`: HUD常時表示
- `?spout=1`: Spout出力モード（UI・HUD完全非表示）

## 16-beat Seamless Loop
すべての回転・振動・パーティクル挙動は16拍（138BPM基準）の完全なシームレスループサイクルに同期しており、ビジュアルの破綻なく無限ループします。