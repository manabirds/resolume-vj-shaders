# オービットリング (OrbitRings / 32f12d)

## ビジュアルコンセプト (Visual Concept)
極座標同心円構造（Polar Concentric Rings）とケプラーの法則に基づく軌道方程式を採用した、超薄型の幾何学オービットリング群。逆方向に回転する輝くサテライト（衛星）ポイントと、鮮やかな発光トレイルアークが立体的な空間を満たします。

## ターゲットレイヤーとSpoutキャプチャ (Target Layer & Spout)
- **Resolume Arena 7 ターゲット:** Layer 3 (Overlay / Additive & Alpha transparent support)
- **VJ Browser (Chrome To Spout):** URLパラメータ `?layer=3` を付与して読み込むことで、背景が完全にアルファ透過（透明）になり、Resolume上でアディティブ合成やオーバーレイとしてレイヤー3に重ね合わせることができます。

## キーボードコントロール (Keyboard Controls)
- **1, 2, 3:** カラーパレットの切り替え (Cyan/Magenta, Violet/Emerald, Gold/DeepBlue)
- **B:** トレイル・残像エフェクトの切り替え
- **Space (長押し/トグル):** スピードオーバードライブ (Overdrive Boost x2.5)
- **[ / ]:** BPMの増減 (-1 / +1)
- **Shift + [ / ] ({{ / }})**: BPMの大幅増減 (-10 / +10)
- **x / z:** 再生速度の倍速 / 半速 (Speed Multiplier)
- **r:** 初期状態へのリセット (BPM, スピード, カメラ)
- **0:** カメラ位置・アンカーのリセット

## マウス & ナビゲーション (Mouse & Camera)
- **ドラッグ (Drag):** ビューの回転 (Yaw / Pitch)
- **ホイール (Wheel):** ズームイン / ズームアウト
- **矢印キー (Arrow Keys):** アンカー位置の移動 (XY平面)

## URL パラメータ (URL Parameters)
- `?layer=3`: 背景アルファ透過有効化
- `?bpm=138`: 基準BPMの設定
- `?speed=1.0`: 速度倍率の設定
- `?hud=1`: 常時HUD表示
- `?spout=1`: Spout出力モード（HUDおよびランチャーを完全に隠す）

## 16拍シームレスループ (16-Beat Seamless Loop)
すべての回転・軌道・発光パルスは、138 BPM基準の16拍（LOOP_BEATS = 16）サイクルに完全に同期しており、VJプレイ時に継ぎ目のないシームレスなループを実現します。