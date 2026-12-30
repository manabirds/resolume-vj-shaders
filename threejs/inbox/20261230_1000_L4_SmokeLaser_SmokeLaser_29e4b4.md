# SmokeLaser - StratifiedShearBeamCrossings (29e4b4)

## 1. ビジュアルコンセプト
本アセットは、暗黒のプロセニアム空間に水平展開された多層スモークカーテン（`Layered Depth-Sliced Planar Parallax Coordinates`）を、極細の高輝度ホワイトホットレーザーフィラメントが貫通・交差するハイエンドトランスVJループです。
- **Multi-Octave Simplex Curl-Noise Smoke Sheets**: 加算合成・極低アルファの14層の半透明プレーンが緩やかに水平移流し、層間に完全な漆黒のボイドを形成。
- **Additive Gaussian Halo Beam Shaders**: レーザービームは中心の白熱コア（ホワイトホット）と外周の鮮烈な分光散乱ハロ（Gaussian Falloff）を併せ持ち、エアロゾル層と交錯するポイントでのみ劇的に散乱。
- **Proscenium Stage Geometry**: 左右フロアキャノンおよび上部キャノピーからのファンビームが、16拍周期の完全シームレスループで扇状にスイープします。

## 2. 推奨レイヤー構成 (Resolume Arena 7)
- **Target Layer: Layer 4 (Main Visual Loop)**
  - 暗黒部が画面の半分以上を占めるハイコントラスト設計のため、ブレンディングモード `Add` または `Screen` で直下のアンダーレイやキックパルス映像と綺麗にレイヤー合成可能。
  - 背景アルファ透過が必要な場合は `?layer=3` を付与することで、キャンバス背景が完全透明（`clearColor: 0x000000, alpha: 0`）になります。

## 3. VJ Browser (Chrome To Spout) 設定
- VJ Browser 起動URL例:
  `http://localhost:8080/index.html?bpm=138&speed=1.0&spout=1`
- `spout=1`: Spout配信用モード。HUD表示や不要なUIオーバーレイを完全に非表示化します。
- `layer=3`: 透明キャンバスモード（Resolume側でレイヤー3のアルファキー合成を行う場合に最適）。

## 4. 操作方法 (キーボード & マウス)
- **`1` / `2` / `3`**: カラーパレット切替
  - `1`: Cyan / Magenta (デフォルト: #29e4b4 / #ff1493)
  - `2`: Violet / Emerald (#9d00ff / #00ff88)
  - `3`: Gold / DeepBlue (#ffaa00 / #0055ff)
- **`Space`**: ドロップオーバードライブ (キック反応とスイープ速度のブースト トグル)
- **`[` / `]`**: BPM -1 / +1 (Shift + `[` / `]` または `{` / `}` で -10 / +10, 範囲: 60〜200)
- **`z` / `x`**: 再生速度 0.5倍 / 2.0倍 (範囲: 0.125x〜8.0x)
- **`r`**: BPM、速度倍率、カメラオフセットのリセット
- **マウスドラッグ (左ドラッグ)**: カメラのヨー / ピッチ回転オービット
- **マウスホイール**: カメラズームイン / ズームアウト (0.5x〜2.5x)
- **矢印キー (`←` `→` `↑` `↓`)**: カメラ注視点（アンカー）のXY移動 (Shift + `↑` / `↓` でZ深度移動)
- **`0`**: カメラ位置・ズーム・アンカーの原点復帰
- **`c`**: ポップアップコントロールウィンドウ（`control.html`）の起動

## 5. URLパラメータ仕様
- `?bpm=138`: 基準BPMの設定
- `?speed=1.0`: 再生速度倍率
- `?layer=3`: 背景透過モードの有効化
- `?hud=1`: HUDの常時表示
- `?spout=1`: Spout配信用クリーン出力モード（HUD完全非表示）