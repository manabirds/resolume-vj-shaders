# レーザーファン (LaserFan / fc1699)

トランス音楽イベントおよびResolume Arena 7 (Layer 3 VJ Browser / Spout連携) 向けに特化した、高品位WebGL 3Dビジュアル作品です。

## ビジュアルコンセプト
- **テーマ名称**: レーザーファン (AsymmetricTopEmitterPendulum)
- **座標系**: 斜めスリットプレーン (Cartesian Canted Slit-Plane)
- **コアアルゴリズム**: 定常波干渉ノード (Standing-Wave Interference Nodes)
- **構図・カメラ**: 右上原点からの非対称斜めスイープ (Diagonal Asymmetric Sweep from Top-Right Origin)
- **モーション物理**: 重力振り子調和振動 (Gravitational Pendulum Harmonic Oscillation)
- **特徴**: 単一のモノリシックな頂点から放たれた16本の極細レーザーロッドが、位相をずらした振り子運動によって暗黒空間を斜めに切り裂きます。中央の特等席は常にクリアに保たれ、圧倒的なコントラストと奥行きを生み出します。

## Resolume Layer 3 連携設定 (?layer=3)
- 背景が完全透過 (Alpha Transparent) になり、Resolume Arena 7の **Layer 3 (Overlay / Additive)** に直接重ね合わせて合成するのに最適化されています。
- VJ Browser (Chrome to Spout) を用いてリアルタイムにSpoutテクスチャとしてResolumeへ取り込むことができます。

## キーボードショートカット
- **1 / 2 / 3**: カラーパレットの切り替え (Cyan/Magenta, Violet/Emerald, Gold/DeepBlue)
- **[ / ]**: BPMの増減 (-1 / +1)
- **Shift + [ / ] (あるいは `{` / `}`)**: BPMの大幅増減 (-10 / +10)
- **x / z**: 再生速度 (speedMul) の倍増 / 半減
- **r**: BPM、速度、カメラ位置・アングルのリセット
- **Space**: スピードオーバードライブ (長押し/トグルで加速)
- **c**: 独立したコントロールウィンドウの呼び出し

## マウス・操作方法
- **ドラッグ**: カメラのオービット回転 (視点角度の変更)
- **ホイール**: ズームイン / ズームアウト
- **矢印キー**: アンカー位置の移動

## URL パラメータ設定
- `?layer=3`: 背景透過モードの有効化 (デフォルト)
- `?bpm=138`: 基準BPMの設定
- `?speed=1.0`: 速度倍率の設定
- `?hud=1`: HUD常時表示
- `?spout=1`: Spout送出モード (UIやHUDを自動非表示)