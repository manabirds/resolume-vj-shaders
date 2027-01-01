# LaserGrid_76b812 演出・操作ガイド

## ビジュアルコンセプト
Orthogonal neon pathways project across a dual floor-and-ceiling plane converging sharply at the horizon, punctuated by brilliant white-hot intersection nodes.トランス音楽の疾走感とサイバーパンクな没入感を最大化するため、暗黒の虚空空間に浮かぶリニアなグリッドフロアと天井が地平線に向かって収束するミニマルかつアグレッシブな3D空間を構築しています。

## レイヤー3 (Overlay / Additive) & VJ Browser キャプチャ
- 本アセットは **Resolume Arena 7** の **Layer 3 (Additive / Alpha Transparent)** で使用することを前提に設計されています。
- `?layer=3` クエリパラメータを使用することで、背景が完全なアルファ透明（`#000000` / Alpha 0）になり、下層レイヤーの映像と美しく合成されます。
- Chromeの「Chrome To Spout」や専用VJブラウザを用いれば、GPUアクセラレーションを維持したままResolumeへダイレクトにSpout入力可能です。

## キーボードショートカット
- **1 / 2 / 3**: カラーパレットの切り替え
  - `1`: Cyan / Magenta (サイバーシアン & ホットマゼンタ)
  - `2`: Violet / Emerald (ディープバイオレット & ネオンエメラルド)
  - `3`: Gold / DeepBlue (アンバーゴールド & ディープブルー)
- **[ / ]**: BPMの微調整 (-1 / +1)
- **Shift + [ / ] (`{` / `}` )**: BPMの大幅調整 (-10 / +10)
- **z / x**: 速度倍率の半減 / 倍増 (0.125x ～ 8.0x)
- **Space**: キック連動のオーバードライブ加速 (押している間加速)
- **r**: カメラ位置・BPM・スピードのデフォルトリセット
- **c**: コントロールウィンドウの呼び出し

## マウス・カメラ操作
- **ドラッグ**: カメラの視点（ヨー・ピッチ）を滑らかにオービット回転
- **ホイール**: ズームイン・ズームアウト

## URL パラメータ一覧
- `?layer=3`: レイヤー3用の透過背景モードを有効化
- `?bpm=138`: 基準BPMの設定 (デフォルト: 138)
- `?speed=1.0`: 速度倍率の初期値設定
- `?hud=1`: HUD情報を常時表示
- `?spout=1`: Spout出力モード（自動的にHUD等を非表示化）

## 16拍子シームレスループ
- アニメーションは 138 BPM における **16拍子 (LOOP_BEATS = 16)** で完全なループを構築しており、位相がずれることなくスムーズに周回します。