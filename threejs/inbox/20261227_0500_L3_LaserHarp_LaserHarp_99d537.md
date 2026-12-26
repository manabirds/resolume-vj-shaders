# LaserHarp_99d537 - Prismatic Light Filaments

## 概要 (Overview)
「LaserHarp_99d537」は、トランス音楽イベントやVJパフォーマンスに特化した、高精細な3Dレーザーハープビジュアルです。Hyperbolic Beam Intersection（双曲線ビーム交差）の概念に基づき、漆黒の空間に鋭いルビーとエメラルドの光のフィラメントと、エネルギーが脈動する半透明のライトシートが交差します。

## ターゲットレイヤー (Target Layer)
- **Resolume Arena 7**: Layer 3 (Overlay / Additive & Alpha transparent support)
- 画面背景は完全に黒（`alpha: true`）で描画され、オーバーレイ合成や加算合成に最適化されています。

## VJ Browser / Spout キャプチャ設定
Chrome To Spoutなどのブラウザキャプチャツールを使用する場合、URLパラメータに `?layer=3` を付与することで背景を透過させることができます。

## URLパラメータ (URL Parameters)
- `?layer=3`: 背景透過モード（Layer 3用）を有効化
- `?bpm=138`: 基準BPMを設定（デフォルト: 138）
- `?speed=1.0`: 再生速度の倍率を設定
- `?hud=1`: 常時HUDを表示
- `?spout=1`: Spout出力モード（UIやHUDを非表示）

## キーボードショートカット (Keyboard Controls)
- **1 / 2 / 3**: カラーパレットの切り替え (Cyan/Magenta, Violet/Emerald, Gold/DeepBlue)
- **B**: フォグ（大気エフェクト）のオン/オフ切り替え
- **Space**: ドロップオーバードライブ（速度・発光ブーストのトグル）
- **[ / ]**: BPMの増減 (-1 / +1)
- **Shift + [ / ] (あるいは { / })**: BPMの大きな増減 (-10 / +10)
- **x / z**: 再生速度を2倍 / 0.5倍に変更
- **r**: すべての設定（BPM、速度、カメラ）をデフォルトにリセット
- **c**: 外部コントロールウィンドウを開く

## マウス・カメラ操作 (Mouse & Camera Controls)
- **ドラッグ**: 視点のオービット回転 (Yaw / Pitch)
- **ホイール**: ズームイン / ズームアウト
- **矢印キー**: アンカー位置の移動
- **0**: カメラとアンカーの位置をリセット

## 16ビート・シームレスループ
アニメーションは16ビートの周期で完全に同期・ループするように設計されており、BPMが変わっても滑らかに拍に追従します。