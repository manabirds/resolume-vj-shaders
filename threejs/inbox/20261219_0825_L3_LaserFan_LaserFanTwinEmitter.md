# LaserFanTwinEmitter

## 視覚コンセプト (Visual Concept)
トランス音楽イベント向けの圧倒的なレイザー演出を提供する「LaserFan TwinEmitter」。左右2つのエミッタから放たれる無数のレーザービームが交差し、X字型の強烈な立体グリッドを形成します。白熱するコアとネオンカラーのハローグロウが、暗黒の空間に鋭く浮かび上がります。

## Resolume Arena 7 連携 (Target Layer 3)
- **レイヤー設定:** Resolume Layer 3 (Add / Overlay モード推奨)
- **透過背景:** URLパラメータ `?layer=3` を付与することでWebGLRendererが完全なアルファ透明背景で動作し、下層クリップと合成可能です。
- **VJ Browser (Chrome to Spout):** VJ BrowserからSpout出力を行うことで、Resolumeへ超低遅延で映像を送り込めます。`?spout=1` を付与するとHUDやランチャーボタンが自動的に非表示になります。

## キーボードショートカット (Keyboard Controls)
- **1 / 2 / 3:** カラーパレットの切り替え (Cyan/Magenta, Violet/Emerald, Gold/DeepBlue)
- **B:** 残像エフェクト (AfterimagePass) のON/OFF切替
- **Space:** スピード・オーバードライブ (一時的な倍速ブースト)
- **[ / ]:** BPMの増減 (-1 / +1)
- **Shift + [ / ]:** BPMの大幅増減 (-10 / +10)
- **x / z:** スピード倍率の倍加 / 半減
- **r:** BPM、スピード、カメラ位置の初期化
- **Arrow Keys:** カメラアンカーの移動 (Shift併用でZ軸移動)
- **0:** カメラおよびアンカー位置のリセット
- **c:** 独立したコントロールウィンドウを開く

## URL パラメータ
- `?bpm=138`: 基準BPMの設定
- `?speed=1.0`: 速度倍率の設定
- `?layer=3`: 透過背景モードの有効化
- `?hud=1`: 常時HUD表示
- `?spout=1`: Spout出力モード (UI完全非表示)

## 16-Beat Seamless Loop
すべての回転・アニメーション・シェーダー挙動は16ビート周期で完璧に同期・ループするように設計されており、シームレスなVJクリップとして長時間の演奏でも破綻しません。