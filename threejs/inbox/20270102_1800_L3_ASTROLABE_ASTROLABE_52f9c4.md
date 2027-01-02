# ASTROLABE (ASTROLABE_52f9c4) - VJ Operational Guide

## Visual Concept & Architecture
アストロラーベ（多軸ジンバル天体観測儀）をテーマにした、トランス音楽向けの高精細WebGL 3Dビジュアルです。中央のオープンな暗部キャビティ（DJロゴ配置用）を取り囲む多軸ネスト構造のメタリックアーミラリーリングと、エッチングされたメリディアン目盛り、黄道帯の軌道アーク、スターポインタ針が美しく調和しています。Bass（キック）に連動してジンバル全体のパルス拡張と発光が同期します。

## Target Layer & VJ Integration
- **Target Layer:** Resolume Arena 7 - Layer 3 (Overlay / Additive & Alpha transparent support)
- **Spout Capture Setup:** Chromeブラウザで本アセットを独立ウィンドウとして開き、VJ Browser (Chrome to Spout) を用いてResolume ArenaのLayer 3にキャプチャ入力します。URLパラメータ `?layer=3` により背景が完全なアルファ透明（#000000, 0）になります。

## URL Parameters
- `?layer=3`: アルファ透過背景を有効化 (Spout出力用)
- `?bpm=138`: 基準BPMの設定 (デフォルト: 138)
- `?speed=1.0`: モーション全体の速度倍率
- `?hud=1`: HUD情報を常時表示
- `?spout=1`: Spoutキャプチャモード（UI/HUDを完全に非表示化）

## Keyboard & Mouse Controls
- **'1', '2', '3':** カラーパレットの切り替え (1: Cyan/Magenta, 2: Emerald/Violet, 3: Gold/DeepBlue)
- **'B':** 残像・トレイル効果のトグル
- **'Space':** スピード / キックのオーバードライブ・ブースト（1.8倍速）
- **'[' / ']':** BPMの微調整 (-1 / +1)
- **Shift + '[' / ']':** BPMの大幅調整 (-10 / +10)
- **'x' / 'z':** スピード倍率の倍加 / 半減
- **'r':** すべてのパラメータおよびカメラ位置をデフォルトにリセット
- **マウスドラッグ:** カメラのオービット回転 (ヨー / ピッチ)
- **マウスホイール:** カメラのズームイン / アウト
- **矢印キー:** アンカーポイント（注視点）の移動
- **'0':** カメラ位置およびアンカーのリセット

## 16-Beat Seamless Loop
すべての回転・アーク軌道・シェーダーアニメーションは16拍（16-beat）の整数サイクルで完全に同期・ループするように設計されており、ミックスやライブセット中のシームレスなループ再生に完全対応しています。

## Control Window
画面上で **'c'** キーを押すか、外部コントロールウィンドウ (`threejs/control.html`) を開くことで、Spout出力を妨げることなく別ウィンドウからBPM、スピード、パレット、カメラをリモート制御可能です。