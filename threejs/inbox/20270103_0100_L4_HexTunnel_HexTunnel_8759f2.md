# HexTunnel (HexTunnel_8759f2)

## Visual Concept
HexTunnel は、無限に続くシリンダー状のハニカム（六角柱）セルマトリクスが遠方のブラックホールのような消失点へ向かってリズミカルに発光波（パルス）を放つ、ハイエンドなトランス向け 3D ビジュアルです。対数極座標シリンダー構造とデュアル周波数リップル変調により、奥行き感と圧倒的なスピード感を生み出します。

## Target Resolume Layer
- **Layer 4 (Main Visual Loop)**

## VJ Browser Spout Capture Setup
Resolume Arena 7 への取り込みには Chrome to Spout (VJ Browser) を使用します。
- 透明背景モードで起動するには、URL に `?layer=3` を付加してください（例: `?layer=3&spout=1`）。
- `?spout=1` を指定すると、Spout 出力時に邪魔になる HUD やコントロールボタンが完全に非表示になります。

## Keyboard & Mouse Controls
- **1, 2, 3**: カラーパレットの切り替え (Cyan/Magenta, Violet/Emerald, Gold/DeepBlue)
- **B**: アフターイメージ（残像）エフェクトの有効/無効切り替え
- **Space**: スピードの瞬間オーバードライブ（ブースト）切り替え
- **[ / ]**: BPM の減算 / 加算 (60 〜 200)
- **X / Z**: 再生スピード倍率の倍加 / 半減 (0.125x 〜 8.0x)
- **R**: BPM、スピード、カメラ位置のデフォルトリセット
- **ドラッグ**: カメラの視点（ヨー / ピッチ）回転
- **ホイール**: カメラのズームイン / アウト
- **矢印キー**: アンカー（注視点）の移動
- **0**: カメラおよびアンカー位置のリセット

## URL Parameters
- `?bpm=138`: 初期 BPM の設定 (デフォルト: 138)
- `?speed=1.0`: 初期スピード倍率の設定
- `?layer=3`: 背景を透明にする Layer 3 モードの有効化
- `?hud=1`: 常時 HUD 表示
- `?spout=1`: Spout キャプチャ用に UI を非表示にするモード

## 16-Beat Seamless Loop
138 BPM において 16 ビート（約 6.95 秒）で完全にシームレスにループするように設計されており、トランスのビルドアップやドロップの構造と完璧に同期します。

## Popup Control Window
- ブラウザ画面内で **C** キーを押すか、外部コントロールパネル (`threejs/control.html`) を開くことで、Spout 出力画面を乱すことなく別ウィンドウからアセット切替、BPM、スピード、カメラパラメータをリモート制御できます。