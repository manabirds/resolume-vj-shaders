// Shared definitions for 52 Rich JP/EN Typography Styles, 12 Kinetic Motion Modes,
// Phrase Bank, and Curated Composite Shader Presets.
window.VJTextCatalog = (function () {
  'use strict';

  const STYLES = [
    // 0-9: 和風・伝統工芸 (Japanese Traditional)
    { id: 0,  group: '和風・伝統', name: '00 Classic Clean',      main: '#ffffff', accent: '#38bdf8' },
    { id: 1,  group: '和風・伝統', name: '01 Neon Tube',          main: '#00f0ff', accent: '#ff00aa' },
    { id: 2,  group: '和風・伝統', name: '02 Chrome Metal',       main: '#e2e8f0', accent: '#38bdf8' },
    { id: 3,  group: '和風・伝統', name: '03 Gold Leaf (金箔)',    main: '#ffd75e', accent: '#b45309' },
    { id: 4,  group: '和風・伝統', name: '04 Sumi Ink (墨筆)',     main: '#f8fafc', accent: '#64748b' },
    { id: 5,  group: '和風・伝統', name: '05 Vermilion Urushi (朱漆)', main: '#ef233c', accent: '#f59e0b' },
    { id: 6,  group: '和風・伝統', name: '06 Washi Emboss (和紙)', main: '#f5efe0', accent: '#a89f91' },
    { id: 7,  group: '和風・伝統', name: '07 Kintsugi Gold (金継ぎ)', main: '#1e293b', accent: '#fbbf24' },
    { id: 8,  group: '和風・伝統', name: '08 Sakura Foil (桜箔)',  main: '#ff7eb6', accent: '#ffe4f2' },
    { id: 9,  group: '和風・伝統', name: '09 Ukiyo-e Print (浮世絵)', main: '#1d4ed8', accent: '#dc2626' },

    // 10-19: サイバー・ネオン・LED
    { id: 10, group: 'サイバー・LED', name: '10 Cyber Glitch RGB',   main: '#00f5ff', accent: '#ff006e' },
    { id: 11, group: 'サイバー・LED', name: '11 Hologram Prism',     main: '#a78bfa', accent: '#22d3ee' },
    { id: 12, group: 'サイバー・LED', name: '12 Laser Wireframe',    main: '#00f0ff', accent: '#ff2a85' },
    { id: 13, group: 'サイバー・LED', name: '13 Matrix Data Rain',   main: '#22c55e', accent: '#bbf7d0' },
    { id: 14, group: 'サイバー・LED', name: '14 LED Dot Matrix',     main: '#38bdf8', accent: '#f43f5e' },
    { id: 15, group: 'サイバー・LED', name: '15 Electric Plasma',    main: '#60a5fa', accent: '#a855f7' },
    { id: 16, group: 'サイバー・LED', name: '16 CRT Phosphor',       main: '#34d399', accent: '#06b6d4' },
    { id: 17, group: 'サイバー・LED', name: '17 Synthwave Chrome',   main: '#ff2e93', accent: '#00e5ff' },
    { id: 18, group: 'サイバー・LED', name: '18 Acid Cyber Grid',    main: '#a3e635', accent: '#06b6d4' },
    { id: 19, group: 'サイバー・LED', name: '19 Strobe Flash Core',  main: '#ffffff', accent: '#00e5ff' },

    // 20-29: 自然・炎・宇宙
    { id: 20, group: '炎・自然・宇宙', name: '20 Inferno Magma',      main: '#ff4500', accent: '#fde047' },
    { id: 21, group: '炎・自然・宇宙', name: '21 Blue Flame Spirit',  main: '#38bdf8', accent: '#1d4ed8' },
    { id: 22, group: '炎・自然・宇宙', name: '22 Frozen Crystal Ice', main: '#bae6fd', accent: '#0284c7' },
    { id: 23, group: '炎・自然・宇宙', name: '23 Water Caustics',     main: '#22d3ee', accent: '#0369a1' },
    { id: 24, group: '炎・自然・宇宙', name: '24 Cosmic Nebula',      main: '#c084fc', accent: '#38bdf8' },
    { id: 25, group: '炎・自然・宇宙', name: '25 Aurora Silk',        main: '#34d399', accent: '#818cf8' },
    { id: 26, group: '炎・自然・宇宙', name: '26 Lightning Storm',    main: '#e0f2fe', accent: '#6366f1' },
    { id: 27, group: '炎・自然・宇宙', name: '27 Bioluminescence',    main: '#10b981', accent: '#06b6d4' },
    { id: 28, group: '炎・自然・宇宙', name: '28 Sakura Wind Petals', main: '#f472b6', accent: '#fbcfe8' },
    { id: 29, group: '炎・自然・宇宙', name: '29 Solar Eclipse',      main: '#fb923c', accent: '#fef08a' },

    // 30-39: メタル・宝石
    { id: 30, group: 'メタル・宝石', name: '30 Liquid Mercury Y2K', main: '#e2e8f0', accent: '#818cf8' },
    { id: 31, group: 'メタル・宝石', name: '31 Diamond Prism',      main: '#f0f9ff', accent: '#38bdf8' },
    { id: 32, group: 'メタル・宝石', name: '32 Brushed Titanium',   main: '#cbd5e1', accent: '#64748b' },
    { id: 33, group: 'メタル・宝石', name: '33 Iridescent Pearl',   main: '#f8fafc', accent: '#f0abfc' },
    { id: 34, group: 'メタル・宝石', name: '34 Damascus Steel',     main: '#94a3b8', accent: '#e2e8f0' },
    { id: 35, group: 'メタル・宝石', name: '35 Obsidian Glass',     main: '#6d28d9', accent: '#c084fc' },
    { id: 36, group: 'メタル・宝石', name: '36 Rose Gold Satin',    main: '#fda4af', accent: '#fbbf24' },
    { id: 37, group: 'メタル・宝石', name: '37 Emerald Jade (翡翠)', main: '#10b981', accent: '#a7f3d0' },
    { id: 38, group: 'メタル・宝石', name: '38 Copper Patina (緑青)', main: '#ea580c', accent: '#2dd4bf' },
    { id: 39, group: 'メタル・宝石', name: '39 Candy Glossy 3D',    main: '#f472b6', accent: '#38bdf8' },

    // 40-51: アニメ・フェスVJ・派手タイポ
    { id: 40, group: 'アニメ・フェスVJ', name: '40 Anime Halftone',      main: '#facc15', accent: '#ec4899' },
    { id: 41, group: 'アニメ・フェスVJ', name: '41 Vaporwave Marble',    main: '#22d3ee', accent: '#f472b6' },
    { id: 42, group: 'アニメ・フェスVJ', name: '42 Pop Art Comic',       main: '#fde047', accent: '#ef4444' },
    { id: 43, group: 'アニメ・フェスVJ', name: '43 Rainbow Acid Trip',   main: '#00f5ff', accent: '#ff00cc' },
    { id: 44, group: 'アニメ・フェスVJ', name: '44 Thermal Inferno',     main: '#f97316', accent: '#7c3aed' },
    { id: 45, group: 'アニメ・フェスVJ', name: '45 Kinetic Stripes',     main: '#ffffff', accent: '#00e5ff' },
    { id: 46, group: 'アニメ・フェスVJ', name: '46 Chromatic Echo',      main: '#00f5ff', accent: '#ff007f' },
    { id: 47, group: 'アニメ・フェスVJ', name: '47 Shockwave Rings',     main: '#38bdf8', accent: '#e879f9' },
    { id: 48, group: 'アニメ・フェスVJ', name: '48 Pixel 8-Bit Arcade',  main: '#fde047', accent: '#ec4899' },
    { id: 49, group: 'アニメ・フェスVJ', name: '49 Shattered Mirror',    main: '#e2e8f0', accent: '#38bdf8' },
    { id: 50, group: 'アニメ・フェスVJ', name: '50 Festival Laser Bloom',main: '#00f5ff', accent: '#ff1f8e' },
    { id: 51, group: 'アニメ・フェスVJ', name: '51 Supernova Burst',     main: '#ffffff', accent: '#ff00aa' },
    // 52-63: 超派手和英リッチタイポ拡張 (Ultra Rich JP/EN)
    { id: 52, group: '超派手・和英リッチ', name: '52 Shogun Gold Plasma (将軍金雷)', main: '#ffd700', accent: '#00f0ff' },
    { id: 53, group: '超派手・和英リッチ', name: '53 Neon Torii Vermilion (電脳朱鳥居)', main: '#ff2244', accent: '#00f5ff' },
    { id: 54, group: '超派手・和英リッチ', name: '54 Cyber Kabuki Prism (歌舞伎プリズム)', main: '#ff007f', accent: '#22c55e' },
    { id: 55, group: '超派手・和英リッチ', name: '55 Kyoto Hologram Gold (京都ホロ金箔)', main: '#fde047', accent: '#a855f7' },
    { id: 56, group: '超派手・和英リッチ', name: '56 Raijin Volt Arc (雷神放電)', main: '#38bdf8', accent: '#fef08a' },
    { id: 57, group: '超派手・和英リッチ', name: '57 Fujin Emerald Gale (風神翠嵐)', main: '#10b981', accent: '#00f5ff' },
    { id: 58, group: '超派手・和英リッチ', name: '58 ULTRA RAVE CHROME (極彩クローム)', main: '#ffffff', accent: '#ff00cc' },
    { id: 59, group: '超派手・和英リッチ', name: '59 HYPER KINETIC LASER (超光速レーザー)', main: '#00f5ff', accent: '#fde047' },
    { id: 60, group: '超派手・和英リッチ', name: '60 DIAMOND SHARD 3D (ダイヤ破片)', main: '#e0f2fe', accent: '#ec4899' },
    { id: 61, group: '超派手・和英リッチ', name: '61 AKIHABARA OVERDRIVE (秋葉原電飾)', main: '#ff1f8e', accent: '#39ff14' },
    { id: 62, group: '超派手・和英リッチ', name: '62 GALAXY EMPEROR (銀河皇帝)', main: '#c084fc', accent: '#fbbf24' },
    { id: 63, group: '超派手・和英リッチ', name: '63 EUPHORIC TRANCE GOD (トランス覚醒)', main: '#00ffff', accent: '#ff0099' },
  ];

  const MOTION_MODES = [
    { id: 0,  name: '00 Beat Pump (ビート鼓動)' },
    { id: 1,  name: '01 3D Orbit Tilt (立体旋回)' },
    { id: 2,  name: '02 Shockwave Zoom (衝撃ズーム)' },
    { id: 3,  name: '03 Liquid Wave (流体ウェーブ)' },
    { id: 4,  name: '04 Cyber Glitch Slice (スライス破壊)' },
    { id: 5,  name: '05 Infinite Tunnel Echo (無限残像トンネル)' },
    { id: 6,  name: '06 Strobe Slam (インパクト着地)' },
    { id: 7,  name: '07 Pendulum Swing (スイング)' },
    { id: 8,  name: '08 Diagonal Marquee (斜め疾走)' },
    { id: 9,  name: '09 Perspective Fly (突進フライ)' },
    { id: 10, name: '10 Seismic Bass Shake (重低音シェイク)' },
    { id: 11, name: '11 Vortex Twist Spin (渦巻き回転)' },
  ];

  const PHRASES = [
    { label: '幽玄 / YUGEN',    text: '幽玄\nYUGEN',       style: 3,  motion: 1,  vertical: false },
    { label: '電脳 / CYBER',    text: '電脳\nCYBER',       style: 10, motion: 4,  vertical: false },
    { label: '極彩 / HYPER',    text: '極彩\nHYPER',       style: 50, motion: 5,  vertical: false },
    { label: '轟音 / BASS',     text: '轟音\nBASS DROP',   style: 20, motion: 10, vertical: false },
    { label: '覚醒 / AWAKEN',   text: '覚醒\nAWAKEN',      style: 15, motion: 2,  vertical: false },
    { label: '無限 / INFINITY', text: '無限\nINFINITY',    style: 51, motion: 5,  vertical: false },
    { label: '縦: 桜花爛漫',     text: '桜花爛漫',           style: 8,  motion: 3,  vertical: true },
    { label: '縦: 電光石火',     text: '電光石火',           style: 26, motion: 6,  vertical: true },
    { label: 'TOKYO 2099',      text: 'TOKYO\n2099',       style: 17, motion: 1,  vertical: false },
    { label: 'TRANCE RAVE',     text: 'TRANCE\nDIMENSION', style: 43, motion: 11, vertical: false },
    { label: '雷神 / RAIJIN',    text: '雷神\nRAIJIN',       style: 56, motion: 10, vertical: false },
    { label: '風神 / FUJIN',     text: '風神\nFUJIN',        style: 57, motion: 3,  vertical: false },
    { label: '電脳東京',         text: '電脳東京\nNEO TOKYO', style: 53, motion: 4,  vertical: false },
    { label: '極限突破',         text: '極限突破\nOVERDRIVE', style: 61, motion: 2,  vertical: false },
    { label: '神域 / SANCTUARY', text: '神域\nSANCTUARY',    style: 52, motion: 1,  vertical: false },
    { label: '音速 / SONIC',     text: '音速\nSONIC BOOM',   style: 59, motion: 6,  vertical: false },
    { label: '縦: 天下無双',     text: '天下無双',            style: 52, motion: 1,  vertical: true },
    { label: '縦: 疾風迅雷',     text: '疾風迅雷',            style: 56, motion: 4,  vertical: true },
    { label: '縦: 花鳥風月',     text: '花鳥風月',            style: 55, motion: 3,  vertical: true },
    { label: '縦: 夢幻泡影',     text: '夢幻泡影',            style: 62, motion: 5,  vertical: true },
    { label: 'EUPHORIA',        text: 'EUPHORIA\nSTATE',     style: 63, motion: 5,  vertical: false },
    { label: 'HYPERDRIVE',      text: 'HYPER\nDRIVE',        style: 58, motion: 9,  vertical: false },
    { label: 'BASS DROP',       text: 'BASS\nDROP',          style: 50, motion: 10, vertical: false },
    { label: 'NEXT LEVEL',      text: 'NEXT\nLEVEL',         style: 60, motion: 2,  vertical: false },
  ];

  const BLEND_MODES = [
    { id: 0, name: 'Crossfade (A ↔ B)' },
    { id: 1, name: 'Add Glow (LED加算)' },
    { id: 2, name: 'Screen (スクリーン)' },
    { id: 3, name: 'Luma Key Overlay (黒透過合成)' },
    { id: 4, name: 'Lighten (比較明)' },
    { id: 5, name: 'Multiply (乗算)' },
    { id: 6, name: 'Difference (差の絶対値)' },
    { id: 7, name: 'Exclusion (除外)' },
    { id: 8, name: 'Domain Warp (BがAを屈折歪曲!)' },
    { id: 9, name: 'Mask Cutout (BでAを型抜き!)' },
  ];

  const COMPOSITE_PRESETS = [
    {
      name: 'Aurora × Pulsar Shockwave',
      desc: 'オーロラ光幕にパルサー衝撃波をLED加算合成',
      catA: 'AURORA', catB: 'PULSAR', blend: 1, mix: 0.9,
      text: { enabled: false }
    },
    {
      name: 'Cyberpunk × KineticBar Stage + 電脳',
      desc: 'サイバー空間＋左右対称照明リグ＋超派手グリッチ文字',
      catA: 'Cyberpunk', catB: 'KINETICBAR', blend: 1, mix: 0.95,
      text: { enabled: true, text: '電脳\nHYPER', style: 10, motion: 4, extrude: 0.65, godRays: 0.75, chroma: 0.55 }
    },
    {
      name: 'Caustics × Chladni Domain Warp',
      desc: 'クラドニ定在波でコースティクス光学屈折をリアルタイム歪曲',
      catA: 'CAUSTICS', catB: 'CHLADNI', blend: 8, mix: 0.75,
      text: { enabled: false }
    },
    {
      name: 'RibGlass × Scanbeam + 幽玄 金箔',
      desc: 'フルーテッドガラス×レーザー走査＋金箔3D立体和文字',
      catA: 'RIBGLASS', catB: 'SCANBEAM', blend: 2, mix: 0.85,
      text: { enabled: true, text: '幽玄\nYUGEN', style: 3, motion: 1, extrude: 0.7, godRays: 0.6, chroma: 0.2 }
    },
    {
      name: 'Abstract × Moire Mask Cutout',
      desc: 'モアレ干渉縞でプラズマ流体を鋭利に型抜き合成',
      catA: 'Abstract', catB: 'MOIRE', blend: 9, mix: 0.9,
      text: { enabled: false }
    },
    {
      name: 'Thermal × Filament Lightning + 轟音',
      desc: 'サーモグラフィ温度場×プラズマ放電＋マグマ爆発テキスト',
      catA: 'THERMAL', catB: 'FILAMENT', blend: 1, mix: 0.95,
      text: { enabled: true, text: '轟音\nBASS DROP', style: 20, motion: 10, extrude: 0.75, godRays: 0.85, chroma: 0.5 }
    },
    {
      name: 'Geometric × Pulsar + 無限 Tunnel',
      desc: '神聖幾何学マンダラ×パルサー＋無限残像トンネル文字',
      catA: 'Geometric', catB: 'PULSAR', blend: 1, mix: 0.85,
      text: { enabled: true, text: '無限\nINFINITY', style: 51, motion: 5, extrude: 0.5, godRays: 0.8, chroma: 0.6 }
    },
    {
      name: 'Voxel × KineticBar + Festival Laser',
      desc: '3Dボクセル波×ステージ照明バー＋フェス特大レーザー文字',
      catA: 'Voxel', catB: 'KINETICBAR', blend: 3, mix: 0.95,
      text: { enabled: true, text: '極彩\nFESTIVAL', style: 50, motion: 2, extrude: 0.6, godRays: 0.9, chroma: 0.45 }
    },
    {
      name: 'Pure Transparent Text Overlay (Spout L3)',
      desc: 'Resolume合成用：完全背景透過RGBAテキスト単体出力',
      catA: null, catB: null, blend: 1, mix: 0.0, transparent: true,
      text: { enabled: true, text: '覚醒\nAWAKEN', style: 50, motion: 1, extrude: 0.7, godRays: 0.8, chroma: 0.4 }
    },
  ];

  return { STYLES, MOTION_MODES, PHRASES, BLEND_MODES, COMPOSITE_PRESETS };
})();
