# SPLINERAIL_dabb23 - VJ Visual Guide

## 概要 (Overview)
SPLINERAIL_dabb23は、トランス音楽イベント向けのウルトラハイエンドなWebGLビジュアルです。中央の安全領域（DJロゴスペースなど）を完全に確保しつつ、画面周囲に配置された滑らかなCatmull-Romスプライン構造体と、そのレール上を奔走する光子ビーズがオーディエンスを魅了します。

## ターゲットレイヤー (Target Layer)
- **Resolume Arena Layer 3**: Additive / Alpha Transparent対応（`?layer=3`）。背景が完全に透過するため、他のVJレイヤーと重ね合わせることが可能です。

## VJ Browser / Resolume Spout 連携
- Chrome To Spout (VJ Browser) を使用してWebGLキャンバスをキャプチャし、Resolume Arenaのソースとして取り込みます。
- `?layer=3` パラメータを付与することで、背景を透明にしたレイヤー合成用オーバーレイとして動作します。
- `?spout=1` を付与すると、出力画面上のHUDが完全に非表示になり、Spoutキャプチャに干渉しません。

## キーボードショートカット (Keyboard Controls)
- **`1` / `2` / `3`**: カラーパレットの切り替え (Cyan/Gold, Violet/Emerald, Gold/DeepBlue)
- **`[` / `]`**: BPMの微調整 (-1 / +1)
- **Shift + `[` / `]`**: BPMの大幅調整 (-10 / +10)
- **`z` / `x`**: スピード倍率の半減 / 倍増 (0.125x - 8.0x)
- **`Space`**: ドロップ・オーバードライブ（スピード・発光ブーストのトグル）
- **`r`**: すべての設定（BPM、スピード、カメラ位置）を初期状態にリセット
- **`c`**: コントロールウィンドウの表示

## マウス・カメラ操作 (Mouse & Camera Controls)
- **ドラッグ**: カメラのヨー（水平回転）・ピッチ（垂直回転）
- **ホイール**: ズームイン / ズームアウト

## URL パラメータ (URL Parameters)
- `?layer=3`: 透過背景モードの有効化
- `?bpm=138`: 初期BPMの設定
- `?speed=1.0`: 初期スピード倍率の設定
- `?hud=1`: 常時HUD表示
- `?spout=1`: Spout配信用モード（HUD非表示）

## 16-Beat Seamless Loop
- すべてのアニメーションとフェーズは16ビート（138BPM基準）で完全にループするように設計されており、切れ目のないシームレスなVJパフォーマンスを提供します。