# RingGate_18ed0a VJ Visual Guide

## 概要 (Overview)
「RingGate_18ed0a」は、トランス音楽イベント向けに特化した高精度WebGL 3Dビジュアルです。同心円状にネストされた発光するトーラスリングが中央の漆黒のアビス（アペックス）を取り囲み、素数比に基づく角速度マトリックスで差動逆回転を行うことで、奥行きと強力なリムコントラストを生み出します。

## ターゲットレイヤー (Target Resolume Layer)
- **Layer 4 (Main Visual Loop)**
- VJ Browser (Chrome to Spout) を通じてResolume Arena 7へリアルタイム映像としてキャプチャ・送出します。

## VJ Browser & Spout キャプチャ設定
- 通常のブラウザ表示では黒背景ですが、URLパラメータ `?layer=3` を付与することで背景が透明化（alpha: true）され、レイヤー合成が容易になります。
- 例: `http://localhost:port/?layer=3&spout=1`
- `?spout=1` を指定すると、Spout出力時にHUDや不要なUIが完全非表示になります。

## キーボードショートカット (Keyboard Controls)
- **[1 / 2 / 3]**: カラーパレットの切り替え (Cyan/Magenta, Violet/Emerald, Gold/DeepBlue)
- **[B]**: 残像エフェクト (AfterimagePass) の有効/無効切り替え
- **[Space]**: スピードオーバードライブ（ブースト）の切り替え
- **[`[` / `]`]**: BPMの微調整 (-1 / +1)
- **[Shift + `[` / `]`]**: BPMの大幅調整 (-10 / +10)
- **[`z` / `x`]**: 速度倍率 (speedMul) の半減 / 倍増
- **[`r`]**: BPM、スピード、カメラ位置の初期化
- **[`c`]**: 独立コントロールウィンドウを開く

## マウス・カメラ操作 (Mouse & Camera Controls)
- **ドラッグ**: 視点のオービット回転 (Yaw / Pitch)
- **ホイール**: ズームイン / アウト (Zoom scale: 0.5 ~ 2.5)

## 16ビート・シームレスループ
本ビジュアルは138 BPMを基準とした16ビート（LOOP_BEATS = 16）の厳密な数学的ループサイクルで設計されており、切れ目のない完璧なループ素材としてVJプレイに最適です。