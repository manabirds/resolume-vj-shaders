# オービットリング「サターン」(OrbitRings / SaturnTilt)

傾いた巨大な土星型リング構造（Saturn Ring System）と、その軌道上を周回する発光衛星群および粒子群による、トランスイベント向け3DオーバーレイVisualです。
中心部分がクリーンに抜け、視認性の高い優雅なグラフィック構成となっています。

## レイヤー・オーバーレイ設計 (Layer 3)
- **Resolume Arena 7 / VJ Browser 推奨レイヤー**: Layer 3 (Overlay / Additive & Alpha)
- URLパラメータ `?layer=3` を付与することで背景が完全なアルファ透明 (`alpha: true`) になり、下層の映像トラックに美しく合成されます。
- アルファモード時は残像 (Afterimage) パスが自動的にオフになり、残像の蓄積による蓄光ノイズを防ぎます。

## 主な操作方法 (Keyboard & Mouse Controls)
- **[ 1 ] / [ 2 ] / [ 3 ]**: ネオンカラーパレット切替
  - `1`: Cyan / Magenta (Cyberpunk Trance)
  - `2`: Violet / Emerald (Acid Psytrance)
  - `3`: Gold / Deep Blue (Uplifting Trance)
- **[ Space ]**: ドロップ・オーバードライブ（発光量・速度アップ）
- **[ B ]**: 残像エフェクト (Afterimage Trails) ON/OFF トグル
- **[ [ ] / [ ] ]**: BPM ダウン / アップ (`Shift` 併用で ±10)
- **[ Z ] / [ X ]**: 再生速度 (speedMul) 0.5倍 / 2倍
- **[ R ]**: BPM・速度・カメラオフセット リセット
- **マウスドラッグ**: アングル回転 (Yaw / Pitch)
- **マウスホイール**: ズームイン / ズームアウト
- **矢印キー (Arrow Keys)**: 視点アンカー移動 (`Shift + Up/Down` で奥行き移動)
- **[ 0 ]**: カメラ角度・ズーム・アンカーリセット
- **[ C ]**: 外部コントロールウィンドウの起動

## URL パラメータ一覧
- `?layer=3`: 透明背景モード (Layer 3 用)
- `?bpm=138`: 初期BPM設定 (60 - 200)
- `?speed=1.0`: 初期スピード倍率 (0.125 - 8.0)
- `?hud=1`: BPM/Speed HUD を常時表示
- `?spout=1`: Spout送出モード (HUDやUIボタンを非表示化)

## 16-Beat シームレスループ仕様
- `LOOP_BEATS = 16` に基づき、すべての幾何学回転、シェーダーの波動、軌道衛星の周回が16ビート周期で正確に1周して完結します。VJの現場でループやビートエフェクトを重ねても継ぎ目なく完璧にシームレスに同期します。