# DataStreamTunnelFiberBundles

## Visual Concept
データストリームトンネル「ファイバーバンドル」は、Trance音楽イベントやレゾルーム（Resolume Arena 7）でのライブビジュアル出力を想定した、高速で疾走感のある高精度WebGL3D空間演出です。中央の消失点に向かって流れる数千個の光ファイバー状のストランドと、ダークトーンで統一された幾何学的なトンネル構造が特徴です。

## Target Layer & VJ Setup
- **Target Resolume Layer**: Layer 4 (Main Visual Loop)
- **Spout Capture (Chrome to Spout)**: VJ Browserを経由してResolume Arenaへリアルタイム映像としてキャプチャします。
- **Transparent Background Mode**: URLパラメータ `?layer=3` を付与することで、背景をアルファ透過（alpha: true）に設定可能です。

## URL Parameters
- `?bpm=138`: 基準BPMの設定 (デフォルト: 138)
- `?speed=1.0`: 再生速度倍率
- `?layer=3`: 透過モード有効化
- `?hud=1`: 常時HUD表示
- `?spout=1`: Spout出力モード（UI・HUDを非表示化）

## Controls & Keyboard Hotkeys
- **1 / 2 / 3**: カラーパレットの切り替え (Cyan/Magenta, Violet/Emerald, Gold/DeepBlue)
- **B**: アフターイメージ（残像効果）の有効/無効切り替え
- **Space**: スピードオーバーード（一時的な高速・加速ブースト）
- **[ / ]**: BPMの増減 (-1 / +1)
- **Shift + [ / Shift + ]** (`{` / `}`): BPMの大幅増減 (-10 / +10)
- **z / x**: スピード倍率の半減 / 倍増
- **r**: すべての設定（BPM, スピード, カメラ）を初期状態にリセット
- **0**: カメラのアンカー・ズーム位置のリセット

## Mouse & Camera Navigation
- **ドラッグ**: 視点のオービット回転 (Yaw / Pitch)
- **ホイール**: ズームイン / アウト (0.5x ～ 2.5x)
- **矢印キー (Arrow Keys)**: アンカー位置のXY移動 (Shift + 上下でZ軸移動)

## 16-Beat Seamless Loop
すべてのパーティクルアニメーションおよびシェーダーの変異は16拍（16 Beats）の周期で完全にシームレスにループするように設計されており、Tranceのロングミックスやドロップに完璧に同期します。

## Control Window
アセットウィンドウ内で **'c'** キーを押すか、外部のコントロールパネル (`threejs/control.html`) を使用することで、別ウィンドウからBPMやパレット、エフェクトをライブコントロール可能です。