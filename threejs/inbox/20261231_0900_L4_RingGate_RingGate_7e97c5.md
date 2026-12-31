# RingGate_7e97c5 (リングゲート) — TorsionApertureGate

## ビジュアルコンセプト
- **Concept**: `TorsionApertureGate`（ねじれ絞りゲート）
- **Coordinate System**: Concentric Toroidal Aperture（同心トロイダル開口構造）
- **Core Algorithm**: Nested Torus Rim-Shader with Helical Streamlines（多段面取りトーラスのレーザーエッジ・リムシェーダー＋螺旋流線インフロー）
- **Composition & Camera**: Head-On Axial Portal Alignment（軸上正面ポータル配置）
- **Motion Physics**: Counter-Rotating Viscous Spin with Inward Spiral Draw（粘性感のある逆回転スピン＋中心への螺旋吸引）

漆黒の開口部（throat-void）を取り囲む8層の面取り（beveled）トーラスカラーが、互いに異なる回転対称数（8 / 10 / 12 / 16）と逆回転方向でゆっくりと噛み合いながら回転し、ベベル稜線に鋭いエッジ発光（razor-rims）を走らせます。リング層の隙間からは18本の螺旋リボン流線と1500粒子のインフロー・ストリークが中心へ向かって吸い込まれ、中心の暗黒コアを保ったまま高コントラストなゲート空間を形成します。

---

## Resolume Arena 7 / VJ Browser (Chrome To Spout) セットアップ

- **ターゲットレイヤー**: **Layer 4 (Main Visual Loop)**
- **通常メインループ運用**:
  - URLそのまま（または `?bpm=138` など指定）で読み込み、黒背景＋`AfterimagePass`（軽量残像）および高閾値`UnrealBloomPass`（閾値 0.84 / 強度 0.42）で鋭いリム発光を描画します。
- **Layer 3 透過オーバーレイ運用（`?layer=3`）**:
  - URL末尾に `?layer=3` を付与すると `WebGLRenderer({ alpha: true })` の透過モードが有効になり、`AfterimagePass` / `UnrealBloomPass` をバイパスしてアルファチャンネル付きのクリーンなダイレクトレンダリングを行います。Spout経由でResolumeの上位レイヤーへそのまま合成可能です。
- **Spout本番出力モード（`?spout=1`）**:
  - `?spout=1` を付与すると、HUDおよびコントロールランチャーボタンが出力画面に一切表示されません。

---

## 16ビート・シームレスループ
- 基準テンポ 138 BPM・16ビート（`LOOP_BEATS = 16`）を1周期（`loopPhase: 0.0 -> 1.0`）として設計されています。
- 各リングは自身の回転対称数 `sym` に対し `±(2π / sym) * loopPhase` だけ回転するため、回転速度を `0.056〜0.113 rad/s` 以下の非常に落ち着いた速度に保ったまま、16ビート終了時に完全に元の位相へ戻るシームレスループを実現しています。
- 螺旋リボンおよび螺旋粒子も `loopPhase` 基準の位相計算でループするため、つなぎ目のない連続再生が可能です。

---

## URL パラメータ
| パラメータ | 説明 | 例 |
|---|---|---|
| `?bpm=` | 初期BPMを指定（60〜200、既定値 138） | `?bpm=140` |
| `?speed=` | 再生速度倍率を指定（0.125〜8、既定値 1） | `?speed=0.5` |
| `?layer=3` | 透過背景モードを有効化（Layer 3 オーバーレイ用） | `?layer=3` |
| `?hud=1` | BPM / 速度HUDを常時表示 | `?hud=1` |
| `?spout=1` | Spout出力モード（HUDおよびランチャーUIを完全非表示） | `?spout=1` |

---

## キーボード & マウス操作

### カラー / エフェクト / テンポ
- **`1` / `2` / `3`**: カラーパレット切替
  - `1`: Cyan / Magenta
  - `2`: Violet / Emerald
  - `3`: Gold / DeepBlue
- **`B`**: Afterimage トレイル（残像パス）の ON/OFF 切替（※ `?layer=3` 時は無効）
- **`Space`**: ドロップ・オーバードライブ（速度倍率ブースト）のトグル
- **`[` / `]`**: BPM を `-1` / `+1` 微調整（60〜200）
- **`Shift + [` (`{`) / `Shift + ]` (`}`）**: BPM を `-10` / `+10` 調整
- **`x` / `z`**: 再生速度を `×2` / `÷2`（0.125x〜8x）
- **`r`**: BPM・再生速度・カメラオフセットを初期状態へリセット

### カメラ操作
- **マウスドラッグ**: 視点のオービット（Yaw / Pitch オフセット）
- **マウスホイール**: ズーム調整（0.5x〜2.5x）
- **矢印キー (`←` `→` `↑` `↓`)**: カメラ注視点アンカーの XY 移動
- **`Shift + ↑` / `Shift + ↓`**: カメラ注視点アンカーの Z 前後移動
- **`0`**: カメラのアンカー・オービット・ズームをリセット

---

## ポップアップ・コントロールウィンドウ（遠隔操作）
- アセット画面上で **`c` キー** を押すか、`threejs/control.html` を別ウィンドウで開くと、BroadcastChannel（`vj-control`）経由でリアルタイム遠隔操作が可能です。
- アセット切り替え、パレット変更、BPM / 速度調整、Afterimage / Overdrive トグル、カメラ操作を別ウィンドウから行えるため、**VJ Browser (Chrome To Spout) でキャプチャしている本番画面に操作UIやマウスカーソルが映り込みません**。
- コントロールウィンドウが接続されている間、または `?spout=1` が指定されている間は、画面左下の簡易HUDも自動的に非表示になります。