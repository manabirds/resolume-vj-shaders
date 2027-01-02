# DOMEORBIT_dabc1f - ジオデシック・LEDドーム

## Visual Concept / ビジュアルコンセプト
Tranceイベントおよび Resolume Arena 7 向けに最適化された、黒曜石と発光LEDラインで構成された巨大なジオデシック・ヘミスフィア（半球）ドーム空間です。下部からドーム内部へと伸びる逆フレネル型のボリューメトリック・ライトシャフトが、立体的な空間の奥行きを演出します。低音キックに合わせたドームタイルのわずかな変位と、16拍のシームレスなループ構成により、VJパフォーマンスに完全調和します。

## Target Resolume Layer & Setup / ターゲットレイヤー
- **Target Layer**: Layer 4 (Main Visual Loop)
- **VJ Browser Spout Setup**: `?layer=3` パラメータを付与することで、背景が透明化された WebGLRenderer({ alpha: true }) モードで動作し、Chrome To Spout / VJ Browser 経由で Resolume Arena のテクスチャキャプチャとしてシームレスに合成可能です。

## Keyboard & Mouse Controls / 操作方法
- **1 / 2 / 3**: カラーパレットの切り替え (Cyan/Magenta, Violet/Emerald, Gold/DeepBlue)
- **[ / ]**: BPM増減 (±1 BPM), Shift+[ / Shift+] (±10 BPM)
- **x / z**: 再生速度 (speedMultiplier) の倍加・半減
- **r**: BPM、速度、カメラ位置のリセット
- **0**: カメラアングル・ズームのリセット
- **Space**: スピードオーバードライブ (長押し中ブースト)
- **Mouse Drag**: カメラアングルのオービット回転
- **Mouse Wheel**: カメラのズームイン・ズームアウト
- **c**: 独立したコントロールウィンドウの呼び出し

## URL Parameters / URLパラメータ
- `?bpm=138`: 初期BPMの設定
- `?speed=1.0`: スピード倍率の設定
- `?layer=3`: 透過背景モードの有効化 (Resolumeレイヤー合成用)
- `?hud=1`: 常時HUD表示
- `?spout=1`: Spout出力モード (UI非表示)

## Seamless Loop / 16拍シームレスループ
すべての回転・周期アニメーションは 16拍 (16 Beats) を1サイクルとして完全に同期しており、ループの継ぎ目を感じさせないシームレスなVjループを実現しています。