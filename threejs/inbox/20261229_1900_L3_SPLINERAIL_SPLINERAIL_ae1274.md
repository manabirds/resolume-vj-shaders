# SPLINERAIL / ae1274 - VJ Visual Guide

## 概要 (Overview)
「スプラインレイル・フレーム (SPLINERAIL)」は、Trance音楽イベントやResolume Arena 7での使用に特化した、高精細なWebGL 3Dビジュアルです。中央の安全領域（DJロゴやVJレイヤー1/2の視界）を完全に保護しつつ、画面外周を包み込む6本のセントリピタル・キャットムルロム・スプライン（Catmull-Rom Centripetal Splines）と、それに沿って光り輝くフォトンビーズ群で構成されています。

## レイヤー設定 & Resolume 連携 (Layer 3 & VJ Browser Setup)
- **対象レイヤー**: Resolume Arena 7 **Layer 3** (加算合成 / オーバーレイ / α透過)
- **URLパラメータ**: `?layer=3` を指定することで背景が完全な透明（`alpha: true`, `clearAlpha: 0`）になります。
- **VJ Browser (Chrome to Spout)**: VJ Browserを使用して本HTMLをキャプチャし、Spout経由でResolumeにリアルタイム入力します。

## キーボードショートカット (Keyboard Controls)
- **1 / 2 / 3**: カラーパレットの切り替え (1: Cyan/Gold, 2: Violet/Emerald, 3: Magenta/Blue)
- **Space**: ドロップ・オーバードライブ（ブースト切り替え）
- **[ / ]**: BPMの増減 (-1 / +1)、Shift+`[` / Shift+`]`: ±10
- **z / x**: 速度倍率の半減 / 倍増 (0.125x ~ 8.0x)
- **r**: BPM、速度、カメラ位置のリセット
- **矢印キー**: アンカー位置（注視点中心）の移動 (Shift+上下で前後Z移動)
- **0**: カメラ・アンカー位置のリセット
- **c**: コントロールウィンドウの表示（ポップアップ制御）

## マウス操作 (Mouse Controls)
- **ドラッグ**: ビューのオービット回転 (Yaw / Pitch)
- **ホイール**: ズームイン / アウト (カメラ距離の調整)

## URL パラメータ (URL Parameters)
- `?layer=3`: 背景透明モード (Layer 3 Overlay)
- `?bpm=138`: 初期BPMの設定 (デフォルト: 138)
- `?speed=1.0`: 速度倍率の設定
- `?hud=1`: HUD常時表示
- `?spout=1`: Spout出力モード（HUDを自動非表示）

## 16-beat Seamless Loop
すべての回転、パルス、パーティクル移動は、138BPM基準の16ビート（約6.95秒）で完全にシームレスにループするように設計されており、ライブパフォーマンス中の不自然なつなぎ目を排除しています。