# スターワープ (StarWarp - Starfield Warp)

## Visual Concept / ビジュアルコンセプト
宇宙空間の深部へ突入するハイパードライブ状態を描いた超高精細WebGLビジュアル。中心の消失点から放射状に伸びる星屑のベクターラインが加速感を創出し、トランス音楽の疾走感と完全にシンクロします。

## Target Layer / 対象レイヤー
- **Resolume Arena 7**: Layer 4 (Main Visual Loop)
- **VJ Browser (Chrome To Spout)** を介してResolumeへリアルタイム映像として入力。

## Setup for Spout & VJ Browser / VJブラウザ設定
- 透明背景モードを使用する場合はURLパラメータに `?layer=3` を付与してください。
- 例: `http://localhost:8080/index.html?layer=3&bpm=138`

## Controls / キーボード・マウス操作
- `1` / `2` / `3`: カラーパレット切替
- `Space`: スペース・ブースト（過給加速のON/OFF切り替え）
- `[` / `]`: BPM微調整 (-1 / +1)
- `Shift` + `[` / `?`: BPM大調整 (-10 / +10)
- `z` / `x`: スピード倍率半減 / 倍増
- `r`: 設定のリセット
- `c`: コントロールウィンドウの表示
- マウスドラッグ: カメラアングルのオービット回転
- マウスホイール: ズームイン・アウト

## URL Parameters / URLパラメータ
- `?bpm=138`: 基準BPMの設定
- `?speed=1.0`: 速度倍率の設定
- `?layer=3`: 透過背景モードの有効化
- `?hud=1`: 常時HUD表示
- `?spout=1`: Spout出力モード（UI・HUDの完全非表示）

## 16-Beat Seamless Loop / 16ビートシームレスループ
アニメーションは16ビートの周期で完全にループし、ライブセット中のいかなるタイミングでも継ぎ目なく滑らかな視覚的循環を保ちます。