# TENSEGRITY (5d3abb) - VJ Visual Guide

## 概要
硬質な圧縮支柱が浮遊し、可視化された高張力ワイヤーネットワークによって空間に不確定平衡状態で保持されるキネティック彫刻のトランス向けWebGLビジュアルです。

## ターゲットレイヤー
- **Resolume Arena 7 Layer 3 (Overlay / Additive & Alpha Transparent)**
- `?layer=3` パラメータにより背景透過モード（`alpha: true`）で動作します。

## VJ Browser (Chrome to Spout) セットアップ
1. VJ Browserにて本HTMLをロードします（`?layer=3&spout=1` を付与するとSpout送出時に不要なHUDが自動非表示になります）。
2. Resolume Arena 7のソースとしてChrome Capture / VJ Browserプラグインを指定し、Layer 3にルーティングします。
3. ブレンドモードを **Additive** または **Alpha** に設定して背面のレイヤーと合成します。

## キーボードショートカット
- **1 / 2 / 3**: カラーパレットの切り替え（Cyan/Magenta, Violet/Emerald, Gold/DeepBlue）
- **B**: トレイル効果のトグル
- **Space**: オーバードライブ（モーションスピードの一時的な倍速ブースト）
- **[ / ]**: BPMの微調整 (-1 / +1)
- **Shift + [ / ] (または { / })**: BPMの大幅調整 (-10 / +10)
- **z / x**: スピード倍率の半減 / 倍増
- **r**: すべての設定（BPM、スピード、カメラ位置）をデフォルトにリセット
- **矢印キー**: アンカー位置の移動（Shift同時押しでZ軸移動）
- **0**: カメラアンカーおよびズームのリセット

## マウス操作
- **ドラッグ**: 視点のオービット回転 (Yaw / Pitch)
- **ホイール**: ズームイン / アウト

## URL パラメータ
- `?bpm=138`: 基準BPMの設定
- `?speed=1.0`: 速度倍率の設定
- `?layer=3`: 背景透過モードの有効化
- `?hud=1`: 常時HUD表示
- `?spout=1`: Spout出力向けUI隠蔽モード

## 16拍完全シームレスループ
本ビジュアルは138BPM基準の16拍（LOOP_BEATS = 16）で完全に同期したループ構造を持ち、ループ境界で完全に初期状態へシームレスに復帰します。