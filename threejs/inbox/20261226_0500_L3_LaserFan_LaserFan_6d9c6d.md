# LaserFan (LaserFan_6d9c6d)

## 概要 (Visual Concept)
Trance向けの高品位WebGLレーザーファンビジュアルです。単一のオフセンター光源から放たれる極細のレーザービームがボリュメトリックな大気中をスウィープし、Resolume Arena 7へのSpoutキャプチャおよびLayer 3 (Overlay / Additive)合成に最適化された輝度とコントラストを維持します。

## ターゲットレイヤー (Target Layer)
- **Resolume Arena Layer 3**: Blending Mode `Add` または `Screen` を推奨。
- 透過背景 (`?layer=3`) により、背景の映像や舞台照明の上に立体的なレーザー光線群を重ね合わせることができます。

## VJ Browser / Spout セットアップ
- Chrome To Spout / VJ Browser等を使用して本HTMLをキャプチャし、Resolumeへ入力してください。
- URLパラメータ `?layer=3` を付与することで背景が完全透過になり、Layer 3用のオーバーレイとして動作します。

## キーボード・マウス操作 (Controls)
- **'1', '2', '3'**: カラーパレット切替 (Emerald / Cyan-Violet / Gold-DeepBlue)
- **Space**: ドロップ・オーバードライブ (演出ブースト)
- **'[' / ']'**: BPM増減 (微調整)
- **Shift + '[' / ']'**: BPM増減 (大)
- **'z' / 'x'**: 速度倍率半減 / 倍増
- **'r'**: 状態リセット
- **マウスドラッグ**: カメラ視点オービット回転
- **マウスホイール**: ズームイン・アウト

## URLパラメータ (URL Parameters)
- `?layer=3`: 透過背景モード有効化
- `?bpm=138`: 初期BPM指定 (デフォルト 138)
- `?speed=1.0`: 速度倍率指定
- `?hud=1`: 常時HUD表示
- `?spout=1`: Spout出力モード (HUD非表示)