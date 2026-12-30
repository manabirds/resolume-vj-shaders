# HyperWormhole_f03c0c (Layer 4 Main Visual Loop)

## ビジュアルコンセプト / Visual Concept
ハイパーワープ・ワームホール（HyperWormhole）は、Resolume Arena 7のLayer 4（メインビジュアルループ）専用に設計された超高品質なWebGL 3Dトンネルビジュアルです。Catmull-Romスプラインによる立体的な3Dワームホール空間の内部をカメラが滑らかに前進し、六角形ワイヤーフレームのグリッドとキックに連動するフォトンスリークが圧倒的な没入感とトランス空間を演出します。

## 動作環境・VJ Browser Spout連携
- Google Chrome または VJ Browser経由で読み込み、Spout (Chrome To Spout) を使用して Resolume Arena 7 の Layer 4 にリアルタイム入力します。
- `?layer=3` パラメータを付与することで、WebGLRendererの背景を透明化し、下層レイヤーとの合成が可能です。
- `?spout=1` を付与することで、Spout出力時にHUDや不要なUI要素を自動非表示にします。

## キーボードコントロール / Keyboard Controls
- `1` / `2` / `3`: カラーパレット切り替え（Cyan/Magenta, Violet/Emerald, Gold/DeepBlue）
- `B`: 残像・トレイル効果のトグル
- `Space`: ドロップオーバードライブ（スピード2.5倍加速、長押し/トグル）
- `[` / `]`: BPM微調整 (-1 / +1)
- Shift + `[` / `]`: BPM大調整 (-10 / +10)
- `z` / `x`: スピード倍率変更 (半減 / 倍増)
- `r`: パラメータおよびカメラ位置のリセット
- 矢印キー: アンカー（注視点）のXY移動
- `0`: カメラ・アンカー位置のリセット

## マウス操作 / Mouse Controls
- ドラッグ: 視点のヨー/ピッチ回転
- スクロール: ズームイン/アウト

## URLパラメータ / URL Parameters
- `?bpm=138`: 基準BPMの設定
- `?speed=1.0`: 速度倍率の設定
- `?layer=3`: 透過背景モード
- `?hud=1`: HUD常時表示
- `?spout=1`: Spout配信モード（UI自動非表示）

## 16ビート・シームレスループ / Seamless Loop
138BPMを基準として16ビート（約6.95秒）で完全にループする数式・位相管理を採用しており、VJパフォーマンス中の不自然なつなぎ目を完全に排除しています。