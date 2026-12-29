# CORONADISK_d4f05c (コロナ・ダイポールディスク)

## 概要 (Overview)
トランス音楽イベント向けに最適化された、Layer 4専用の最先端WebGLビジュアル作品です。漆黒の宇宙空間（#020308 void）に配置されたエディントン・リム・ダークニング（Limb Darkening）を実装した星系コア、その周囲を取り巻く3層の半透明フレネルプラズマシェル、ダイポール磁気力線アーク、およびシンクロトロン放射ビームで構成されています。

## VJ Browser (Spout) キャプチャ設定
- **Target Layer:** Resolume Arena 7 - Layer 4 (Main Visual Loop)
- **Transparent Background Mode:** URLパラメータに `?layer=3` を付与することで、`WebGLRenderer({ alpha: true })` が有効になり、Resolume側でのレイヤー合成が容易になります。
- **Spout Output:** VJ Browser (Chrome To Spout) を使用してウィンドウをキャプチャしてください。

## キーボードショートカット (Keyboard Controls)
- `1`, `2`, `3`: カラーパレット切替 (Cyan/Cobalt/Gold, Magenta/Violet/Emerald, Gold/Amber/Cyan)
- `B`: トレイル効果／エフェクト切替
- `Space`: 瞬時エネルギードライブ（BOOST）ON/OFF
- `[` / `]`: BPM微調整 (-1 / +1)
- Shift + `[` / `]`: BPM大幅調整 (-10 / +10)
- `x`: 再生速度倍増 (x2)
- `z`: 再生速度半減 (/2)
- `r`: BPM・速度・カメラ位置の初期化
- `c`: 外部コントロールウィンドウのオープン

## マウス・カメラ操作 (Mouse & Camera Controls)
- **ドラッグ (Drag):** 視点のオービット回転 (Yaw / Pitch)
- **ホイール (Wheel):** ズームイン・アウト
- **矢印キー (Arrow Keys):** アンカー位置のXY移動
- **Shift + 矢印キー (Up/Down):** アンカー位置のZ（奥行き）移動
- `0`: カメラ位置およびアンカーの完全リセット

## URL パラメータ (URL Parameters)
- `?bpm=138`: 初期BPM設定
- `?speed=1.0`: 再生速度乗数設定
- `?layer=3`: 透過背景モードの有効化
- `?hud=1`: HUD常時表示
- `?spout=1`: Spout出力モード（HUD/起動ボタン非表示）

## 16-beat Seamless Loop
すべての回転・周期運動は16拍（LOOP_BEATS = 16）の完全シームレスループ構造を維持しており、BPMに同期して美しく循環します。