# オーロラヴェール「ツインベール」 (AuroraVeilTwinVeils)

## Visual Concept & Architecture
オーロラヴェール「ツインベール」は、トランスイベントのメインビジュアル（Resolume Layer 4）に特化した、クロス交差する大型の半透明オーロラリボンを描画するWebGLビジュアルです。ディープブラックの夜空と星空を背景に、エメラルドグリーンとバイオレットのグラデーションカーテンがゆっくりとうねり、キックやビートに合わせて発光強度がリズミカルに変化します。

## VJ Browser & Spout Capture Setup
- **Resolume Layer Target**: Layer 4 (Main Visual Loop)
- **Transparent Mode (?layer=3)**: ブラウザソースやVJ Browserで透過背景として取り込む場合は、URLパラメータに `?layer=3` を付与してください。
- **Spout Output**: `?spout=1` を付与すると、HUDやランチャーが非表示になり、Spoutキャプチャに最適なクリーン画面を出力します。

## Keyboard & Mouse Controls
- **[1] / [2] / [3]**: カラーパレット切替 (Cyan/Magenta, Violet/Emerald, Gold/DeepBlue)
- **[B]**: 残像（Afterimage）エフェクトのON/OFF切替
- **[Space]**: ドロップ・オーバードライブ（速度とダイナミクスが一時的に倍増）
- **[ / ]**: BPM増減 (Shift + `[` / `]` で±10)
- **[z] / [x]**: スピード倍率半減 / 倍増
- **[r]**: BPM・スピード・カメラ位置のリセット
- **[0]**: カメラアングル・ズームのリセット
- **ドラッグ**: カメラのオービット回転 (Yaw / Pitch)
- **ホイール**: ズームイン / アウト
- **矢印キー**: アンカー位置の移動 (Shift + 上下で前後Z軸移動)
- **[c]**: 別ウィンドウコントロールパネルの呼び出し

## 16-Beat Seamless Loop
138 BPMを基準として16拍（LOOP_BEATS = 16）の完全シームレスループ構造を構築しており、位相（loopPhase）が美しく循環するため、映像繋ぎ目のない完璧なループ素材として機能します。

## URL Parameters
- `?bpm=138`: 基準BPMの設定
- `?speed=1.0`: スピード倍率の設定
- `?layer=3`: 背景を透明にするWebGLRenderer透明モード
- `?hud=1`: 常時HUD表示
- `?spout=1`: Spout出力向けUI完全非表示モード