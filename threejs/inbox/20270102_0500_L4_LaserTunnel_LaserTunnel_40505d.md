# LaserTunnel (PrismaticRingLaserPassage)

## ビジュアルコンセプト (Visual Concept)
トランス音楽の圧倒的な疾走感とレイブ空間のレーザー演出を具現化した、幾何学的なレーザートンネルビジュアルです。中央の消失点に向かって無限に吸い込まれる同心円状のレーザーリングと、ダークな鏡面フロアに反射するネオン光、空間を漂う微細なボリュメトリックヘイズが融合し、深みのある圧倒的な奥行きを生み出します。

## ターゲットレイヤー & Resolume連携 (Target Layer & VJ Setup)
- **Resolume Arena 7 ターゲット:** Layer 4 (Main Visual Loop)
- **Chromatix / VJ Browser (Chrome to Spout) キャプチャ設定:**
  - URLパラメータ `?layer=3` を付与することで背景が透明化 (`alpha: true`) し、Resolume側での合成が容易になります (例: `http://localhost:5173/index.html?layer=3`)。
  - Spout出力モード (`?spout=1`) では、HUDおよび起動ボタンが自動的に非表示になり、純粋な映像出力を維持します。

## 16拍子シームレスループ (16-Beat Seamless Loop)
138 BPMを基準とした16拍子 (`LOOP_BEATS = 16`) の完全な循環ループ構造を採用しており、ビジュアルの展開やアニメーションが自然にシームレスループします。

## キーボードショートカット (Keyboard Controls)
- **[1 / 2 / 3]:** カラーパレット切り替え (Cyan/Magenta, Violet/Emerald, Gold/DeepBlue)
- **[B]:** トレイル/エフェクト切り替え
- **[Space]:** スピードオーバードライブ (長押し/トグルで加速)
- **[ / ]:** BPM微調整 (-1 / +1)
- **Shift + [ / ]:** BPM大調整 (-10 / +10)
- **[z / x]:** スピード倍率変更 (0.25x 〜 8.0x)
- **[r]:** カメラ・BPM・スピードのリセット
- **[c]:** コントロールウィンドウの呼び出し

## マウス・カメラ操作 (Mouse & Camera Controls)
- **ドラッグ:** 視点のヨー/ピッチ回転（オービット）
- **ホイール:** ズームイン/アウト
- **矢印キー:** アンカー位置の移動
- **[0]:** カメラ・アンカー位置のリセット

## URLパラメータ (URL Parameters)
- `?bpm=138`: 初期BPMの設定
- `?speed=1.0`: 速度倍率の設定
- `?layer=3`: 背景透過モード（Layer 3/4合成用）
- `?hud=1`: HUD常時表示
- `?spout=1`: Spout配信モード（UI・HUD完全非表示）