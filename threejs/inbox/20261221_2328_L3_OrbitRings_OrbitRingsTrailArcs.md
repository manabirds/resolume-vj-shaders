## オービットリング「トレイルアーク」 (OrbitRings / TrailArcs)

### 視覚コンセプト (Visual Concept)
Trance / Psytrance イベントのメインビジュアルおよびオーバーレイレイヤー向けに設計された3D軌道リングアーキテクチャです。
同心円状・立体的に重なり合う14本のオービットリング上を、彗星のような光の尾（トレイルアーク）と高輝度サテライトノードが滑らかに周回・歳差運動（プレセッション）します。
画面中央はクリーンに保たれており、奥行き感のあるエレガントな光のリング領域がダイナミックに脈動します。

---

### Resolume Layer 3 Overlay 設定 Guide
- **透明背景サポート**: URLパラメータに `?layer=3` を付与することで、WebGLレンダラーがアルファ透明モード（`alpha: true`, `clearAlpha: 0`）で起動します。
- **Resolume Arena 7 連携**: VJ Browser (Chrome To Spout) から Spout / NDI 経由で Resolume Arena 7 の **Layer 3 (Add / Alpha Blend)** にアサインしてレイヤー重ね合わせが可能です。
- **アフターイメージ調整**: Layer 3 モード時は軌道が蓄積して真っ白になるのを防ぐためアフターイメージが自動的にオフ（damp=0）になります。

---

### キーボード＆マウス操作 (VJ Controls)

| 操作 | 機能 | 説明 |
|---|---|---|
| **1** | Palette 1 | Cyan / Magenta (デフォルト Trance カラー) |
| **2** | Palette 2 | Violet / Emerald (Cyberpunk / Psytrance) |
| **3** | Palette 3 | Gold / Deep Blue (Euphoric Golden Trance) |
| **B** | Afterimage Toggle | 殘像トール効果のオン/オフ切り替え |
| **Space** | Drop Overdrive | ドロップ時のオーバードライブ（速度・輝度ブースト） |
| **[ / ]** | BPM - / + 1 | BPMを1単位で調整 (60〜200) |
| **Shift + [ / ]** (`{ / }`) | BPM - / + 10 | BPMを10単位で大きく調整 |
| **X / Z** | Speed x2 / /2 | アニメーション速度の倍率切り替え (0.125x〜8.0x) |
| **R** | Reset All | BPM・速度・カメラ位置をデフォルトにリセット |
| **ドラッグ** | Orbit Camera | カメラの視点角度（Yaw / Pitch）操作 |
| **ホイール** | Zoom In / Out | カメラ距離調整 (0.5x〜2.5x) |
| **矢印キー** | Move Anchor | アンカー位置のXY移動 (Shift+上下でZ軸移動) |
| **0** | Reset Camera | カメラの回転・ズーム・アンカー位置をリセット |
| **C** | Control Window | 分離型VJコントローラーウィンドウを開く |

---

### URL パラメータ設定
- `?layer=3`: レイヤー3用の透明背景モードを有効化
- `?bpm=138`: 初期BPMを指定 (デフォルト 138)
- `?speed=1.0`: 初期アニメーション速度倍率を指定
- `?hud=1`: HUD（BPM/速度情報）を常時表示
- `?spout=1`: Spout出力用モード（UIを完全非表示化）

---

### シームレスループ & コントロールウィンドウ連携
16ビート（138 BPM時 約6.95秒）で完全に一周して初期状態に復帰するループ構造を採用しています。
'C' キーを押すか `threejs/control.html` を開くことで、本画面の描画を汚すことなく外部ウィンドウからBPM・パレット・カメラ・ドロップブーストをリモート制御可能です。