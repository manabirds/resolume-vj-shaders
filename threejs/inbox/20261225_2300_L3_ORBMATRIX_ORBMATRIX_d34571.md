# ORBMATRIX_d34571 - キネティック・オーブマトリクス

## 概要 (Visual Concept)
トランス音楽イベントおよび Resolume Arena 7 向けの最先端 WebGL 3D ビジュアルです。「キネティック・オーブマトリクス (ORBMATRIX_d34571)」は、極細の垂直テザーワイヤーに沿ってリズミカルに上下スライドする、発光クリスタルオーブの円筒状マトリクス構造体を描画します。中央部に広大なフレーミングギャップ（centerGap >= 0.35）を確保し、DJ ロゴや Layer 1/2 の映像を完全に引き立てます。

## 対象レイヤー (Target Resolume Layer)
- **Layer 3 (Overlay / Additive & Alpha transparent support)**
- URLパラメータ `?layer=3` により背景が完全に透明化され、Resolume Arena 7 への Spout ライブキャプチャや加算合成オーバーレイに最適化されます。

## VJ Browser / Spout 連携設定
1. Chrome などのブラウザで `http://localhost/path/to/asset.html?layer=3&spout=1` を開きます。
2. VJ Browser (Chrome to Spout) を起動し、該当するブラウザウイルタブを Spout テクスチャとしてキャプチャします。
3. Resolume Arena 7 の Layer 3 のソースとして Spout キャプチャを選択し、ブレンドモードを `Add` または `Screen` に設定します。

## キーボードコントロール (Keyboard & Mouse Controls)
- **[1] / [2] / [3]**: カラーパレットの切り替え (Cyan/Magenta, Violet/Emerald, Gold/DeepBlue)
- **[B]**: 残像エフェクト（Afterimage）のトグル
- **[Space]**: スピード・オーバードライブ（ブーストのON/OFF）
- **[`] / []** または **[{] / [}]**: BPMの微調整 (-1 / +1 または -10 / +10)
- **[z] / [x]**: 再生スピードの半分 / 倍速化
- **[r]**: すべての設定（BPM・スピード・カメラ）をリセット
- **[矢印キー]**: アンカー（注視点）のXY平面移動
- **[0]**: カメラ位置・アンカーのリセット
- **[マウドラッグ]**: カメラのオービット回転（ヨー・ピッチ）
- **[マウスホイール]**: ズームイン / ズームアウト

## URLパラメータ (URL Parameters)
- `?bpm=138`: 基準BPMの設定（デフォルト: 138）
- `?speed=1`: スピード倍率の設定（デフォルト: 1）
- `?layer=3`: 透過背景モードの有効化
- `?hud=1`: HUD常時表示モード
- `?spout=1`: Spout出力向けUI非表示モード

## 16拍完全シームレスループ
アニメーションは 16 ビート（138 BPM 基準で正確な周期）で完全にループするように設計されており、ミックスやDJセットのドロップに合わせて完璧な同期を実現します。