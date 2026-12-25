## StarWarp_4de326 — ParallaxHyperNeedle

### ビジュアルコンセプト
- **テーマ**: スターワープ（`StarWarp_4de326`）
- **コンセプト**: `ParallaxHyperNeedle`
- **座標系**: Log-Polar Radial Projection（対数極座標による放射投影）
- **コアアルゴリズム**: Velocity-Coupled Line-Segment Extrusion with Blackbody Temperature Mapping（速度連動線分押し出し＋黒体放射色温度マッピング）
- **構図・カメラ**: Asymmetric Off-Axis Hyperjump Cockpit Nose-Down Angle（オフアクシス非対称ハイパージャンプ・コクピット前傾アングル）
- **モーション物理**: Relativistic Lorentz Acceleration Surge with Elastic Boost Deceleration（相対論的ローレンツ加速サージ＋弾性減速スプリング）

オフセットされた消失点から無数の極細スターニードルが放射状に伸び、通常時は静かで滑らかな巡航ワープ、**Space** ブースト時には黒体放射＋ドップラーシフトを伴いながら長大な光針へと膨張し、解除時には弾性スプリングでシャープに巡航状態へ戻る VJ ループです。画面の大部分を深い漆黒の宇宙空間として維持しつつ、細い芯線とカラーハローのコントラストで 1080p 投影時にも白飛びしない鮮烈な抜け感を確保しています。

### ターゲットレイヤー & Resolume / Spout セットアップ
- **ターゲットレイヤー**: **Layer 4（Main Visual Loop）**
- **Spout キャプチャ**: VJ Browser (Chrome To Spout) で本 HTML を開き、Resolume Arena 7 側の **Layer 4** に割り当てます（`Add` または `Screen` ブレンド推奨）。
- **透過オーバーレイ運用 (`?layer=3`)**: URL に `?layer=3` を付与すると `WebGLRenderer({ alpha: true })` が有効になり、背景完全透過モードでレンダリングされます（`AfterimagePass` およびポストプロセスを自動バイパスし、クリアな RGBA 出力を行います）。
- **Spout 出力モード (`?spout=1`)**: 自動注入される制御ランタイムにより HUD とランチャーボタンが完全非表示となり、本番出力に UI が一切映り込みません。

### 16拍シームレスループ
- `LOOP_BEATS = 16`（基準 138 BPM で約 6.956 秒）で全スターニードル・スリップストリーム塵・外周レール・カメラ揺れが整数周期で正確に初期状態へ復帰します。
- 任意の BPM に変更しても `loopPhase = ((beatTime * bpm / 60) % 16) / 16` により 16 拍周期で継ぎ目なく同期します。

### キーボード / マウス操作
| 操作 | 機能 |
| --- | --- |
| `1` / `2` / `3` | カラーパレット切替（Cyan/Magenta, Violet/Emerald, Gold/DeepBlue） |
| `B` | Afterimage 残像トレイル ON/OFF（`?layer=3` 時は無効） |
| `Space` | ローレンツ加速ブースト（オーバーライド）ON/OFF |
| `[` / `]` | BPM `-1` / `+1`（60〜200） |
| `Shift+[` / `Shift+]`（`{` / `}`） | BPM `-10` / `+10` |
| `x` / `z` | 再生速度 `×2` / `÷2`（0.125〜8） |
| `r` | BPM・速度・ブースト・カメラオフセットを初期値にリセット |
| マウスドラッグ | カメラ軌道オービット（Yaw / Pitch） |
| マウスホイール | ズーム（0.5〜2.5 倍） |
| 矢印キー | 注視点アンカーを XY 方向に移動 |
| `Shift+↑` / `Shift+↓` | 注視点アンカーを Z 方向に移動 |
| `0` | カメラオフセット（アンカー・角度・ズーム）をリセット |
| クリック | マイク／ライン入力 AudioContext の非ブロッキング初期化を試行（失敗時は BPM 同期キック包絡線を維持） |

### URL パラメータ
- `?bpm=138` : 初期 BPM（60〜200）
- `?speed=1` : 速度倍率（0.125〜8）
- `?layer=3` : 透過アルファ出力モード
- `?hud=1` : BPM / 速度 HUD を常時表示（通常は変更後 2.5 秒間のみ表示）
- `?spout=1` : Spout 本番出力モード（HUD・ランチャーボタン完全非表示）

### 別ウィンドウ制御パネル（Control Window）
- アセットウィンドウ上で **`c`** キーを押すか、`threejs/control.html` を開くことで、ポップアップの制御ウィンドウからアセット切替・BPM・速度・パレット・Afterimage・ブースト・カメラ操作を行えます。
- 制御ウィンドウは Spout 出力画面から完全に分離されており、接続中または `?spout=1` 指定時は HUD が非表示になるためライブ本番でも安全に操作できます。