# SPLINERAIL_f0b7d6 - VJ Visual Guide

## 概要 (Overview)
`SPLINERAIL_f0b7d6` は、Trance イベントおよび Resolume Arena 7 連携（Layer 3 Overlay / Additive 構成）に最適化された、外周スプラインフレームと発光フォトンビッドによるハイエンド WebGL 3D ビジュアルです。

## Resolume & VJ Browser 連携 (?layer=3)
- **Layer 3 Overlay モード**: URL パラメータに `?layer=3` を付与することで背景が完全透過 (`alpha: true`) になり、VJ アプリ (Resolume) 側で Layer 1 / Layer 2 の DJ ロゴや背景素材の上に完璧に重ね合わせることができます。
- **Spout 配信**: Chrome To Spout などの VJ Browser を使用してキャプチャし、Resolume Arena 7 にリアルタイム入力します。

## キーボードコントロール (Keyboard Controls)
- `1` / `2` / `3`: カラーパレット切替 (Cyan/Violet, Violet/Emerald, Gold/DeepBlue)
- `[` / `]`: BPM -1 / +1 (Shift + `[` / `]`: BPM -10 / +10)
- `z` / `x`: スピード半減 / 倍増 (0.125x ~ 8.0x)
- `Space` (長押し): オーバードライブ・ブースト (パルス＆スピード加速)
- `r`: パラメータおよびカメラ位置の初期化
- `c`: コントロールウィンドウの呼び出し

## マウス & カメラ操作 (Mouse & Camera)
- **ドラッグ**: 視点のヨー・ピッチ回転
- **ホイール**: ズームイン・アウト (0.5x ~ 2.5x)

## URL パラメータ (URL Parameters)
- `?layer=3`: 透過背景有効化
- `?bpm=138`: 初期BPM指定
- `?speed=1.0`: スピード倍率指定
- `?hud=1`: 常時HUD表示
- `?spout=1`: Spout出力モード（HUD自動非表示）

## シームレスループ構造
16ビート（16-beat）の完全な数学的循環構造 (`LOOP_BEATS = 16`) により、映像とトランセンドなビートが完全に同期します。