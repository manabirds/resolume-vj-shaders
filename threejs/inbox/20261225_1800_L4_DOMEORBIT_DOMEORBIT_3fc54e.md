# DOMEORBIT (ジオデシック・LEDドーム) - VJ Loop Guide

## Visual Concept / ビジュアルコンセプト
3fc54eテーマに基づく「DOMEORBIT」は、頭上を覆う巨大なベベル加工オブシディアン（黒曜石）製ジオデシック・ドーム。埋め込まれたLEDペリメータースリップがエレクトリックシアン、ゴールド、バイオレットのグラデーションで発光し、内部のインバース・フレネル・ボリュメトリックライトシャフトが空間全体をスイープします。バス（キック）に連動してドームタイルが弾力的に呼吸し、ミドルレンジで滑らかに旋回します。

## Target Layer / ターゲットレイヤー
- **Resolume Arena 7**: Layer 4 (Main Visual Loop)
- 背景は完全なブラック（`#020308`）で、VJ Browser (Chrome to Spout) を通じてResolumeへ綺麗にブレンド・キャプチャされます。

## Spout Capture & Layer 3 Setup / VJブラウザ設定
- `?layer=3` パラメータをURLに付与すると、`WebGLRenderer({ alpha: true })` が有効化され、透過背景モード（Layer 3等でのオーバーレイ合成）として動作します。
- 例: `http://localhost:8080/index.html?layer=3&bpm=138`

## Keyboard Controls / キーボード操作
- **1 / 2 / 3**: カラーパレット切替 (Cyan/Gold/Violet, Violet/Emerald, Gold/DeepBlue)
- **[ / ]**: BPM増減 (-1 / +1)
- **Shift + [ / ]** (または `{` / `}`): BPM大幅増減 (-10 / +10)
- **z / x**: スピード倍率半減 / 倍増 (0.125x - 8.0x)
- **Space**: 演出ドロップ・オーバードライブ（スピード2倍ブースト切替、トグル）
- **r**: BPM、スピード、カメラ位置の初期化
- **c**: コントロールウィンドウの表示（ポップアップ制御用）

## Mouse & Camera Controls / マウス・カメラ操作
- **ドラッグ**: カメラの視点オービット（ヨー／ピッチ回転）
- **ホイール**: ズームイン／アウト
- **矢印キー**: アンカー（注視点）の移動

## URL Parameters / URL パラメータ
- `?bpm=138`: 基準BPMの設定
- `?speed=1.0`: スピード倍率の設定
- `?layer=3`: 透過背景モードの有効化
- `?hud=1`: 常時HUD表示
- `?spout=1`: Spout出力モード（HUDおよびランチャーを完全に隠蔽）

## 16-Beat Seamless Loop / 16ビート完全シームレスループ
すべての回転・アニメーション・シェーダーのタイムラインは16拍（16 Beats）周期で完全に同期・ループするように設計されており、VJのループ素材としてシームレスにつなぎ合わせることが可能です。