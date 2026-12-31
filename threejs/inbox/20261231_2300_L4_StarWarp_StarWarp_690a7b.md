# StarWarp (Asset Slug: StarWarp_690a7b)

## Visual Concept
StarWarp は、トランス音楽のハイパーエネルギーな世界観に最適化された超高精度ハイパースペースワープ演出ビジュアルです。中央の消失点から放射状に広がる星間ストリーク（ベクトルストレーク）が、色温度の変化を伴いながら圧倒的なスピード感と深宇宙の没入感を生み出します。

## Target Layer & VJ Integration
- **Target Layer:** Resolume Arena 7 - Layer 4 (Main Visual Loop)
- **Spout Output Mode:** Google Chrome を使用した VJ Browser 経由での Spout キャプチャに対応。
- **Transparent Background (Layer 3/4 integration):** URL パラメータに `?layer=3` を付与することで、背景を透明にしてコンポジットすることが可能です。

## Controls & Keyboard Shortcuts
- **1 / 2 / 3:** カラーパレットの切り替え (Cyan/Magenta, Violet/Emerald, Gold/DeepBlue)
- **Space (長押し/トグル):** スペース・オーバードライブ（ワープスピード 3倍ブースト）
- **[ / ]:** BPM 微調整 (-1 / +1)
- **Shift + [ / ] (キー入力 `{` / `}`):** BPM 大幅調整 (-10 / +10)
- **x / z:** スピード倍率 2倍増幅 / 半減
- **r:** すべての状態（BPM、スピード、カメラアングル）を初期値にリセット
- **c:** コントロールウィンドウの呼び出し

## Mouse & Camera Controls
- **ドラッグ:** 視点アングルのオービット回転 (Yaw / Pitch)
- **ホイール:** ズームイン / アウト (0.5x ～ 2.5x)

## URL Parameters
- `?bpm=138`: 初期BPMの設定 (デフォルト: 138)
- `?speed=1.0`: 速度倍率の設定
- `?layer=3`: 背景アルファ透過モードの有効化
- `?hud=1`: 常時 HUD 表示
- `?spout=1`: Spout 出力最適化モード（HUD・ランチャーの完全非表示）

## 16-Beat Seamless Loop
すべてのパーティクルアニメーションと時間変動uniformは、138 BPM基準の 16ビート周期（Loop Beats = 16）で完全なシームレスループを描くよう数学的に同期されています。