# HyperWormhole (HyperWormhole_64fb6c)

## 概要
トランス音楽イベント向けに特化した高密度WebGLビジュアルアセットです。Catmull-Romスプライン曲線を用いた流動的なチューブトンネル（Log-Polar Tube Coordinate）と、ヘキサゴンワイヤーフレーム、エネルギー流ストリーム、そしてキックに同期するフォトンストリークで構成されています。

## ターゲットResolumeレイヤー
- **Layer 4 (Main Visual Loop)**

## VJ Browser / Spout キャプチャ設定
- `?layer=3` パラメータをURLに付与することで、WebGLRendererの背景を透過（alpha: true）させ、Resolumeの合成モードを最大限に活かしたレイヤリングが可能です。
- `?spout=1` を付与することで、Spout出力時にHUDなどのUI要素を完全に非表示にできます。

## キーボード・マウスコントロール
- **1 / 2 / 3**: カラーパレット切り替え（Cyan/Magenta, Violet/Emerald, Gold/DeepBlue）
- **B**: 残像エフェクト（Afterimage）のON/OFF
- **Space**: 16拍子のドロップ・オーバードライブ（加速＆キック強化）ブースト
- **[ / ]**: BPMの微調整 (-1 / +1)
- **Shift + [ / ]**: BPMの大幅調整 (-10 / +10)
- **x / z**: 速度倍率の倍増 / 半減
- **r**: 状態リセット（BPM、スピード、カメラ位置）
- **マウスドラッグ**: カメラアングルのオービット操作
- **マウスホイール**: ズームイン / アウト

## URL パラメータ一覧
- `?bpm=138`: 基準BPMの設定
- `?speed=1.0`: 速度倍率の設定
- `?layer=3`: 透過背景モードの有効化
- `?hud=1`: HUD常時表示
- `?spout=1`: Spout出力向けUI非表示

## 16-beat シームレスループ
すべての幾何学的アニメーションおよびシェーダーのUVフローは、138 BPM基準の16拍子（LOOP_BEATS = 16）で完璧にループするように設計されており、VJミックス時のシームレスなループ再生を保証します。