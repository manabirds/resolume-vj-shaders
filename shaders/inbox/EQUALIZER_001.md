# EQUALIZER_001 (SymmetricEqLed)

- **ジャンル**: イコライザー（対称LEDスペクトラムバー・ピークホールド・LEDオーバーレイ）
- **推奨レイヤー**: Layer 3（推奨ブレンド: Add / Screen）
- **概要**: [Layer3 / Blend: Add or Screen] 左右対称のLEDスペクトラムイコライザーとピークホールド演出。

## パラメーター一覧
| パラメーター | デフォルト | 最小 | 最大 |
| :--- | :---: | :---: | :---: |
| `uSpeed` | 1.2 | 0 | 4 |
| `uBarCount` | 18 | 8 | 32 |
| `uSegments` | 20 | 8 | 40 |
| `uAudioLow` | 0 | 0 | 1 |
| `uAudioMid` | 0 | 0 | 1 |
| `uAudioHigh` | 0 | 0 | 1 |
| `uAlphaMode` | true | - | - |
| `reverse` | `false` | - | - |
| `timeline` | `0.0` | `0.0` | `3600.0` |
| `blackCut` | `0.02` | `0.0` | `0.6` |
| `outputGain` | `1.0` | `0.1` | `3.0` |