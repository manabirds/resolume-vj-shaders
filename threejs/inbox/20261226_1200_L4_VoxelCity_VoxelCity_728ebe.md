# VoxelCity_728ebe - VoxelCity (MonolithGridFlyover)

## 視覚コンセプト (Visual Concept)
トランス音楽イベント向けに最適化された、黒曜石のモノリス群が立ち並ぶ夜間都市の上空を一定速度で前方に飛行するWebGLビジュアルです。鋭利なアンバー色の発光ラインが建築の垂直シームを縁取り、霧が立ち込める大気中を垂直降下するような圧倒的な立体感と重厚感を生み出します。

## Resolume Arena 7 統合手順 (Layer 4)
- **VJ Browser (Chrome to Spout) キャプチャ**: 本HTMLをChromeで開き、VJ Browser経由でSpoutストリームとしてResolume Arena 7の **Layer 4 (Main Visual Loop)** に入力します。
- **透過背景モード (?layer=3)**: URLパラメータに `?layer=3` を付与することで、`WebGLRenderer({ alpha: true })` が有効になり、Resolume上で他のレイヤーと美しく合成可能です。

## キーボード & マウスコントロール (Keyboard & Mouse Controls)
- **'1', '2', '3'**: カラーパレットの切り替え (1: Amber/Obsidian, 2: Cyan/Magenta, 3: Violet/Emerald)
- **'B'**: エフェクト・残像挙動のトグル
- **'Space'**: スピードオーバードライブ (一時的な倍速ブースト)
- **'[' / ']'**: BPMの減算 / 加算 (Shiftキー併用で±10)
- **'x' / 'z'**: 速度倍率の2倍 / 0.5倍
- **'r'**: BPM・速度・カメラ位置のリセット
- **ドラッグ**: 視点のオービット回転 (Yaw / Pitch)
- **ホイール**: ズームイン / アウト
- **矢印キー**: アンカー位置のXY移動 (Shift+上下でZ軸)
- **'0'**: カメラ位置・アンカーのリセット
- **'c'**: コントロールウィンドウの呼び出し

## URL パラメータ一覧
- `?bpm=138`: 基準BPMの設定 (デフォルト 138)
- `?speed=1.0`: 速度倍率の設定
- `?layer=3`: 透過背景モードの有効化
- `?hud=1`: 常時HUD表示
- `?spout=1`: Spout出力モード (HUDおよびランチャーを非表示)

## 16ビート・シームレスループ
本ビジュアルは16ビート（138 BPM基準）で完璧にループするように設計されており、VJSetsでの長時間のパフォーマンスでも不自然な継ぎ目が発生しません。