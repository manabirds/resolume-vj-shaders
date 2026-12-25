# RingGate_9e6afd - Quantum Portal Rings

## 概要
Colossal interlocking bronze rings rotate on orthogonal axes around a deep vacuum, dragging luminous stardust spirals into an event horizon. トランス音楽イベントおよびResolume Arena 7でのビジュアル送出に特化したWebGL演出です。

## ターゲットレイヤー
- **Layer 4 (Main Visual Loop)**
- Chrome to Spoutを経由してResolumeへキャプチャする際、背景を完全に透過させたい場合は `?layer=3` パラメータを使用してください。

## VJブラウザ・Spout設定
- URLパラメータ `?layer=3` を付与することで `WebGLRenderer({ alpha: true })` が有効になり、背景が透明化されます。
- `?spout=1` を付与すると、自動的にHUDやUIが非表示になり、外部キャプチャに最適化されます。

## キーボード・マウス操作
- **1 / 2 / 3**: カラーパレットの切り替え (Cyan/Magenta, Violet/Emerald, Gold/DeepBlue)
- **B**: モーションブラー／トレイル効果のON/OFF
- **Space**: オーバードライブ（演出スピードの瞬間加速）の切り替え
- **[ / ]**: BPMの増減 (Shift併用で±10)
- **z / x**: 再生スピード倍率の半減 / 倍加
- **r**: 設定のリセット (BPM, スピード, カメラ位置)
- **ドラッグ**: カメラのオービット回転
- **ホイール**: カメラのズームイン／アウト
- **矢印キー**: アンカー位置の移動
- **0**: カメラ・アンカー位置のリセット

## URLパラメータ
- `?bpm=138`: 基準BPMの設定
- `?speed=1.0`: スピード倍率の設定
- `?layer=3`: 透過背景モード
- `?hud=1`: 常時HUD表示
- `?spout=1`: Spout送出用クリーンモード

## ループ仕様
16ビート（138 BPM基準）で完全にシームレスにループするように設計されており、VJのライブパフォーマンス中につなぎ目のない美しいビジュアルループを提供します。

## コントロールウィンドウ
画面上で `c` キーを押すか、`threejs/control.html` を開くことで、別ウィンドウからアセットの切り替えやBPM、スピード、カメラの制御を行うことができます。