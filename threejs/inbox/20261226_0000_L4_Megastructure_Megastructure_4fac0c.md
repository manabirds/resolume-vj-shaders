# Megastructure_4fac0c - BismuthPyramidColonnade

## 概要 (Overview)
- **ビジュアルテーマ**: 神殿・メガストラクチャー飛行 (Megastructure / 4fac0c)
- **アセットスラッグ**: `Megastructure_4fac0c`
- **対象レゾルメレイヤー**: Layer 4 (Main Visual Loop)
- **コンセプト**: ビスマス結晶構造のテラス、ピラミッド状のモノリスが無限の回廊を形成し、ビートに同期した弾性反発モーションとコバルトオーラで発光するVJビジュアル。

## VJ Browser / Resolume 連携 (Spout Capture Setup)
- Chromeなどのブラウザで本ファイルをロードし、URLパラメータ `?layer=3` を付与することで背景が透明化 (`WebGLRenderer({ alpha: true })`) し、Resolume Arena 7 側の Spout Source (VJ Browser) として完璧に合成できます。
- デモ・本番時には `?spout=1` を付与することで、HUDやUI要素が自動非表示になり、クリーンな映像のみを高フレームレートでキャプチャ可能です。

## キーボードショートカット (Keyboard & Mouse Controls)
- **[1] / [2] / [3]**: カラーパレット切替 (CobaltNeon / VioletEmerald / GoldDeepBlue)
- **[B]**: 残像エフェクト (AfterimagePass) のON/OFF切替
- **[Space]**: ドロップ・オーバードライブ（一時的なスピード加速）
- **[[] / []]**: BPM微調整 (-1 / +1)
- **Shift + [ / Shift + ]**: BPM大調整 (-10 / +10)
- **[x] / [z]**: 再生スピード倍増 / 半減
- **[r]**: BPM・スピード・カメラ位置の初期化
- **マウスドラッグ**: カメラの視点オービット (Yaw / Pitch)
- **マウスホイール**: ズームイン・アウト
- **矢印キー**: アンカー位置の平行移動
- **[0]**: アンカー・視点リセット
- **[c]**: コントロールウィンドウの呼び出し

## 16拍子シームレスループ
- すべてのアニメーションおよびトランスフォームは、16拍子 (`LOOP_BEATS = 16`) の `loopPhase` (0.0〜1.0) に完全同期して循環するため、Resolume上でのループ素材として継ぎ目なく再生可能です。

## URL パラメータ一覧
- `?bpm=138`: 基準BPMの指定 (初期値: 138)
- `?speed=1.0`: 再生スピード倍率の指定
- `?layer=3`: 透過背景モードの有効化
- `?hud=1`: HUDの常時表示
- `?spout=1`: Spout送出向けUI完全非表示モード