# サイケデリック・万華鏡フラクタル (PsyKaleidoFractal_66e625)

## ビジュアルコンセプト (Visual Concept)
Poincare円盤の幾何学的表現に基づく、プラトン立体の高密度インスタンス化とKIFS（Kaleidoscopic Iterated Function System）フォールディングを組み合わせたトランス向けWebGL映像作品です。黒い空間の中に浮かび上がる鮮やかなネオンのエッジと、シンクロした美しい万華鏡のような変形が特徴です。

## Resolume Arena 7 統合手順 (Layer 4 Main Loop)
1. VJ Browser または Chrome から本ページをロードします。
2. `?layer=3` パラメータを付与することで、背景が透明化され Resolume 側のレイヤー合成に最適化されます。
3. Chrome to Spout 拡張機能を利用してキャプチャし、Resolume Arena 7 の **Layer 4** の入力ソースとしてアサインします。

## キーボードショートカット (Keyboard Controls)
- **1 / 2 / 3**: カラーパレットの切り替え（Cyan/Magenta, Violet/Emerald, Gold/DeepBlue）
- **B / b**: 残像効果 (AfterimagePass) の有効・無効切り替え
- **Space**: オーバードライブブースト（一時的な速度加速）
- **[ / ]**: BPMの増減（Shiftキー併用で±10）
- **x / z**: 速度の倍加 / 半減
- **r / R**: パラメータとカメラ位置のリセット
- **矢印キー**: アンカー位置の移動
- **0**: カメラ・アンカー位置のリセット

## マウス操作 (Mouse Controls)
- **ドラッグ**: カメラのオービット回転（ヨー / ピッチ）
- **ホイール**: ズームイン・ズームアウト

## URL パラメータ (URL Parameters)
- `?bpm=138`: 基準BPMの設定
- `?speed=1.0`: 速度倍率の設定
- `?layer=3`: 透過背景モードの有効化
- `?hud=1`: 常時HUD表示
- `?spout=1`: Spoutキャプチャ用のUI非表示モード

## 16拍子シームレスループ
すべての回転、フォールディング、万華鏡のエフェクトは16拍子（LOOP_BEATS = 16）のサイクルで完璧に同期してループするように設計されており、繋ぎ目のないライブ映像送出が可能です。

## コントロールウィンドウ
画面内で **C** キーを押す、または `threejs/control.html` を開くことで、別ウィンドウからリモートコントロールが可能です。