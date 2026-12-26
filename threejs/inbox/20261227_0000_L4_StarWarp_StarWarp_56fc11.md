# StarWarp_56fc11 - Hyperdrive Star Streak

トランス音楽イベント向けの高精細WebGLビジュアルアセットです。「VJ Browser (Chrome To Spout)」経由でResolume Arena 7のLayer 4 (Main Visual Loop)へ出力することを想定して設計されています。

## ビジュアルコンセプト
- **コンセプト名**: HyperdriveStarStreak
- **座標系**: Spherical Directional (球面方向)
- **コアアルゴリズム**: Radial Velocity Vector Extrusion (放射状速度ベクトル押出)
- **概要**: 多数の星屑ポイントが中央の消失点から外側へ向けて鋭いクロマチックストレーク（光条）に伸長し、超光速飛行（ワープ）を体感させるダイナミックな空間を構築します。

## Resolume / VJ Browser セットアップ
1. VJ Browserで本HTMLを開きます。
2. 透過背景モードで起動するにはURLパラメータに `?layer=3` を付加してください（例: `?layer=3&bpm=138`）。
3. Spout出力を有効にし、Resolume Arena 7のLayer 4にソースとしてアサインします。

## URLパラメータ
- `?bpm=138`: 基準BPMの設定 (60〜200)
- `?speed=1.0`: 速度倍率の設定
- `?layer=3`: 透過背景モードの有効化
- `?hud=1`: HUD常時表示
- `?spout=1`: Spout出力モード（UI・HUD非表示）

## キーボードショートカット
- **Space**: スペース・オーバードライブ（スピード2.5倍ブーストのON/OFF）
- **1 / 2 / 3**: カラーパレット切替 (Cyan/Magenta, Violet/Emerald, Gold/DeepBlue)
- **B**: アフターイメージ・トレイル表示切替
- **[ / ]**: BPMの増減 (-1 / +1)
- **Shift + [ / ] (または { / })**: BPMの大幅増減 (-10 / +10)
- **x / z**: スピード倍率の倍加 / 半減
- **r**: BPM・スピード・カメラ位置のリセット
- **矢印キー**: アンカー位置の移動 (Shift + 上下でZ軸移動)
- **0**: カメラ・アンカー位置のリセット
- **c**: コントロールウィンドウの呼び出し

## マウス操作
- **ドラッグ**: カメラのオービット回転 (ヨー / ピッチ)
- **スクロール**: ズームイン / アウト

## 16拍シームレスループ
138BPMを基準とした16拍（LOOP_BEATS = 16）の周期的演算により、いかなるタイミングでも完全に同期したシームレスなループを維持します。