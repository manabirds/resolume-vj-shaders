# LaserGrid (b10675) - VJ Browser & Resolume Guide

## 概要 (Overview)
LaserGrid は、トランスミュージックのライブパフォーマンスに特化した超高精細なWebGLグリッドフロア・天井の視覚表現です。パースペクティブに収束するレーザーグリッドと、発光するホワイトホットなノード交点が生み出す強烈な奥行き感を提供します。

## ターゲットレイヤー (Target Layer)
- **Resolume Arena 7**: `Layer 3` (Overlay / Additive / Alpha Transparent)
- VJ Browser (Chrome to Spout) を使用して、透明背景を維持したままResolumeへSpoutキャプチャ伝送を行います。
- URLパラメータ `?layer=3` を付与することで、WebGLRendererが完全なアルファ透過モードで起動します。

## VJ Browser キャプチャ設定 (Setup)
1. VJ Browserで本HTMLを開きます (`?layer=3&spout=1`)。
2. Spout出力ソースとしてChromeタブを指定し、Resolume Arena 7のLayer 3にアサインします。
3. ブレンドモードを **Additive** または **Screen** に設定し、黒背景を完全に透過させてレイヤー合成します。

## キーボード・マウス操作 (Controls)
- **1 / 2 / 3**: カラーパレットの切り替え (Cyan/Magenta, Violet/Emerald, Gold/DeepBlue)
- **Space**: ドロップ・オーバードライブ (スピードが一時的に2.5倍に跳ね上がります)
- **[ / ]**: BPM微調整 (-1 / +1)
- **Shift + [ / ]**: BPM大調整 (-10 / +10)
- **x / z**: 再生速度倍率の乗算 / 除算 (x2 / /2)
- **r**: すべてのパラメータおよびカメラ位置のリセット
- **0**: カメラアンカー・ズームのリセット
- **マウスドラッグ**: 視点のアングルオービット (Yaw / Pitch)
- **マウスホイール**: ズームイン / アウト
- **c**: コントロールウィンドウの呼び出し

## URLパラメータ (URL Parameters)
- `?layer=3`: 透明背景モード有効化
- `?bpm=138`: 初期BPM指定 (デフォルト: 138)
- `?speed=1.0`: 速度倍率指定
- `?hud=1`: 常時HUD表示
- `?spout=1`: Spout出力モード (HUDおよび不要なUIを自動非表示)

## 16ビート シームレスループ
内部アニメーションは138BPM基準の16ビート（`LOOP_BEATS = 16`）で完璧にループするように設計されており、長時間のトランスセットでも継ぎ目のない美しい循環を実現します。