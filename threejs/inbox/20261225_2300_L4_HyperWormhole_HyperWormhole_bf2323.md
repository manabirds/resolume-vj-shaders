# HyperWormhole_bf2323 - VJ Integration Guide

## 概要 (Overview)
トランス音楽イベント向けに最適化された、最高峰のWebGLビジュアル作品です。「Log-Polar Vortex Tube」コンセプトに基づき、対数スパイラルチューブ内を疾走する光のエネルギー流と幾何学的ワームホール構造をレンダリングします。Resolume Arena 7へのSpout取り込みに完全対応しています。

## ターゲットレイヤー (Target Layer)
- **Resolume Layer 4** (メイン・ビジュアル・ループ)
- 背景透過モード (`?layer=3`) により、Layer 3でのオーバーレイ合成やブレンドモード活用にも対応。

## VJ Browser (Chrome to Spout) 設定
1. Google Chromeで本HTMLを開きます。
2. 窓枠やUIを非表示にするため、`?spout=1` パラメータを付与して起動することを推奨します（HUDやlauncherが自動的に隠れます）。
3. Spout SenderツールまたはChrome-to-Spoutプラグインを使用して、Resolume Arenaのソースとして取り込みます。

## キーボードコントロール (Keyboard Controls)
- **1 / 2 / 3**: カラーパレットの切り替え (Cyan/Violet, Emerald/Blue, Gold/DeepRose)
- **B**: 残像エフェクト (Afterimage) のON/OFF切り替え
- **Space**: 押している間、スピードとキックの過給 (Drop Overdrive) が有効化
- **[ / ]**: BPMの減算・加算 (1単位)
- **Shift + [ / ] ({{ / }})**: BPMの大幅増減 (10単位)
- **z / x**: 速度係数 (Speed Multiplier) の半減・倍増
- **r**: すべての設定（BPM・スピード・カメラ位置）を初期値にリセット
- **c**: コントロールウィンドウの呼び出し

## マウス・カメラ操作 (Mouse & Camera Controls)
- **ドラッグ**: 視点のヨー/ピッチ回転
- **ホイール**: ズームイン/アウト

## URLパラメータ (URL Parameters)
- `?bpm=138`: 初期BPMの設定
- `?speed=1.0`: 速度倍率の設定
- `?layer=3`: 透過背景モードの有効化
- `?hud=1`: HUDの常時表示
- `?spout=1`: Spout配信用モード（UIの自動非表示）

## 16拍子シームレスループ
本ビジュアルは16拍子（138 BPM基準で正確に同期）で完全にループする設計になっており、ライブパフォーマンス中の予期せぬ継ぎ目やズレを防ぎます。