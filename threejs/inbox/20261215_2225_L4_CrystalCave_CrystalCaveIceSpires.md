# クリスタルケイブ「アイススパイア」 (CrystalCave / IceSpires)

暗闇に包まれた巨大な氷の洞窟（Crystal Cave）と、急峻に立ち並ぶ氷柱（Ice Spires）をフィーチャーしたTrance Musicイベント向けWebGL VJループアセットです。
Resolume Arena 7 などのVJソフトウェアにおいて **Layer 4（メインビジュアルループ）** での単体出力、または **Layer 3（アルファ透明オーバーレイ）** での合成出力に最適化されています。

---

## 演出コンセプト & Visual Features

1. **Dark Faceted Crystal Clusters (InstancedMesh)**
   - 高密度に配置された氷柱・晶洞が画面全域をフレーム状に囲みます。
   - 暗部を漆黒に保ちつつ、幾何学エッジとInner Glow脈動が冷徹なネオンブルー/マゼンタのフレネル光を放ちます。
2. **Center Hero Crystal Structure**
   - 洞窟中央に浮かぶ巨大氷晶クラスター。16ビート周期 (`LOOP_BEATS = 16`) に合わせて滑らかに全角回転し、シームレスなルーピングを実現します。
3. **Volumetric Light Shafts (God Rays)**
   - 洞窟天井の割れ目から差し込む透明度の高い光の束。キック・BPMに同期して神秘的に明暗を繰り返します。
4. **Anti-Whiteout & High Contrast HDR Tuning**
   - `ACESFilmicToneMapping` (Exposure 0.90) と `UnrealBloomPass` (High Threshold 0.82 / Low Strength 0.45) により、画面中央が白飛び（Whiteout）することなく、常に深みのある暗闇と鋭いネオンエッジのコントラストを維持します。

---

## Target Resolume Layer Setup

- **Resolume Layer 4 (Main Visual Loop)**: 通常出力モード（デフォルト）。背景にダークな岩肌と洞窟奥行きが描画されます。
- **Resolume Layer 3 (Transparent Overlay)**: URLに `?layer=3` を付与することで背景を完全透明アルファにし、下位レイヤー（Layer 1〜2）の映像と合成可能になります。

---

## URL Parameters

| Parameter | Options / Default | Explanation |
| :--- | :--- | :--- |
| `bpm` | `60` ~ `200` (Default: `138`) | 楽曲のBPM。16ビートシームレスループおよびキックパルスに同期します。 |
| `speed` | `0.125` ~ `8.0` (Default: `1.0`) | 全体の再生速度倍率。 |
| `layer` | `3` | `?layer=3` で背景透明モード (WebGL clearAlpha = 0, Afterimage OFF) に切り替わります。 |
| `hud` | `1` | `?hud=1` でBPM/SPEED表示HUDを常に画面左上に表示します。 |
| `spout` | `1` | `?spout=1` でVJ Browser (Chrome To Spout) 経由の出力時にUI/HUDを完全に非表示にします。 |

---

## Keyboard Controls (VJ Operation)

### カラーパレット切り替え
- **`1`**: Cyan / Ice-Blue / Magenta (氷河・サイバー色)
- **`2`**: Violet / Emerald / Deep Teal (神秘的な毒蓮・エメラルド色)
- **`3`**: Gold / Deep Blue / Solar Frost (太陽光線と深海氷色)

### VJ エフェクト & テンポコントロール
- **`Space`**: ドロップ/ビルドアップ用オーバーロード（速度・キック強度が2倍に増幅）
- **`B`**: 残像（Afterimage Trails）のON / OFF 切り替え
- **`[` / `]`**: BPMを -1 / +1 調整
- **`Shift` + `[` / `]`** (または `{` / `}`): BPMを -10 / +10 調整
- **`x` / `z`**: 再生速度を 2倍 / 0.5倍 に切り替え
- **`r`**: BPM(138)・Speed(1.0)・カメラ位置の初期化

### カメラアングル調整 (Mouse & Keyboard Offset)
- **マウスドラッグ (Left Click + Drag)**: カメラのアジマス（Pan/Tilt）手動旋回
- **マウスホイール (Scroll)**: ズームイン / ズームアウト (`0.5x` ~ `2.5x`)
- **矢印キー (`←` `→` `↑` `↓`)**: カメラ注視点 (Anchor) のXY平面移動
- **`Shift` + `↑` / `↓`**: カメラ注視点 (Anchor) の前後Z軸移動
- **`0`**: カメラアングル・ズーム・注視点をデフォルトリセット

---

## 外部コントロールウィンドウ (VJ Control Window)

アセットウィンドウ上で **`c`** キーを押すか、`threejs/control.html` を開くことで別窓のコントロールパネルを起動できます。BroadcastChannel経由で、Spout配信画面に一切UIを映さずにBPM変更やパレット切り替えを行えます。