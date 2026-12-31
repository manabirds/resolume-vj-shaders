# ヘックストンネル (HexTunnel / b3ec41)

## ビジュアルコンセプト (Visual Concept)
対称的なハニカム状の六角形セルのシリンダーが、濃い大気フォグの中へ後方へ吸い込まれゆくように展開するトランス向けメインビジュアル。同期したエッジ発光ウェーブが遠方の焦点へとリズミカルに伝播します。

## ターゲットレイヤー (Target Resolume Layer)
- **Layer 4 (Main Visual Loop)**

## VJ Browser / Spout キャプチャ設定
- Resolume Arena 7 連携時、ブラウザソースまたは Spout Receiver を使用して取り込みます。
- `?layer=3` パラメータを付与することで、WebGLRenderer の背景を透明化し、合成モードでの運用が可能です。

## キーボードショートカット (Keyboard Controls)
- `1`, `2`, `3`: カラーパレット切替 (Cyan/Magenta, Violet/Emerald, Gold/DeepBlue)
- `[`, `]`: BPM 増減 (-1 / +1)
- Shift + `[`, Shift + `]`: BPM 大幅増減 (-10 / +10)
- `z`, `x`: スピード倍率半減 / 倍増
- `Space`: ドロップ・オーバードライブ（スピード・挙動一時加速）
- `r`: 設定（BPM、スピード、カメラ位置）のリセット
- `c`: コントロールウィンドウの呼び出し

## マウス・カメラ操作 (Mouse & Camera Controls)
- **ドラッグ**: カメラの視点 (Yaw / Pitch) オービット回転
- **ホイール**: ズームイン / アウト

## URL パラメータ一覧
- `?bpm=138`: 初期BPM設定
- `?speed=1.0`: 速度倍率設定
- `?layer=3`: 透過背景モード有効化
- `?hud=1`: HUD常時表示
- `?spout=1`: Spout出力モード（HUD自動非表示）

## 16拍シームレスループ
本ビジュアルは138 BPMを基準とした16拍（LOOP_BEATS = 16）の完全な周期ループ構造を持ち、音楽の展開と完璧に同期します。