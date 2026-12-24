# サイケデリック・万華鏡フラクタル「ロータスフラクタル」 (PsyKaleidoFractalLotusFractal)

トランス・レイヴ現場のメインビジュアル（Resolume Arena Layer 4）向けに開発された、幾何学的な蓮花（ロータス）フラクタルと鏡面折り畳み万華鏡（Kaleidoscope）シェーダーによる高品位WebGLビジュアルです。

## 構造とグラフィックス設計
- **ロータスフラクタル構造**: 1440個のInstancedMeshピラミッドポリヘドラを階層同心円状に配置し、花弁の展開・閉合を16拍周期で連続モジュレーション。
- **万華鏡ポストエフェクト & 色収差**: 6回対称鏡面リフレクションに加え、キックに呼応するRGBシフト（Chromatic Aberration）を適用。
- **暗部主導のハイコントラスト (Anti-Whiteout)**: 画面の過半数を深淵の漆黒に維持しつつ、ACESFilmicToneMappingと厳格なUnrealBloomPass設定により、極細のエッジと花芯のみが高輝度発光します。

## Resolume & VJ Browser セットアップ
1. **VJ Browser (Chrome To Spout)** で本HTMLをURL指定して起動。
2. **Layer 4（メインビジュアル）** のクリップとしてSpoutソースをアサイン。
3. **透過オーバーレイ（Layer 3）として使用する場合**:
   - URL末尾に `?layer=3` を付与することで背景が完全透過になり、残像（Afterimage）を自動でカットします。
   - 例: `http://localhost:8000/PsyKaleidoFractalLotusFractal.html?layer=3`

## URL パラメータ一覧
- `?bpm=138`: 基準BPM（デフォルト138）
- `?speed=1.0`: 再生速度倍率（0.125〜8.0）
- `?layer=3`: 背景透過モード（Spout Layer 3用）
- `?hud=1`: BPM/速度HUDを常時表示
- `?spout=1`: Spout配信用モード（HUDおよびポップアップ起動ボタンを自動非表示）

## 操作方法（キーボード・マウス）
- **カラーパレット切替**:
  - `1`: Cyber Cyan / Neon Magenta
  - `2`: Psychedelic Violet / Emerald
  - `3`: Golden Sun / Deep Ocean
- **VJエフェクト・速度**:
  - `Space`: ドロップ時オーバードライブ（速度ブースト）
  - `B`: 残像（Afterimage）のON/OFF
  - `[` / `]`: BPM -1 / +1 (Shift併用で -10 / +10)
  - `z` / `x`: 速度 0.5倍 / 2倍
  - `r`: BPM・速度・カメラオフセットのリセット
- **カメラ操作**:
  - **マウス左ドラッグ**: オービット回転（ヨー・ピッチ）
  - **マウスホイール**: ズームイン / ズームアウト
  - **矢印キー (↑↓←→)**: アンカー（注視点）のXY移動
  - **Shift + ↑ / ↓**: アンカーのZ軸（前後）移動
  - `0`: カメラ・アンカー位置のリセット
- **コントロールウィンドウ**:
  - `c` キーを押すことで別ウィンドウのコントローラーが起動し、Spout出力画面にUIを表示させることなくブラウザ間（BroadcastChannel）で遠隔制御が可能です。