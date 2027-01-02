# ネオン回廊 (NeonCorridor / ab3e87) - Octagonal Cantilevered Chasm

Tranceイベント専用・Resolume Arena 7 連携向け WebGL ビジュアルループです。

## ビジュアルコンセプト
ブルータリズム建築を想起させる巨大な八角形コンジット（導管）が幾重にも連なり、油圧ダンパーで制御されたようなビート同期ステップ（Elastic Recoil）とともにカメラ前方へと量子化パルス変形を繰り返します。
底面には濡れたアスファルト/鏡面スチールを模したコーズウェイが敷かれ、両脇のスリットネオンおよび八角形フランジのエッジグローを鏡面反射。消失点は漆黒のデプスフォグに吸い込まれ、トランスミュージックの疾走感と重厚なスケール感を表現します。

## ターゲット構成 & VJ Browser / Spout設定
- **Target Resolume Layer**: Layer 4 (Main Visual Loop)
- **VJ Browser (Chrome to Spout)**:
  - 通常モード: `NeonCorridor_ab3e87.html?spout=1` (UI非表示)
  - レイヤー3合成モード: `NeonCorridor_ab3e87.html?layer=3&spout=1` (背景が透過黒になり、Afterimageトレイルが自動オフ)

## URLパラメータ一覧
| パラメータ | デフォルト | 内容 |
|---|---|---|
| `?bpm=` | 138 | 基準BPM設定 (60〜200) |
| `?speed=` | 1.0 | 速度倍率 (0.125〜8.0) |
| `?layer=` | 4 | `3`で背景アルファ透明 + 高フレーム合成モード |
| `?hud=` | 0 | `1`でHUD常時表示 |
| `?spout=` | 0 | `1`でSpout用UI完全抑止モード |

## キーボード & マウス操作
- **1 / 2 / 3**: カラーパレット切替 (1: Cyber Neon Cyan/Magenta, 2: Acid Emerald Violet/Green, 3: Solar Gold/Deep Blue)
- **Space**: Overdrive Boost 切り替え (ドロップ・ビルドアップ時の速度・発光ブースト)
- **B**: Afterimage 残像トレイル オン/オフ
- **[ / ]**: BPM -1 / +1 (Shift併用で -10 / +10)
- **z / x**: 速度倍率 0.5x / 2.0x
- **r**: BPM・速度・カメラオフセット全リセット
- **マウスドラッグ**: カメラのヨー/ピッチ回転（周回）
- **ホイール**: カメラズーム (0.5x〜2.5x)
- **矢印キー**: 視点アンカーのXY平行移動 (Shift + 上下キーでZ深度移動)
- **0**: カメラ・視点アンカーを初期位置へリセット
- **c**: 外部VJコントロールパネルウィンドウ（control.html）を開く

## 16ビート シームレスループ仕様
`LOOP_BEATS = 16` (138BPM時 約6.95秒) に完全同期する `loopPhase` により、八角形フランジの配置ステップ・床面UVスクロール・浮遊ダスト粒子のライフサイクルが正確に周回し、ループ境目でジャンプが発生しない精密設計となっています。