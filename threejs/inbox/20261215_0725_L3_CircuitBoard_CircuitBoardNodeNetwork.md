# CircuitBoardNodeNetwork - VJ Visual Guide

## 概要 (Visual Concept)
サーキットボード「ノードネットワーク」をテーマにした、トランス音楽イベント向けのハイエンドなWebGLビジュアルです。ダークな空間に発光するノードとトレース、浮遊するデータドットがシンクロし、エレクトロニックかつ未来的で深みのある空間を演出します。

## ターゲットレイヤー (Target Layer)
- **Layer 3 (Overlay / Additive & Alpha transparent support)**
- `?layer=3` パラメータを使用することで、背景が透明になり、Resolume Arena 7等のミキサーで加算合成やオーバーレイ合成として他のレイヤーと美しく重ね合わせることができます。

## VJ Browser (Chrome To Spout) キャプチャ設定
1. Chrome等のブラウザで本HTMLファイルを `?layer=3&spout=1` を付与して開きます。
2. VJ BrowserまたはChrome To Spoutプラグインを使用し、該当ウィンドウをSpout/Syphonソースとしてキャプチャします。
3. Resolume Arena 7のLayer 3にアサインし、ブレンドモードを「Add」または「Screen」に設定することで最高のライブ効果が得られます。

## キーボードショートカット (Keyboard Controls)
- **1 / 2 / 3**: カラーパレットの切り替え (Cyan-Magenta / Violet-Emerald / Gold-DeepBlue)
- **B**: アフターイメージ (モーションブラー) トレイルのON/OFF切替
- **Space**: スピードオーバードライブ (一時的な倍速ブースト)
- **[ / ]**: BPMの増減 (Shift押下で±10)
- **z / x**: スピード倍率の半減 / 倍増
- **r**: すべての設定・カメラ位置をデフォルトにリセット
- **0**: アンカーおよびズームのリセット
- **矢印キー**: アンカー位置の移動 (Shift + 上下で奥行き移動)

## マウス操作 (Mouse Controls)
- **ドラッグ**: 視点のオービット回転 (Yaw / Pitch)
- **ホイール**: ズームイン / アウト

## URLパラメータ (URL Parameters)
- `?bpm=138`: 初期BPMの設定 (デフォルト: 138)
- `?speed=1`: スピード倍率の設定 (デフォルト: 1)
- `?layer=3`: 透過背景モードの有効化
- `?hud=1`: 常時HUD表示
- `?spout=1`: Spout出力モード (HUDおよびランチャーを完全に非表示化)

## 16拍子シームレスループ
本ビジュアルは16拍子 (16 Beats) を1周期として完全に同期・ループする設計になっており、ライブパフォーマンス中の展開が自然につながります。

## ポップアップコントロールウィンドウ
アセット画面内で **'c'** キーを押すか、外部のコントロールパネル (`threejs/control.html`) を開くことで、別ウィンドウからBPMやパレット、スピードなどを統合制御できます。