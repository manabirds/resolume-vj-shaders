# ATTRACTOR_253d62 - ストレンジ・アトラクター翼 (Aizawa Attractor Wings)

## ビジュアルコンセプト
トランス音楽イベント向けの高精細WebGL演出ビジュアル。相空間トーラス上のアイカワ・アトラクター（Aizawa Attractor）の軌道をベースに、左右対称に広がるプラズマの翼（Wings）を構築。中央の垂直回廊（`abs(x) < 2.2`）は完全に黒く透過され、DJロゴやシンボルを配置した際に視認性を損なわない設計になっています。

## ターゲットレイヤー (Layer 3)
Resolume Arena 7の **Layer 3 (Overlay / Additive & Alpha transparent support)** で使用することを前提に設計されています。
- URLパラメータ `?layer=3` を付与することで、背景が完全なアルファ透過（Transparent Background）になります。

## VJ Browser (Chrome To Spout) 連携セットアップ
1. Google Chromeで本HTMLを開きます（例: `http://localhost:8080/ATTRACTOR_253d62.html?layer=3&spout=1`）。
2. VJ BrowserまたはChrome-to-Spoutキャプチャツールを起動し、該当ウィンドウを指定。
3. Resolume Arena 7のSource/Captureソースとして取り込み、Layer 3にアサインしてAdditiveまたはAlphaブレンドモードで合成します。

## キーボードショートカット
- **1 / 2 / 3**: カラーパレットの切り替え（Cyan/Magenta, Violet/Emerald, Gold/DeepBlue）
- **Space**: ドロップ・オーバードライブ（ブースト切り替え）
- **[ / ]**: BPMの増減 (±1 BPM)
- **Shift + [ / ]**: BPMの大幅増減 (±10 BPM)
- **z / x**: スピード倍率の半減 / 倍加
- **r**: すべての設定（BPM・スピード・カメラ）を初期状態にリセット
- **0**: カメラのアンカーおよび回転をリセット
- **Arrow Keys**: カメラのアンカー（注視点）をXY平面で移動
- **Shift + Arrow Up/Down**: カメラアンカーをZ軸方向に移動
- **c**: コントロールウィンドウのポップアップを開く

## マウスコントロール
- **ドラッグ**: 視点（アングル）のオービット回転
- **ホイール**: ズームイン / アウト

## URL パラメータ
- `?layer=3`: 背景をアルファ透過（透明）にする
- `?bpm=138`: 初期BPMを指定（デフォルト: 138）
- `?speed=1.0`: 速度倍率を指定
- `?hud=1`: HUD常時表示モード
- `?spout=1`: Spout出力モード（HUDおよびランチャーを隠す）

## 16-beat シームレスループ
すべての回転、軌道変動、シェーダーのアニメーションは16ビート（138BPM基準で約6.95秒）のサイクルで完璧にループするように構築されており、VJミックス時の繋ぎ目が一切発生しません。