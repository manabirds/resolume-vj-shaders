# Megastructure Crystal Monoliths

## Visual Concept
MegastructureCrystalMonoliths は、神殿やメガストラクチャーの無限回廊を進む、トランス音楽特化型の超ハイエンド WebGL 3D ビジュアルです。幾何学的なアーチ、巨大なモノリス、そして浮遊するクリスタルモノリス群が空間を取り囲み、中心部の消失点に向かって無限に飛行します。表面は深い黒（ダークドミナント）を基調とし、エッジとコアのみが鮮やかなネオンカラーで発光します。

## Target Layer & Resolume Integration
- **Target Layer**: Layer 4 (Main Visual Loop)
- **VJ Browser (Chrome to Spout)**: VJツール（Resolume Arena 7など）へ Spout 経由でリアルタイムキャプチャ出力するための専用アセットです。
- **Transparent Background Mode**: URLパラメータ `?layer=3` を付与することで背景がアルファ透過モードになり、他のレイヤー素材との合成に最適化されます。

## URL Parameters
- `?bpm=138`: 基準BPMの設定（デフォルト: 138）
- `?speed=1.0`: 速度倍率の設定
- `?layer=3`: 透過背景モードの有効化
- `?hud=1`: 常時HUD表示
- `?spout=1`: Spout出力モード（UI・HUDを完全非表示）

## Controls & Keyboard Hotkeys
- **1 / 2 / 3**: カラーパレット切替 (Cyan/Magenta, Violet/Emerald, Gold/DeepBlue)
- **B**: Afterimage残像エフェクトのON/OFF切替
- **Space**: ドロップ・オーバーードライブ（速度一時2倍ブースト）
- **[ / ]**: BPMの増減 (-1 / +1) （Shift+[ / Shift+] で -10 / +10）
- **x / z**: 速度倍率の倍加 / 半減
- **r**: すべての設定（BPM・スピード・カメラ位置）をデフォルトにリセット
- **Arrow Keys**: カメラのアンカー位置をXY平面・Z軸方向に移動
- **0**: カメラのアンカー・ズーム・回転をリセット
- **Mouse Drag**: 視点（ヨー・ピッチ）のオービット回転
- **Mouse Wheel**: ズームイン・アウト

## 16-beat Seamless Loop
すべての回転・周期運動は 16ビート（16-beat）のループサイクルに完全同期しており、継ぎ目のないシームレスなループ再生を実現しています。VJのライブパフォーマンスに完全対応しています。

## Control Window
アセットウィンドウ内で **'c'** キーを押すか、独立したコントロールウィンドウ (`threejs/control.html`) を開くことで、別ウィンドウからBPMやパレット、スピードをリモートコントロールできます。