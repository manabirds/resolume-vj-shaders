# ATTRACTOR_4f0c1f - ストレンジ・アトラクター翼 (Strange Attractor Wings)

## ビジュアルコンセプト (Visual Concept)
アイザワ差分カオス方程式 (Aizawa Differential Chaos Integration) に基づく数千個の位相空間座標が、ハイパーボリック・ポアンカレ円盤 (Hyperbolic Poincaré Disk) 空間上で翼状に分岐・発散するネオンフィラメントの群れを描き出します。中央の垂直コリドー部 (`abs(x) < 2.2`) は常に暗く透明に保持され、VJ時のDJロゴやクリーンなオーバーレイを完全にサポートします。

## ターゲットレイヤー & 配信設定 (Target Layer & VJ Setup)
- **Resolume Arena 7 ターゲット:** Layer 3 (Overlay / Additive & Alpha透明度サポート)
- **VJ Browser / Spout キャプチャ設定:** URLパラメータに `?layer=3&spout=1` を指定することで背景が完全に透過され、Chrome To Spout経由でResolumeへダイレクトに流し込むことができます。HUDやコントロールボタンはSpoutモード時に自動的に非表示となります。

## キーボード・マウス操作 (Controls)
- **[1] / [2] / [3]**: カラーパレットの切り替え (Cyan/Sapphire/Magenta, Emerald/Indigo/Rose, Gold/Red/Violet)
- **[Space]**: ドロップ・オーバードライブ (キックとブレスの強調)
- **[[] / []]**: BPMの微調整 (-1 / +1)
- **Shift + [[] / []]** (または **{ / }**): BPMの大幅調整 (-10 / +10)
- **[z] / [x]**: 速度倍率の半減 / 倍増 (0.125x ～ 8.0x)
- **[r]**: カメラ位置・BPM・速度のリセット
- **マウスドラッグ**: ビューのオービット回転 (ヨー / ピッチ)
- **マウスホイール**: ズームイン / アウト
- **矢印キー**: アンカー位置の移動 (Shift + 上下でZ軸移動)
- **[0]**: アンカー・カメラ位置のリセット
- **[c]**: コントロールウィンドウの呼び出し

## URLパラメータ (URL Parameters)
- `?layer=3`: 背景のアルファ透過を有効化 (Layer 3 VJモード)
- `?bpm=138`: 初期BPMの設定 (デフォルト: 138)
- `?speed=1.0`: 速度倍率の設定
- `?hud=1`: 常時HUDを表示
- `?spout=1`: Spout送信用にUI・HUDを完全に非表示化

## 16拍シームレスループ (16-Beat Seamless Loop)
すべての回転・周期・ブリージング運動は138 BPM基準の16拍 (LOOP_BEATS = 16) で完璧に同期し、カオス方程式の軌道とフェーズが途切れることなくシームレスに循環します。