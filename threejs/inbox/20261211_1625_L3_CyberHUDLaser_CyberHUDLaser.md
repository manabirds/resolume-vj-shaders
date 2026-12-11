# CyberHUDLaser - Trance VJ Visual

トランス・サイケデリックイベント向けに設計された、最先端のサイバーHUD・レーザーマトリクス演出用WebGLビジュアルです。

## ビジュアルコンセプト
- **レイヤー3専用設計**: VJソフト (Resolume Arena 7) のLayer 3（オーバーレイ/加算合成）での使用を想定し、センターにDJロゴやメイン映像を配置できるクリーンな構図を維持しながら、周囲に精密な回転式HUDレティクルや立体的なスイーピングレーザーを展開します。
- **アンチホワイトアウト・エンジニアリング**: 高輝度なネオンエッジとコアのみが発光し、ディープな黒を保つACESToneMappingと調整済みのBloom/Afterimageパラメータにより、画面全体が白飛びする現象を防ぎます。

## Resolume & VJ Browser (Spout) セットアップ
1. Google Chrome (またはVJ Browser) で本HTMLファイルをロードします。
2. URLに `?layer=3` を付与してアクセスしてください（例: `http://localhost:8000/index.html?layer=3`）。これにより背景が完全な透過 (`alpha: true`) になります。
3. VJ Browser / Spout Senderプラグインを介してResolume Arena 7に映像を入力し、**Layer 3** に配置してブレンドモードを **Add** または **Screen** に設定します。

## キーボードショートカット
- **1 / 2 / 3**: 3種類の厳選されたトランスカラーパレットを即座に切り替え (Cyan/Magenta, Violet/Emerald, Gold/DeepBlue)。
- **B**: アフターイメージ（残像トレイル）エフェクトのオン/オフ切り替え。
- **Space**: ドロップ時のスピードオーバーレイ（一時的な高速回転・オーバードライブ）の切り替え。
- **画面クリック**: Web Audio API（マイク/ライン入力）をアクティブ化し、音楽のキック周波数にリアルタイム連動させます（未接続時は138BPMの自動キックフォールバック作動）。