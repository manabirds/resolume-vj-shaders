# ORBMATRIX_36e735 - キネティック・オーブマトリクス (Bessel Drum Pendulum Grid)

## 1. ビジュアルコンセプト & 構造
- **Hexagonal-Packed Polar-Radial Ceiling Matrix**: 六角最密充填された同心円状のキャノピー配置。中央には Layer 1/2 の DJ ロゴやアーティスト映像を抜くための直径 2.7m 以上のクリエイティブギャップを確保しています。
- **Bessel Function Standing-Wave Displacement**: 円形膜のドラム振動（ベッセル関数 $J_0$ の第2零点・第4零点モード）に従い、各球体が垂直方向へ上下振動。外周バウンダリで反射する同心定在波アニメーションを生成します。
- **Thin-Film Iridescent Sphere Shading**: 各オーブはカスタム GLSL による薄膜干渉・ダイクロイックシェーディングを実装。視線角度 (Fresnel) と波の変位に応じてエメラルド、マゼンタ、シアンなどの干渉光を放ちます。
- **High-Contrast & Anti-Washout**: UnrealBloomPass を敢えて排し、ACESFilmicToneMapping と InstancedMesh 最適化により 60fps を厳格に保持しながら白飛び (Washout) を完全防止しています。

## 2. Resolume Arena 7 連携 (Layer 3 オーバーレイ)
- **透過アルファ設定**: URL に `?layer=3` を付与することで WebGL の背景が完全透過 (`alpha: true`, `clearAlpha: 0`) となり、Layer 1/2 のプレイ映像の上にオーブ群と極細のテザー（吊り糸）が浮遊する構造になります。
- **VJ Browser (Chrome To Spout)**:
  1. Resolume 側の Layer 3 に Spout レシーバーをアサイン。
  2. VJ Browser で `ORBMATRIX_36e735.html?layer=3&bpm=138` をロード。
  3. ブレンドモードを「Add」または「Alpha」に設定することで、フロア中央の視認性を保ったまま高密度なキネティック彫刻を重畳できます。

## 3. 操作キー・パラメータ一覧
| 操作 | 機能 |
| :--- | :--- |
| **[ 1 ] / [ 2 ] / [ 3 ]** | カラーパレット切替 (1: Cyan/Magenta, 2: Violet/Emerald, 3: Gold/DeepBlue) |
| **[ Space ]** | Overdrive ブーストモード (速度 2.0x & 変位増幅) トグル |
| **[ [ ] / [ ] ]** | BPM 調整 (-1 / +1) (Shift併用で -10 / +10) |
| **[ x ] / [ z ]** | 再生速度倍率の 2倍 / 半減 (0.125x 〜 8.0x) |
| **[ r ]** | BPM (138), 速度, カメラオフセットのリセット |
| **マウスドラッグ** | 水平・垂直のオービット視点回転 |
| **ホイールスクロール** | ズームイン / ズームアウト (0.5x 〜 2.5x) |
| **矢印キー (↑↓←→)** | カメラ注視点 (Anchor) の XY 平行移動 (Shift + ↑↓ で Z移動) |
| **[ 0 ]** | カメラ視点・注視点のリセット |
| **[ c ]** | 外部コントロールウィンドウ (Control Window) の起動 |

## 4. URL クエリパラメータ
- `?layer=3`: Layer 3 アルファ透過モード (デフォルト有効)
- `?bpm=138`: 初期 BPM の指定 (60 〜 200)
- `?speed=1.0`: 速度倍率指定
- `?hud=1`: 常時 HUD 表示
- `?spout=1`: Spout 送出モード (HUD とランチャーを完全非表示)