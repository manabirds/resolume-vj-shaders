# データストリームトンネル (DataStreamTunnel_558e93) - VJ Guide

## Visual Concept & Architecture
- **Concept**: HypercubeFiberStream
- **Target Layer**: Resolume Arena Layer 4 (Main Visual Loop)
- **Description**: 千条もの発光するデジタルマイクロダッシュが、直交するコリドー表面に沿って固定された中央カメラめがけてハイスピードで突進するトランス向けストリームトンネル。

## VJ Browser & Spout Setup
- ChromeからVJ Browser経由でResolume ArenaのSpout Sourceとして入力します。
- `?layer=3` パラメータを付与すると背景がアルファ透過モードになり、レイヤー合成が容易になります。
- `?spout=1` を付与するとHUDやコントロールUIが完全非表示になり、クリーンなキャプチャ映像を出力できます。

## Controls & Keyboard Hotkeys
- **[1] / [2] / [3]**: カラーパレット切替 (Cyan/Magenta, Violet/Emerald, Gold/DeepBlue)
- **[B]**: 残像エフェクト (Afterimage) トグル
- **[Space]**: スピードオーバードライブ (2倍速)
- **[ / ]**: BPM増減 (1単位), Shift+[ / Shift+]: BPM増減 (10単位)
- **[X] / [Z]**: 速度マルチライプライア 2倍 / 0.5倍
- **[R]**: 設定・カメラ位置リセット
- **マウスドラッグ**: カメラアングルオービット (視点回転)
- **マウスホイール**: ズームイン・アウト
- **矢印キー**: アンカー位置移動, **[0]**: アンカー・カメラリセット

## URL Parameters
- `?bpm=138`: 基準BPMの設定
- `?speed=1.0`: 速度倍率の設定
- `?layer=3`: 透過背景モード有効化
- `?hud=1`: 常時HUD表示
- `?spout=1`: Spout送出用UI非表示モード

## 16-beat Seamless Loop
- 16拍（138 BPM基準）の完全シームレスループ構造を構築しており、BGMの小節展開に完全に同期します。