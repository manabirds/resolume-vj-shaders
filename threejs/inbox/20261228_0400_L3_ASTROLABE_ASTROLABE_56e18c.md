# ASTROLABE (56e18c) - VJ Visual Guide

## 概要 (Overview)
アストロラーベ（多軸ジンバル天体観測儀）をテーマにした、トランス音楽イベント向けの高精細WebGL 3Dビジュアルです。中央にDJロゴ用のオープンスペース（ダークセンター）を確保しつつ、多軸のネスト化されたジンバルリング、エッチングされた子午線、黄道軌道アーク、スター・ポインターニードルがダイナミックに回転・脈動します。

## レイヤー・Spout連携 (Resolume Layer 3 Integration)
- **Target Layer**: Resolume Arena 7 - Layer 3 (Overlay / Additive & Alpha transparent support)
- **Spout Capture**: Chromeで「VJ Browser (Chrome To Spout)」を使用し、`?layer=3` パラメータを付与してロードすることで、背景が透明化されResolume上で合成可能になります。

## URLパラメータ (URL Parameters)
- `?layer=3`: 背景を透明化し、Layer 3オーバーレイモードを有効化。
- `?bpm=138`: 基準BPMの設定 (デフォルト: 138)。
- `?speed=1.0`: 速度倍率の設定。
- `?hud=1`: 常時HUDを表示。
- `?spout=1`: Spout出力モード（UI・HUD非表示）。

## キーボードショートカット (Keyboard Controls)
- `1` / `2` / `3`: カラーパレットの切り替え (Cyan/Magenta, Violet/Emerald, Gold/DeepBlue)
- `[` / `]`: BPM微調整 (-1 / +1)
- `Shift + [` / `Shift + ]`: BPM大幅調整 (-10 / +10)
- `x` / `z`: 速度倍率の倍加 / 半減
- `r`: すべての設定（BPM、スピード、カメラ位置・アングル）をデフォルトにリセット
- `Space`: ドロップ・オーバードライブ（一時的に加速・キックパルス増幅）
- `c`: コントロールウィンドウの呼び出し

## マウス・カメラ操作 (Mouse & Camera)
- **ドラッグ**: 視点のオービット回転 (Yaw / Pitch)
- **ホイール**: ズームイン / ズームアウト
- **16拍シームレスループ**: すべての回転・アニメーションは16拍で完全にループし、DJミックスのビートに完全に同期します。