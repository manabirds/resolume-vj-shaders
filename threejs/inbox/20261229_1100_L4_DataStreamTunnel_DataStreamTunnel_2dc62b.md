# DataStreamTunnel_2dc62b - VJ Visual Guide

## 概要 (Overview)
データストリームトンネル (DataStreamTunnel) は、トランスやサイケデリック・テクノのライブパフォーマンスに特化した、高密度シアン＆ネオンカラーの高速ストリーミング・サイバー空間ビジュアルです。数千のマイクロダッシュが円筒状ベクトルに沿って中央の消失点へ向かって疾走し、圧倒的なスピード感と奥行きを演出します。

## ターゲットレイヤー (Target Layer)
- **Resolume Arena 7**: Layer 4 (Main Visual Loop)
- **透明背景モード (?layer=3)**: WebGLRendererのalphaを有効にし、Spoutキャプチャー時に他のレイヤーと合成可能。

## 操作方法 (Keyboard & Mouse Controls)
- **[ / ]**: BPM減少 / 増加 (-1 / +1)
- **Shift + [ / ] ({{ / }})**: BPM大幅増減 (-10 / +10)
- **z / x**: スピード倍率半分 / 倍増 (0.125X 〜 8.0X)
- **1 / 2 / 3**: カラーパレット切り替え (Cyan/Blue, Violet/Emerald, Gold/DeepBlue)
- **Space**: オーバードライブ（ブースト）切替
- **r**: パラメータおよびカメラ位置の完全リセット
- **マウスドラッグ**: カメラの視点（ヨー／ピッチ）回転
- **ホイール**: ズームイン・アウト
- **c**: 独立したコントロールウィンドウのオープン

## URLパラメータ (URL Parameters)
- `?bpm=138`: 初期BPMを指定
- `?speed=1.0`: 初期スピード倍率を指定
- `?layer=3`: 背景を透明化（Layer 3/Transparent Spout用）
- `?hud=1`: 常時HUDを表示
- `?spout=1`: Spout出力モード（UI自動非表示）

## シームレスループ (16-Beat Seamless Loop)
138BPM基準で16ビート（約6.95秒）ごとに完璧に同期してループするように設計されており、VJミックス時のつなぎ目が完全に滑らかです。