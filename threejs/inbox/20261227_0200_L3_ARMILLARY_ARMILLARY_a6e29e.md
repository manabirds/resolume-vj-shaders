# ARMILLARY_a6e29e VJ Visual Guide

## 概要 (Visual Concept)
ARMILLARY_a6e29e は、Trance イベントや VJ パフォーマンス向けに設計された最先端の 3D WebGL ビジュアルです。サイアンとゴールドの輝きを纏った4層のネスト式天球アミラリジンバルリングが、直交軸上で調和的な角度振動を行います。中央部（半径 0.42 以上）は完全に透明に保たれており、DJ ロゴや背景映像の視認性を損なわずにレイヤー合成が可能です。

## Resolume Arena 7 連携 (Target Layer 3)
- **推奨レイヤー**: Layer 3 (Overlay / Additive & Alpha transparent support)
- **VJ Browser (Chrome to Spout) 設定**: `?layer=3` パラメータ付きでブラウザを開くことで、アルファチャンネルが有効な完全な透過背景（`alpha: true`, `clearAlpha: 0`）となり、Resolume 側で加算・アルファ合成が最適に行われます。

## URL パラメータ
- `?layer=3`: 背景を透明化し、Resolume Layer 3 向けに最適化します。
- `?bpm=138`: 基準 BPM を設定します (デフォルト: 138)。
- `?speed=1`: 全体のシミュレーション速度倍率を設定します。
- `?hud=1`: HUD を常時表示します。
- `?spout=1`: Spout 出力モード（HUDやランチャーボタンを非表示化）にします。

## キーボードコントロール (Keyboard Shortcuts)
- `1` / `2` / `3`: カラーパレットの切り替え (Cyan & Gold / Violet & Emerald / Amber & DeepBlue)
- `Space`: ドロップ・オーバードライブ（回転・反応のブースト切り替え、要preventDefault対応）
- `[` / `]`: BPM の増減 (-1 / +1)
- `z` / `x`: スピード倍率の半分 / 倍増
- `r`: すべての状態（BPM、スピード、カメラ）をデフォルトにリセット
- `Arrow keys`: アンカー（回転中心）の移動（Shift + 上下でZ軸移動）
- `0`: カメラおよびアンカー位置のリセット
- `c`: 独立したコントロールウィンドウを開く

## マウスインタラクション
- **ドラッグ**: カメラの視点オービット（ヨー・ピッチ回転）
- **ホイール**: ズームイン・アウト (0.5x - 2.5x)

## 16拍子シームレスループ
138 BPM 基準で 16 拍（LOOP_BEATS = 16）ごとに完全に同期したシームレスなループを形成しており、映像のつなぎ目が目立たない VJ 向け設計になっています。