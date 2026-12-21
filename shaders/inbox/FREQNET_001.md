# FREQNET_001 (ConstellationPulseNet)

- **ジャンル**: 周波数ノード・コンステレーション（解析的軌道・信号パルス・LEDオーバーレイ）
- **推奨レイヤー**: Layer 3（推奨ブレンド: Add / Screen）
- **概要**: 軌道ノード間を繋ぐレーザーエッジ上を信号パルスが高速伝送される幾何コンステレーション。

## パラメーター一覧
| パラメーター | デフォルト | 最小 | 最大 |
| :--- | :---: | :---: | :---: |
| `uSpeed` | 1 | 0 | 3 |
| `uScale` | 1 | 0.5 | 2 |
| `uGlow` | 1 | 0.2 | 2 |
| `uLinkDist` | 0.45 | 0.2 | 0.8 |
| `uPulseSpeed` | 2 | 0.5 | 5 |
| `uCenterDim` | 0.25 | 0 | 0.6 |
| `uAudioLow` | 0 | 0 | 1 |
| `uAudioMid` | 0 | 0 | 1 |
| `uAudioHigh` | 0 | 0 | 1 |
| `uAlphaMode` | true | - | - |
| `reverse` | `false` | - | - |
| `timeline` | `0.0` | `0.0` | `3600.0` |
| `blackCut` | `0.02` | `0.0` | `0.6` |
| `outputGain` | `1.0` | `0.1` | `3.0` |