# パーティクルギャラクシー (ParticleGalaxy_9fd1c2)

トランス音楽イベントやVJプレイに特化した、高密度かつ有機的なスパイラルギャラクシービジュアルです。Resolume Arena 7のLayer 4（メインビジュアルループ）およびSpoutキャプチャに最適化されています。

## ビジュアルコンセプト
- **BarredSpiralNebula**: 銀対数スパイラルアームに沿って穏やかにシアリングする数千基の着色星間パーティクル。
- **Dark-Dominant Space**: 暗黒宇宙の深度を保ちつつ、輝く高密度コアとアクセントカラーがエネルギッシュに脈動。

## ターゲットレイヤーとSpout設定
- **Target Layer**: Layer 4 (Main Visual Loop)
- **VJ Browser Spout (Layer 3 transparency)**: URLに `?layer=3` を付加することで `WebGLRenderer` が透過背景モードになり、Resolumeのレイヤー合成が容易になります。配信・出力時は `?spout=1` でHUDを完全非表示にできます。

## 操作方法 (Keyboard & Mouse)
- **`1` / `2` / `3`**: カラーパレットの切り替え (Cyan/Magenta, Violet/Emerald, Gold/DeepBlue)
- **`[` / `]`**: BPMの増減 (-1 / +1)
- **`Shift` + `[` / `]`**: BPMの大きく増減 (-10 / +10)
- **`z` / `x`**: スピード倍率の半分 / 倍増
- **`Space`**: ドロップオーバードライブ (加速・キック強化)
- **`r`**: リセット (BPM・速度・カメラ位置の初期化)
- **`c`**: 外部コントロールウィンドウのオープン
- **マウスドラッグ**: カメラのオービット回転
- **ホイール**: ズームイン / アウト

## 16-beat Seamless Loop
全アニメーションは16ビート（138 BPM基準）のサイクルで完璧にシームレスループし、VJのロングミックスに対応します。

## URLパラメータ
- `?bpm=138`: 初期BPM設定
- `?speed=1.0`: スピード倍率
- `?layer=3`: 透過背景モード
- `?hud=1`: 常時HUD表示
- `?spout=1`: Spout出力モード（HUD非表示）