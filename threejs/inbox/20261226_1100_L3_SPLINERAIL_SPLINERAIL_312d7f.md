# SPLINERAIL_312d7f - VJ Integration & Operation Guide

## 1. 視覚コンセプト (Visual Concept)
- **CentripetalSplineCage (スプラインレイル・フレーム)**: フレームの極外周（Safe Zoneの外側、半径 >= 0.55）に配置された7条のCatmullRomスプラインチューブと、その軌道上を疾走する発光フォトンビーズの群れ。
- 中央のセーフゾーン（Layer 1/2のDJロゴやVJアセット）を完全に空けたまま、周囲を取り囲む立体的なエネルギーケージを構築。
- トランス音楽のBPM 138に完全同期した16ビートのシームレスループ構造。

## 2. ターゲットレイヤー & VJキャプチャ設定 (Target Layer & Spout Setup)
- **Resolume Arena 7 連携**: Layer 3 (Additive / Alpha Transparent Overlay) で動作するように設計。
- **Chrome to Spout (VJ Browser)**: ブラウザのURLに `?layer=3` を付加することで、完全なアルファ透過背景（Transparent Alpha Background）が有効化され、Resolume上でベース映像やVJロゴとシームレスに合成可能。
  - 推奨URL: `http://localhost:5500/?layer=3`

## 3. キーボード・マウス操作 (Controls)
- **1 / 2 / 3**: カラーパレット切替 (Cyan/Gold, Violet/Emerald, Gold/DeepBlue)
- **Space**: ドロップ・オーバードライブ（速度と発光ブーストのトグル）
- **[ / ]**: BPM 微調整 (-1 / +1)
- **Shift + [ / ] ({{ / }})**: BPM 大幅調整 (-10 / +10)
- **z / x**: 速度倍率半減 / 倍増 (0.125x ~ 8.0x)
- **r**: カメラ位置・BPM・速度の完全リセット
- **矢印キー**: カメラの注視点アンカーをXY平面で移動
- **0**: カメラ・アンカーのデフォルト位置リセット
- **マウスドラッグ**: カメラのオービット回転 (Yaw / Pitch)
- **マウスホイール**: ズームイン / アウト
- **Cキー**: 別ウィンドウで独立コントロールパネルを開く

## 4. URLパラメータ (URL Parameters)
- `?layer=3`: 背景を透明化し、Layer 3オーバーレイモードを有効化
- `?bpm=138`: 基準BPMの設定
- `?speed=1.0`: 速度倍率の設定
- `?hud=1`: HUD常時表示モード
- `?spout=1`: Spoutキャプチャモード（UI/HUDを完全非表示に自動設定）

## 5. 16-beat シームレスループ
- すべてのアニメーションと数学的軌道は16ビート周期（BPM 138基準で約6.95秒）で完全にラップし、切れ目のない完璧なループを構築しています。