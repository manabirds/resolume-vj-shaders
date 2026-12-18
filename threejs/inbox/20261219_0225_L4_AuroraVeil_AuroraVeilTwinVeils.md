### オーロラヴェール「ツインベール」(AuroraVeilTwinVeils) - Resolume Layer 4 Main Visual

夜空に美しく交差して揺らめく2重のオーロラカーテン（Twin Veils）を描いたトランス／アンビエントVJループWeb applicationsです。黒基調の漆黒の宇宙空間と緻密なノイズアニメーション、16ビート完全シームレスループ仕様により、Resolume Arena 7等のVJソフトウェアへ高品質な映像入力を提供します。

---

### 映像コンセプト・技術仕様
- **ターゲット層**: Layer 4 (Main Visual Loop)
- **メインビジュアル**: 交差する2つのオーロラカーテン（Twin Veils）＋背景の星団（Starfield）＋水平線の極光ダスト
- **シェーダー技術**: 厳格なAshima Simplex Noiseアルゴリズムによる頂点ディスプレイスメントとうねる縦縞（Striation）のGLSLシェーダー
- **安全設計**: 暗部優勢（Dark-Dominant Frame）、ACES Filmic ToneMapping (Exposure: 0.90)、高閾値Bloom Passにより画面中央の白飛び（Whiteout）を完全に防止
- **16 Beats Perfect Loop**: 138 BPMを基準に16小節（16 beats）周期で全波動・位相が綺麗に一周・ループ接続

---

### Resolume & VJ Browser Capture 設定手順
1. **透明背景出力 (Resolume Layer 3/4 合成用)**
   `?layer=3` パラメータをURLに付与することで、背景をアルファ透明化しアフターイメージをOFFに切り替えます。
   ```
   http://localhost:8000/?layer=3
   ```
2. **Spout直接キャプチャモード (VJ Browser)**
   `?spout=1` を指定すると、UIテキストやランチャーボタンが自動で非表示化され、クリアなキャプチャ映像を送信できます。
   ```
   http://localhost:8000/?spout=1&layer=3
   ```

---

### リアルタイムキーボード／マウス操作一覧

| キー / 操作 | 動作内容 |
|---|---|
| **1** | カラーパレット 1: Standard Aurora (Emerald Green / Violet) |
| **2** | カラーパレット 2: Electric VJ (Cyan / Magenta) |
| **3** | カラーパレット 3: Solar Storm (Gold / Deep Blue) |
| **B** | アフターイメージ（残像トレイル）のON/OFF切り替え |
| **Space** | ドロップオーバードライブ (押している間速度1.5x/2xブースト) |
| **[ / ]** | BPMの減速 / 加速 (-1 / +1 BPM)。Shiftキー併用で -10 / +10 BPM |
| **x / z** | スピード倍率の倍加 (x2) / 半減 (/2) |
| **r** | BPM・スピード倍率・カメラパラメータの全リセット |
| **マウスドラッグ** | カメラのアジマス（左右回転）・ピッチ（上下回転）操作 |
| **マウスホイール** | カメラのズームイン / ズームアウト |
| **矢印キー (← → ↑ ↓)** | カメラ注視点（アンカー）のXY移動 (Shift+↑/↓でZ軸移動) |
| **0** | カメラ視点・アンカーのアタッチ位置リセット |
| **c** | 外部コントロールウィンドウの立ち上げ (VJ Control Popup) |

---

### URLパラメータ一覧
- `bpm=138`: 初期BPM設定 (デフォルト: 138)
- `speed=1.0`: 初期アニメーション速度倍率
- `layer=3`: 透明背景モード有効化
- `hud=1`: HUD常時表示モード
- `spout=1`: UI完全隠蔽 Spout出力モード