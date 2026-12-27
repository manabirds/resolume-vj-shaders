# RingGate_3ee044 (HelicalToroidPortal) 運用ガイド

## ビジュアルコンセプト
- **テーマ**: リングゲート (`RingGate_3ee044` / `HelicalToroidPortal`)
- **ターゲットレイヤー**: Resolume Arena 7 **Layer 4 (Main Visual Loop)**
- **構造と演出**:
  - **Toroidal Helical Aperture**: 少し低い仰角とチルト角から、12層の入れ子トーラスと576個の放射状フィンセグメント、2本の求心Catmull-Rom外周レールが織りなすモニュメンタルなゲートを捉えます。
  - **Segmented Emissive Torus Array**: 各トーラスの本体は極めて暗い黒曜石トーンに抑え、鋭利なFresnelリムとらせん状に走るエミッシブ・フィラメントのみが高コントラストで発光します（黒基調・白飛び防止設計）。
  - **Logarithmic Spiral Particle Advection**: 880本の速度方向アラインされた光条（ストリーク）と外殻ダストが、対数螺旋を描きながら暗いポータル深部へと吸い込まれていきます。

---

## VJ Browser (Chrome To Spout) -> Resolume Arena 7 セットアップ
1. **Layer 4 (通常背景ありメインループ)**:
   - そのまま `RingGate_3ee044.html` を Chrome (VJ Browser) でフルスクリーン起動し、Spout キャプチャして Resolume Layer 4 に割り当てます。
2. **Layer 3 透過オーバーレイモード (`?layer=3`)**:
   - URL に `?layer=3` を付与すると `WebGLRenderer({ alpha: true })` が有効になり、背景が完全透過されます（残像パス `AfterimagePass` は自動的に無効化され、アルファ抜けを保ちます）。
3. **Spout 本番出力モード (`?spout=1`)**:
   - `?spout=1` を付与すると HUD およびコントロールランチャーが完全に非表示になり、配信/出力画面に文字が一切映り込みません。

---

## URL パラメータ
| パラメータ | デフォルト | 説明 |
| :--- | :--- | :--- |
| `?bpm=138` | `138` | 同期 BPM を指定（`60`〜`200`） |
| `?speed=1` | `1` | 再生速度倍率（`0.125`〜`8`） |
| `?layer=3` | 無効 | 背景透過モード（Layer 3 合成用） |
| `?hud=1` | 無効 | 左下 BPM / Speed HUD を常時表示 |
| `?spout=1` | 無効 | Spout 本番出力モード（HUD・ボタンを完全非表示） |

例: `RingGate_3ee044.html?bpm=140&speed=1&spout=1`

---

## 16ビート・シームレスループ仕様
- 全てのトーラス歳差運動、回転、ヘリカルUV位相、対数螺旋ストリーク粒子、カメラの呼吸運動は **16ビート (`LOOP_BEATS = 16`)** ごとに完全一致して循環します。
- どの BPM・速度倍率に変更しても、16拍単位の周期が破綻せずシームレスに接続されます。

---

## キーボード / マウス操作
- **カラーパレット切替**:
  - `1`: Cyan / Magenta
  - `2`: Violet / Emerald
  - `3`: Gold / DeepBlue
- **エフェクト・オーバードライブ**:
  - `B`: Afterimage 残像トレイルの ON / OFF（`?layer=3` 時は無効）
  - `Space`: Drop Overdrive（2倍速＆発光ブースト）トグル
- **BPM / 速度同期**:
  - `[` / `]`: BPM -1 / +1
  - `Shift + [` (`{`) / `Shift + ]` (`}`): BPM -10 / +10（60〜200）
  - `x` / `z`: 速度 ×2 / ÷2（0.125x〜8x）
  - `r`: BPM・速度・カメラオフセットを初期値へリセット
- **カメラオフセット操作**:
  - マウスドラッグ: オービット回転（Yaw / Pitch）
  - マウスホイール: ズーム（`0.5x`〜`2.5x`）
  - 矢印キー (`←` `→` `↑` `↓`): 注視点アンカーの X / Y 移動
  - `Shift + ↑` / `Shift + ↓`: 注視点アンカーの Z 移動
  - `0`: カメラのオービット・ズーム・アンカー位置をリセット

---

## ポップアップ・コントロールウィンドウ (`threejs/control.html`)
- アセット表示ウィンドウ上で **`c` キー** を押すか、直接 `threejs/control.html` を別ウィンドウで開くことで、本番 Spout 出力画面に一切 UI を重ねずに遠隔操作できます。
- **主な機能**:
  - アセット切替、BPM / Speed 倍率調整、パレット (`1`〜`3`)・残像 (`B`)・ブースト (`Space`)・カメラ操作を `BroadcastChannel` 経由で同期送信します。
- コントロールウィンドウ接続中、または `?spout=1` 指定時はアセット側の HUD が自動的に非表示になります。
