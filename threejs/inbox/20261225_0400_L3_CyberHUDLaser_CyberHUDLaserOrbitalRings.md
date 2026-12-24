# CyberHUDLaser - Orbital Rings (VJ Browser & Resolume Arena 7 Guide)

## Visual Concept
サイバーHUD・レーザーマトリクス「オービタルリング」は、トランス系のライブ公演やフェスティバルに向けた超高精細WebGLビジュアルです。中央の40%エリアをクリア（ロゴやVJミキサーの配置用に最適）に保ちながら、精密なワイヤーフレームHUDレティクル、傾いたオービタルリング、微細なパーティクルダストがシンクロして展開します。

## Target Layer & VJ Setup
- **Resolume Arena 7 Layer:** Layer 3 (Overlay / Additive & Alpha transparent support)
- **Chrome to Spout / VJ Browser:** URLパラメータに `?layer=3&spout=1` を指定して起動することで、Spoutキャプチャに最適な透過背景・UI非表示モードになります。

## URL Parameters
- `?layer=3` : WebGLレンダラーの背景をアルファ透過（Transparent）にします。
- `?bpm=138` : 基準BPMを設定します（デフォルト: 138）。
- `?speed=1` : タイムスケール倍率（速度）。
- `?hud=1`   : 起動時からHUD情報を常時表示します。
- `?spout=1` : Spoutキャプチャ配信用にHUDとランチャーを完全非表示にします。

## Keyboard & Mouse Controls
- **`1`, `2`, `3`** : カラーパレット切替 (Cyan/Magenta, Violet/Emerald, Gold/DeepBlue)
- **`B`** : 残像エフェクト (AfterimagePass) の有効/無効切替
- **`Space`** : スピード＆キックのオーバードライブ加速 (Toggle)
- **`[` / `]`** : BPM微調整 (-1 / +1)
- **`Shift + [` / `Shift + ]`** : BPM大調整 (-10 / +10)
- **`z` / `x`** : スピード倍率半減 / 倍増
- **`r`** : すべての設定（BPM、スピード、カメラ位置）をデフォルトにリセット
- **マウスドラッグ** : カメラアングル（ヨー・ピッチ）のオービット回転
- **マウスホイール** : ズームイン・アウト
- **矢印キー** : アンカー（注視点）のXY移動
- **`0`** : カメラ位置・アンカーのリセット

## 16-beat Seamless Loop
このアセットは16拍（LOOP_BEATS = 16）の完全なシームレスループ構造を持っています。すべての回転やシェーダーアニメーションは`loopPhase` (0.0〜1.0) に同期しており、BPMが変動してもループの切れ目が生じません。

## Control Window
アセット画面上で **`c`** キーを押すか、別ウィンドウで `threejs/control.html` を開くことで、離れた場所からパレット切替やBPM、スピードをコントロール可能です。