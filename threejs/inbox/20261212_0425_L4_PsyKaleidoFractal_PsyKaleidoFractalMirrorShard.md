# サイケデリック・万華鏡フラクタル「ミラーシャード」 (PsyKaleidoFractal / MirrorShard)

## 視覚コンセプト (Visual Concept)
トランス・フェスティバルのメインVisual Loop（Resolume Layer 4）向けに構築された、超高精度なサイケデリック・万華鏡フラクタルWebGLビジュアルです。
鋭角な多面体ミラーシャード（InstancedMesh）の高密度格子と、中央で拍動するコア構造が、8回対称の万華鏡ミラー折りたたみ（KaleidoShader）と微細なRGB Shiftによって、深遠で幻想的な幾何学空間を創出します。
背景および多面体のベース面は漆黒（#000000 / ダーク・ドミナント）に保たれ、エッジ・リムのネオン発光と高輝度コアのみがブルーム（UnrealBloomPass）によって鮮やかに輝きます。

---

## Resolume Arena 7 連携設定
- **Target Layer**: Layer 4 (Main Visual Loop)
- **VJ Browser (Chrome To Spout / Funetion) URL**: `http://localhost:8080/index.html?layer=4&bpm=138`
- **透過レイヤー（Layer 3等）で使用する場合**: URLパラメータ `?layer=3` を付与することで、背景が完全透明（`alpha: true`）になり、後段のレイヤーや映像素材と合成できます。Afterimageパスは白飛び防止のため自動的に無効化（damp = 0.0）されます。
- **16-Beat 完全シームレスループ**: 138 BPM基準の16拍（約6.95秒）サイクルで全幾何学・回転・万華鏡パラメータが完全に一周し、継ぎ目のないループ再生を行います。

---

## VJ ライブ操作ガイド (Hotkeys & Controls)

### カラーパレット切替
- **`1` Key**: シアン & マゼンタ (Cyan / Magenta)
- **`2` Key**: ヴァイオレット & エメラルド (Violet / Emerald)
- **`3` Key**: ゴールド & ディープブルー (Gold / DeepBlue)

### 演出・エフェクト制御
- **`Space` Key (Hold/Toggle)**: Drop Overdrive (一時的なブースト・発光増幅)
- **`B` Key**: Afterimage (残像トレイル) の ON / OFF 切替

### BPM & 速度コントロール
- **`[` / `]` Key**: BPM -1 / +1 (範囲: 60 - 200 BPM)
- **`Shift` + `[` / `]` (`{` / `}`) Key**: BPM -10 / +10
- **`x` Key**: 速度 2倍 (speedMultiplier *= 2, 最大8.0x)
- **`z` Key**: 速度 1/2倍 (speedMultiplier /= 2, 最小0.125x)
- **`r` Key**: BPM・速度・カメラオフセットを初期デフォルト値にリセット

### カメラ & アンカー操作
- **マウスドラッグ (Left Click + Drag)**: カメラの視点オービット (Yaw / Pitch)
- **マウスホイール (Scroll Wheel)**: カメラズーム (Distance Scale: 0.5x - 2.5x)
- **矢印キー (`←` `→` `↑` `↓`)**: アンカー（注視点位置）の XY軸移動
- **`Shift` + `↑` / `↓`**: アンカーの Z軸（奥行き）移動
- **`0` Key**: カメラの角度・ズーム・アンカー位置を初期位置にクリア

---

## URL パラメータ一覧
- `bpm=138`: 初期BPM（デフォルト: 138）
- `speed=1.0`: 初期再生速度倍率
- `layer=3`: 背景透明モード (Resolume合成用)
- `hud=1`: BPM/Speed HUDを常時表示