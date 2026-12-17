# CircuitBoardNodeNetwork - VJ Visual Guide

## Visual Concept
サーキットボード「ノードネットワーク」は、トランス音楽のイベントやライブパフォーマンスに特化した、サイバーパンク調の高度な3Dサーキット及びノードネットワークビジュアルです。暗黒の空間に浮かび上がる精密な配線トレースと接続ノードが、BPMに同期して脈動・発光します。

## Target Layer
- **Layer 3 (Overlay / Additive & Alpha transparent support)**
- 本ビジュアルはアルファチャンネル対応および加算合成（Additive Blending）を前提に設計されており、Resolume Arenaのレイヤー3に配置して背景素材に重ね合わせるのに最適です。

## VJ Browser & Spout Capture Setup
1. Chrome等のブラウザでURLパラメータに `?layer=3` を付与して開きます（例: `http://localhost/.../index.html?layer=3&spout=1`）。
2. VJ Browser (Chrome To Spout) を用いて該当ブラウザウィンドウをキャプチャし、Resolume Arena 7のソースとして取り込みます。
3. レイヤーのブレンドモードを `Add` または `Screen` に設定することで、黒背景が完全に透過し、ネオンの光線だけが美しく合成されます。

## Keyboard & Mouse Controls
- **`1` / `2` / `3`**: カラーパレット切替 (Cyan/Magenta, Violet/Emerald, Gold/DeepBlue)
- **`B`**: 残像エフェクト (AfterimagePass) のON/OFF切替
- **`Space`**: スピードオーバーード（一時的な倍速ブースト、トグル）
- **`[` / `]`**: BPM減少 / 増加 (Shift + `[` / `]` で±10)
- **`x` / `z`**: 再生スピード倍増 / 半減
- **`r`**: BPM、スピード、カメラ位置の初期化
- **マウスドラッグ**: 視点（ヨー・ピッチ）のオービット回転
- **マウスホイール**: ズームイン / アウト
- **矢印キー (`Arrow Up/Down/Left/Right`)**: アンカー（注視点）の移動
- **`0`**: アンカーおよびカメラ位置のリセット
- **`c`**: コントロールウィンドウの呼び出し

## URL Parameters
- `?bpm=138`: 初期BPMの設定（デフォルト: 138）
- `?speed=1.0`: スピード倍率の設定
- `?layer=3`: 背景透過モードの有効化
- `?hud=1`: 常時HUD表示
- `?spout=1`: Spout出力モード（HUDおよび起動UIの自動非表示）

## 16-Beat Seamless Loop
ビジュアル内の全アニメーション・パーティクル・ノードの挙動は、138 BPM基準の16ビート（LOOP_BEATS = 16）で完全にループするように設計されており、繋ぎ目のないシームレスなVJ素材としてループ再生されます。

## Popup Control Window
アセットウィンドウ上で `c` キーを押すか、専用のコントロールパネルを開くことで、別ウインドウからBPMやパレット、カメラをリアルタイムにリモートコントロール可能です。Spout出力画面にはUIが干渉しない設計になっています。