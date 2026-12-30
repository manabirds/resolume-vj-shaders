# ASTROLABE_8e8ba3 (ArmillarySphericalLattice)

## Visual Concept & Theme
多軸ジンバル天体観測儀（アストロラーベ）をモチーフにした高精度WebGLレイヤービジュアル。中央の完全な暗黒空間（オープンセンター・ギャップ）を確保しつつ、幾何学的なブロンズ・真鍮調のリング、子午線エッチング、星図ポインターがリズミカルに回転・脈動します。

## Target Layer & VJ Integration
- **Resolume Arena 7 Layer:** Layer 3 (Overlay / Additive & Alpha Transparent)
- **VJ Browser (Chrome to Spout) Setup:** URLパラメータに `?layer=3` を付与することで背景が完全透過になり、Resolume側での加算合成・アルファ合成オーバーレイとして最適に動作します。

## Keyboard & Mouse Controls
- **`1` / `2` / `3`**: カラーパレット切替 (Cyan/Magenta, Violet/Emerald, Gold/DeepBlue)
- **`[` / `]`**: BPM微調整 (-1 / +1)
- **`Shift` + `[` / `]`** (または `{{` / `}}`): BPM大幅調整 (-10 / +10)
- **`z` / `x`**: スピード倍率変更 (x0.5 / x2.0)
- **`Space`**: ドロップ・オーバードライブ（ブースト切替）
- **`r`**: デフォルト設定へリセット
- **Mouse Drag**: カメラオービット回転 (Yaw / Pitch)
- **Mouse Wheel**: ズームイン / アウト
- **`c`**: コントロールウィンドウ呼出

## URL Parameters
- `?layer=3`: 背景透過モードの有効化
- `?bpm=138`: 基準BPMの設定
- `?speed=1.0`: 速度倍率の設定
- `?hud=1`: 常時HUD表示
- `?spout=1`: Spout出力モード（HUD自動非表示）

## 16-Beat Seamless Loop Architecture
すべての回転・脈動アニメーションは16ビート（138 BPM基準）のサイクルで完璧にループし、トランス楽曲のビルドアップからドロップへの展開に完全に同期します。