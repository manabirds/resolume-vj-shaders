# 素材サムネイル

`control.html` の素材一覧は、行頭に `thumbs/<素材ファイル名（拡張子なし）>.webp`
を lazy 読み込みで表示する。表示前に `index.json`（生成済みステムの一覧、
`tools/gen-thumbs.mjs` が生成のたびに書き出す）を読み、一覧にある素材だけ
画像をリクエストする。一覧に無い素材は404を出さずテーマ色のプレースホルダ
表示になる（判定は `../thumb-logic.js`）。プレビュー用に WebGL コンテキストを量産しないための
静止画方式。

生成（不足分だけ増分生成、既存はスキップ）:

```sh
node tools/gen-thumbs.mjs --limit 10   # まず試作
node tools/gen-thumbs.mjs              # 全件
```

Chrome（ヘッドレス撮影）と ffmpeg または cwebp（320px幅 WebP 変換）が必要。
生成した `.webp` は git push できる環境でコミットする。
