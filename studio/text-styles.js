/*!
 * Copyright (c) DJ/VJ Manabirds. All rights reserved.
 * Unauthorized reproduction, redistribution, AI/ML training, scraping, or reverse engineering is prohibited.
 */
// Shared definitions for 52 Rich Typography Styles, 12 Kinetic Motion Modes,
// Phrase Bank, and Curated Composite Shader Presets (English-only).
window.VJTextCatalog = (function () {
  'use strict';

  const STYLES = [
    // 0-9: Traditional Craft
    { id: 0,  group: 'Traditional', name: '00 Classic Clean',      main: '#ffffff', accent: '#38bdf8' },
    { id: 1,  group: 'Traditional', name: '01 Neon Tube',          main: '#00f0ff', accent: '#ff00aa' },
    { id: 2,  group: 'Traditional', name: '02 Chrome Metal',       main: '#e2e8f0', accent: '#38bdf8' },
    { id: 3,  group: 'Traditional', name: '03 Gold Leaf',          main: '#ffd75e', accent: '#b45309' },
    { id: 4,  group: 'Traditional', name: '04 Sumi Ink',           main: '#f8fafc', accent: '#64748b' },
    { id: 5,  group: 'Traditional', name: '05 Vermilion Urushi',   main: '#ef233c', accent: '#f59e0b' },
    { id: 6,  group: 'Traditional', name: '06 Washi Emboss',       main: '#f5efe0', accent: '#a89f91' },
    { id: 7,  group: 'Traditional', name: '07 Kintsugi Gold',      main: '#1e293b', accent: '#fbbf24' },
    { id: 8,  group: 'Traditional', name: '08 Sakura Foil',        main: '#ff7eb6', accent: '#ffe4f2' },
    { id: 9,  group: 'Traditional', name: '09 Ukiyo-e Print',      main: '#1d4ed8', accent: '#dc2626' },

    // 10-19: Cyber & LED
    { id: 10, group: 'Cyber & LED', name: '10 Cyber Glitch RGB',   main: '#00f5ff', accent: '#ff006e' },
    { id: 11, group: 'Cyber & LED', name: '11 Hologram Prism',     main: '#a78bfa', accent: '#22d3ee' },
    { id: 12, group: 'Cyber & LED', name: '12 Laser Wireframe',    main: '#00f0ff', accent: '#ff2a85' },
    { id: 13, group: 'Cyber & LED', name: '13 Matrix Data Rain',   main: '#22c55e', accent: '#bbf7d0' },
    { id: 14, group: 'Cyber & LED', name: '14 LED Dot Matrix',     main: '#38bdf8', accent: '#f43f5e' },
    { id: 15, group: 'Cyber & LED', name: '15 Electric Plasma',    main: '#60a5fa', accent: '#a855f7' },
    { id: 16, group: 'Cyber & LED', name: '16 CRT Phosphor',       main: '#34d399', accent: '#06b6d4' },
    { id: 17, group: 'Cyber & LED', name: '17 Synthwave Chrome',   main: '#ff2e93', accent: '#00e5ff' },
    { id: 18, group: 'Cyber & LED', name: '18 Acid Cyber Grid',    main: '#a3e635', accent: '#06b6d4' },
    { id: 19, group: 'Cyber & LED', name: '19 Strobe Flash Core',  main: '#ffffff', accent: '#00e5ff' },

    // 20-29: Elemental & Cosmic
    { id: 20, group: 'Elemental', name: '20 Inferno Magma',      main: '#ff4500', accent: '#fde047' },
    { id: 21, group: 'Elemental', name: '21 Blue Flame Spirit',  main: '#38bdf8', accent: '#1d4ed8' },
    { id: 22, group: 'Elemental', name: '22 Frozen Crystal Ice', main: '#bae6fd', accent: '#0284c7' },
    { id: 23, group: 'Elemental', name: '23 Water Caustics',     main: '#22d3ee', accent: '#0369a1' },
    { id: 24, group: 'Elemental', name: '24 Cosmic Nebula',      main: '#c084fc', accent: '#38bdf8' },
    { id: 25, group: 'Elemental', name: '25 Aurora Silk',        main: '#34d399', accent: '#818cf8' },
    { id: 26, group: 'Elemental', name: '26 Lightning Storm',    main: '#e0f2fe', accent: '#6366f1' },
    { id: 27, group: 'Elemental', name: '27 Bioluminescence',    main: '#10b981', accent: '#06b6d4' },
    { id: 28, group: 'Elemental', name: '28 Sakura Wind Petals', main: '#f472b6', accent: '#fbcfe8' },
    { id: 29, group: 'Elemental', name: '29 Solar Eclipse',      main: '#fb923c', accent: '#fef08a' },

    // 30-39: Metals & Gems
    { id: 30, group: 'Metals & Gems', name: '30 Liquid Mercury Y2K', main: '#e2e8f0', accent: '#818cf8' },
    { id: 31, group: 'Metals & Gems', name: '31 Diamond Prism',      main: '#f0f9ff', accent: '#38bdf8' },
    { id: 32, group: 'Metals & Gems', name: '32 Brushed Titanium',   main: '#cbd5e1', accent: '#64748b' },
    { id: 33, group: 'Metals & Gems', name: '33 Iridescent Pearl',   main: '#f8fafc', accent: '#f0abfc' },
    { id: 34, group: 'Metals & Gems', name: '34 Damascus Steel',     main: '#94a3b8', accent: '#e2e8f0' },
    { id: 35, group: 'Metals & Gems', name: '35 Obsidian Glass',     main: '#6d28d9', accent: '#c084fc' },
    { id: 36, group: 'Metals & Gems', name: '36 Rose Gold Satin',    main: '#fda4af', accent: '#fbbf24' },
    { id: 37, group: 'Metals & Gems', name: '37 Emerald Jade',       main: '#10b981', accent: '#a7f3d0' },
    { id: 38, group: 'Metals & Gems', name: '38 Copper Patina',      main: '#ea580c', accent: '#2dd4bf' },
    { id: 39, group: 'Metals & Gems', name: '39 Candy Glossy 3D',    main: '#f472b6', accent: '#38bdf8' },

    // 40-51: Festival & Pop
    { id: 40, group: 'Festival VJ', name: '40 Anime Halftone',      main: '#facc15', accent: '#ec4899' },
    { id: 41, group: 'Festival VJ', name: '41 Vaporwave Marble',    main: '#22d3ee', accent: '#f472b6' },
    { id: 42, group: 'Festival VJ', name: '42 Pop Art Comic',       main: '#fde047', accent: '#ef4444' },
    { id: 43, group: 'Festival VJ', name: '43 Rainbow Acid Trip',   main: '#00f5ff', accent: '#ff00cc' },
    { id: 44, group: 'Festival VJ', name: '44 Thermal Inferno',     main: '#f97316', accent: '#7c3aed' },
    { id: 45, group: 'Festival VJ', name: '45 Kinetic Stripes',     main: '#ffffff', accent: '#00e5ff' },
    { id: 46, group: 'Festival VJ', name: '46 Chromatic Echo',      main: '#00f5ff', accent: '#ff007f' },
    { id: 47, group: 'Festival VJ', name: '47 Shockwave Rings',     main: '#38bdf8', accent: '#e879f9' },
    { id: 48, group: 'Festival VJ', name: '48 Pixel 8-Bit Arcade',  main: '#fde047', accent: '#ec4899' },
    { id: 49, group: 'Festival VJ', name: '49 Shattered Mirror',    main: '#e2e8f0', accent: '#38bdf8' },
    { id: 50, group: 'Festival VJ', name: '50 Festival Laser Bloom',main: '#00f5ff', accent: '#ff1f8e' },
    { id: 51, group: 'Festival VJ', name: '51 Supernova Burst',     main: '#ffffff', accent: '#ff00aa' },
  ];

  const MOTION_MODES = [
    { id: -1, key: 'fx.off',            name: 'OFF (エフェクトなし)' },
    { id: 0,  key: 'fx.beat_pump',      name: '00 Beat Pump' },
    { id: 1,  key: 'fx.orbit_tilt',     name: '01 3D Orbit Tilt' },
    { id: 2,  key: 'fx.shockwave_zoom', name: '02 Shockwave Zoom' },
    { id: 3,  key: 'fx.liquid_wave',    name: '03 Liquid Wave' },
    { id: 4,  key: 'fx.glitch_slice',   name: '04 Cyber Glitch Slice' },
    { id: 5,  key: 'fx.tunnel_echo',    name: '05 Infinite Tunnel Echo' },
    { id: 6,  key: 'fx.strobe_slam',    name: '06 Strobe Slam' },
    { id: 7,  key: 'fx.pendulum',       name: '07 Pendulum Swing' },
    { id: 8,  key: 'fx.marquee',        name: '08 Diagonal Marquee' },
    { id: 9,  key: 'fx.fly',            name: '09 Perspective Fly' },
    { id: 10, key: 'fx.bass_shake',     name: '10 Seismic Bass Shake' },
    { id: 11, key: 'fx.vortex',         name: '11 Vortex Twist Spin' },
  ];

  const PHRASES = [
    { label: 'VJ極楽鳥',     text: 'VJ極楽鳥',          style: 3,  motion: 1,  vertical: false },
    { label: 'VJ.Manabirds', text: 'VJ.Manabirds',      style: 10, motion: 4,  vertical: false },
    { label: 'HYPER',        text: 'VJ.Manabirds',      style: 50, motion: 5,  vertical: false },
    { label: 'BASS DROP',    text: 'VJ.Manabirds',      style: 20, motion: 10, vertical: false },
    { label: 'AWAKEN',       text: 'VJ.Manabirds',      style: 15, motion: 2,  vertical: false },
    { label: 'INFINITY',     text: 'VJ.Manabirds',      style: 51, motion: 5,  vertical: false },
    { label: 'TOKYO 2099',   text: 'VJ.Manabirds',      style: 17, motion: 1,  vertical: false },
    { label: 'TRANCE RAVE',  text: 'VJ.Manabirds',      style: 43, motion: 11, vertical: false },
  ];

  const BLEND_MODES = [
    { id: 0, name: 'Crossfade (A <-> B)' },
    { id: 1, name: 'Add Glow (LED)' },
    { id: 2, name: 'Screen' },
    { id: 3, name: 'Luma Key Overlay' },
    { id: 4, name: 'Lighten' },
    { id: 5, name: 'Multiply' },
    { id: 6, name: 'Difference' },
    { id: 7, name: 'Exclusion' },
    { id: 8, name: 'Domain Warp (B warps A)' },
    { id: 9, name: 'Mask Cutout (B masks A)' },
  ];

  const COMPOSITE_PRESETS = [
    {
      name: 'Aurora x Pulsar Shockwave',
      desc: 'Aurora curtains with additive Pulsar shockwave overlay',
      catA: 'AURORA', catB: 'PULSAR', blend: 1, mix: 0.9,
      text: { enabled: false }
    },
    {
      name: 'Cyberpunk x KineticBar + CYBER',
      desc: 'Cyberpunk space, symmetric stage bars, and glitch typography',
      catA: 'Cyberpunk', catB: 'KINETICBAR', blend: 1, mix: 0.95,
      text: { enabled: true, text: 'VJ.Manabirds', style: 10, motion: 4, extrude: 0.65, godRays: 0.75, chroma: 0.55 }
    },
    {
      name: 'Caustics x Chladni Domain Warp',
      desc: 'Chladni standing waves refracting optical caustics',
      catA: 'CAUSTICS', catB: 'CHLADNI', blend: 8, mix: 0.75,
      text: { enabled: false }
    },
    {
      name: 'RibGlass x Scanbeam + VJ.Manabirds',
      desc: 'Fluted glass, laser scan beams, and gold leaf 3D text',
      catA: 'RIBGLASS', catB: 'SCANBEAM', blend: 2, mix: 0.85,
      text: { enabled: true, text: 'VJ.Manabirds', style: 3, motion: 1, extrude: 0.7, godRays: 0.6, chroma: 0.2 }
    },
    {
      name: 'Abstract x Moire Mask Cutout',
      desc: 'Moire interference patterns masking fluid plasma',
      catA: 'Abstract', catB: 'MOIRE', blend: 9, mix: 0.9,
      text: { enabled: false }
    },
    {
      name: 'Thermal x Filament + BASS DROP',
      desc: 'Thermography field, plasma arcs, and magma text',
      catA: 'THERMAL', catB: 'FILAMENT', blend: 1, mix: 0.95,
      text: { enabled: true, text: 'VJ.Manabirds', style: 20, motion: 10, extrude: 0.75, godRays: 0.85, chroma: 0.5 }
    },
    {
      name: 'Geometric x Pulsar + INFINITY',
      desc: 'Sacred geometry mandala, pulsar, and tunnel echo text',
      catA: 'Geometric', catB: 'PULSAR', blend: 1, mix: 0.85,
      text: { enabled: true, text: 'VJ.Manabirds', style: 51, motion: 5, extrude: 0.5, godRays: 0.8, chroma: 0.6 }
    },
    {
      name: 'Pure Transparent Text Overlay (Spout L3)',
      desc: 'Transparent RGBA text output for Resolume compositing',
      catA: null, catB: null, blend: 1, mix: 0.0, transparent: true,
      text: { enabled: true, text: 'VJ.Manabirds', style: 50, motion: 1, extrude: 0.7, godRays: 0.8, chroma: 0.4 }
    },
  ];

  // Lightweight pure-CSS visual preview generator for the 52 typography styles
  // Returns { boxBg, boxBorder, overlayBg, textStyle } with safe fallback for unknown styles.
  const STYLE_EFFECT_KINDS = {
    0: 'clean', 1: 'neon', 2: 'chrome', 3: 'gold', 4: 'sumi',
    5: 'urushi', 6: 'washi', 7: 'kintsugi', 8: 'sakura-foil', 9: 'ukiyoe',
    10: 'glitch', 11: 'holo', 12: 'wireframe', 13: 'matrix', 14: 'led-dot',
    15: 'plasma', 16: 'crt', 17: 'synthwave', 18: 'acid-grid', 19: 'strobe',
    20: 'magma', 21: 'blue-flame', 22: 'ice', 23: 'caustics', 24: 'nebula',
    25: 'aurora', 26: 'lightning', 27: 'biolum', 28: 'sakura-wind', 29: 'eclipse',
    30: 'mercury', 31: 'diamond', 32: 'titanium', 33: 'pearl', 34: 'damascus',
    35: 'obsidian', 36: 'rose-gold', 37: 'jade', 38: 'copper', 39: 'candy',
    40: 'halftone', 41: 'vaporwave', 42: 'pop-art', 43: 'rainbow', 44: 'thermal',
    45: 'stripes', 46: 'echo', 47: 'shockwave', 48: 'pixel', 49: 'mirror',
    50: 'laser-bloom', 51: 'supernova'
  };

  function getStylePreview(style) {
    const s = style || { id: -1, group: '', name: '', main: '#ffffff', accent: '#38bdf8' };
    const main = s.main || '#ffffff';
    const accent = s.accent || '#38bdf8';
    const kind = STYLE_EFFECT_KINDS[s.id] || 'fallback';

    let boxBg = `radial-gradient(circle at 50% 55%, ${accent}26 0%, #070b12 76%)`;
    let overlayBg = 'none';
    let textCss = `color:${main};text-shadow:0 0 8px ${accent}88;`;

    switch (kind) {
      case 'clean':
        boxBg = 'linear-gradient(180deg, #0b1220 0%, #070b12 100%)';
        textCss = `color:#ffffff;text-shadow:0 1px 0 rgba(0,0,0,0.9), 0 0 10px ${accent}55;`;
        break;
      case 'neon':
        boxBg = `radial-gradient(circle at 50% 55%, ${main}26 0%, ${accent}18 45%, #070b12 80%)`;
        textCss = `color:#ecfeff;text-shadow:0 0 4px #fff, 0 0 10px ${main}, 0 0 20px ${accent};`;
        break;
      case 'chrome':
      case 'mercury':
      case 'titanium':
        boxBg = `linear-gradient(160deg, #111827 0%, #070b12 60%, ${accent}22 100%)`;
        textCss = `background:linear-gradient(180deg,#ffffff 0%,#cbd5e1 44%,#475569 52%,#f8fafc 75%,${accent} 100%);-webkit-background-clip:text;-webkit-text-fill-color:transparent;filter:drop-shadow(0 1px 2px rgba(0,0,0,0.85));`;
        break;
      case 'gold':
        boxBg = 'radial-gradient(circle at 50% 50%, rgba(251,191,36,0.22) 0%, #070b12 78%)';
        textCss = 'background:linear-gradient(180deg,#fffbeb 0%,#ffd75e 38%,#b45309 62%,#fde047 100%);-webkit-background-clip:text;-webkit-text-fill-color:transparent;filter:drop-shadow(0 0 6px rgba(251,191,36,0.5));';
        break;
      case 'sumi':
        boxBg = 'linear-gradient(135deg, #1c1917 0%, #0b0d12 70%, #292524 100%)';
        overlayBg = 'radial-gradient(circle at 82% 24%, rgba(220,38,38,0.45) 0 4px, transparent 5px)';
        textCss = 'color:#f8fafc;text-shadow:0 0 6px rgba(248,250,252,0.35), 2px 2px 0 #090d14;letter-spacing:0.1em;';
        break;
      case 'urushi':
        boxBg = 'linear-gradient(135deg, #1a070b 0%, #070b12 75%)';
        textCss = 'background:linear-gradient(180deg,#ff6b6b 0%,#ef233c 55%,#991b1b 100%);-webkit-background-clip:text;-webkit-text-fill-color:transparent;filter:drop-shadow(0 0 6px rgba(239,35,60,0.55));';
        break;
      case 'washi':
        boxBg = 'linear-gradient(135deg, #27221c 0%, #14110e 100%)';
        overlayBg = 'repeating-linear-gradient(45deg, rgba(245,239,224,0.04) 0 2px, transparent 2px 6px)';
        textCss = 'color:#f5efe0;text-shadow:0 1px 0 #000, 0 -1px 0 rgba(255,255,255,0.25);';
        break;
      case 'kintsugi':
        boxBg = 'linear-gradient(135deg, #0f172a 0%, #070b12 100%)';
        overlayBg = 'linear-gradient(122deg, transparent 44%, rgba(251,191,36,0.55) 45%, rgba(251,191,36,0.55) 47%, transparent 48%)';
        textCss = 'color:#e2e8f0;text-shadow:0 0 7px rgba(251,191,36,0.8), 1px 1px 0 #b45309;';
        break;
      case 'sakura-foil':
      case 'sakura-wind':
        boxBg = 'radial-gradient(circle at 50% 50%, rgba(244,114,182,0.24) 0%, #070b12 78%)';
        textCss = 'background:linear-gradient(180deg,#fff1f7 0%,#ff7eb6 50%,#f472b6 100%);-webkit-background-clip:text;-webkit-text-fill-color:transparent;filter:drop-shadow(0 0 7px rgba(255,126,182,0.55));';
        break;
      case 'ukiyoe':
        boxBg = 'linear-gradient(180deg, #0c1e3e 0%, #070b12 72%, rgba(220,38,38,0.18) 100%)';
        textCss = 'color:#f8fafc;-webkit-text-stroke:0.8px #dc2626;text-shadow:2px 2px 0 #1d4ed8;';
        break;
      case 'glitch':
        boxBg = 'linear-gradient(180deg, #070b12 0%, #0d1220 100%)';
        overlayBg = 'repeating-linear-gradient(0deg, rgba(255,255,255,0.04) 0 1px, transparent 1px 4px)';
        textCss = 'color:#f8fafc;text-shadow:-2px 0 #00f5ff, 2px 0 #ff006e;';
        break;
      case 'holo':
      case 'rainbow':
        boxBg = 'radial-gradient(circle at 50% 50%, rgba(167,139,250,0.22) 0%, #070b12 78%)';
        overlayBg = 'repeating-linear-gradient(0deg, rgba(34,211,238,0.05) 0 1px, transparent 1px 3px)';
        textCss = 'background:linear-gradient(90deg,#00f5ff,#a78bfa,#ff00cc,#fde047);-webkit-background-clip:text;-webkit-text-fill-color:transparent;filter:drop-shadow(0 0 6px rgba(167,139,250,0.5));';
        break;
      case 'wireframe':
        boxBg = '#060a12';
        overlayBg = 'linear-gradient(rgba(0,240,255,0.11) 1px, transparent 1px), linear-gradient(90deg, rgba(0,240,255,0.11) 1px, transparent 1px)';
        textCss = 'color:transparent;-webkit-text-stroke:1.1px #00f0ff;text-shadow:0 0 8px rgba(255,42,133,0.45);';
        break;
      case 'matrix':
        boxBg = 'linear-gradient(180deg, #03150a 0%, #070b12 100%)';
        overlayBg = 'repeating-linear-gradient(90deg, rgba(34,197,94,0.09) 0 2px, transparent 2px 7px)';
        textCss = 'color:#bbf7d0;text-shadow:0 0 8px #22c55e, 0 0 16px #16a34a;';
        break;
      case 'led-dot':
      case 'halftone':
        boxBg = '#070b12';
        overlayBg = `radial-gradient(${main}33 1px, transparent 1.2px)`;
        textCss = `color:${main};text-shadow:0 0 8px ${accent};`;
        break;
      case 'crt':
        boxBg = 'linear-gradient(180deg, #041712 0%, #070b12 100%)';
        overlayBg = 'repeating-linear-gradient(0deg, rgba(52,211,153,0.12) 0 1px, transparent 1px 3px)';
        textCss = 'color:#6ee7b7;text-shadow:-1px 0 #06b6d4, 1px 0 #10b981, 0 0 10px #34d399;';
        break;
      case 'synthwave':
        boxBg = 'linear-gradient(180deg, #1b0a2a 0%, #070b12 65%, rgba(0,229,255,0.14) 100%)';
        textCss = 'background:linear-gradient(180deg,#00e5ff 0%,#ffffff 46%,#ff2e93 52%,#7c3aed 100%);-webkit-background-clip:text;-webkit-text-fill-color:transparent;filter:drop-shadow(0 0 7px rgba(255,46,147,0.6));';
        break;
      case 'acid-grid':
        boxBg = '#070d08';
        overlayBg = 'linear-gradient(rgba(163,230,53,0.12) 1px, transparent 1px), linear-gradient(90deg, rgba(6,182,212,0.12) 1px, transparent 1px)';
        textCss = 'color:#bef264;text-shadow:0 0 8px #a3e635, 1px 1px 0 #06b6d4;';
        break;
      case 'strobe':
      case 'supernova':
        boxBg = `radial-gradient(circle at 50% 50%, #ffffff40 0%, ${accent}30 38%, #070b12 78%)`;
        textCss = `color:#ffffff;text-shadow:0 0 6px #fff, 0 0 14px ${accent}, 0 0 22px ${accent};`;
        break;
      case 'plasma':
      case 'nebula':
      case 'biolum':
      case 'blue-flame':
      case 'lightning':
        boxBg = `radial-gradient(circle at 35% 50%, ${main}2b 0%, transparent 55%), radial-gradient(circle at 68% 50%, ${accent}2b 0%, #070b12 75%)`;
        textCss = `color:${main};text-shadow:0 0 5px #fff8, 0 0 11px ${main}, 0 0 18px ${accent};`;
        break;
      case 'magma':
      case 'thermal':
      case 'eclipse':
        boxBg = `radial-gradient(circle at 50% 60%, ${main}38 0%, ${accent}1a 48%, #070b12 80%)`;
        textCss = `background:linear-gradient(180deg,#fef08a 0%,${main} 55%,${accent} 100%);-webkit-background-clip:text;-webkit-text-fill-color:transparent;filter:drop-shadow(0 0 8px ${main}aa);`;
        break;
      case 'ice':
      case 'caustics':
      case 'diamond':
        boxBg = `radial-gradient(circle at 50% 45%, rgba(186,230,253,0.22) 0%, #06101c 80%)`;
        textCss = `background:linear-gradient(180deg,#ffffff 0%,#bae6fd 50%,${accent} 100%);-webkit-background-clip:text;-webkit-text-fill-color:transparent;filter:drop-shadow(0 0 6px rgba(56,189,248,0.65));`;
        break;
      case 'aurora':
        boxBg = 'linear-gradient(125deg, #070b12 10%, rgba(52,211,153,0.24) 45%, rgba(129,140,248,0.26) 75%, #070b12 100%)';
        textCss = 'background:linear-gradient(90deg,#6ee7b7,#34d399,#818cf8);-webkit-background-clip:text;-webkit-text-fill-color:transparent;filter:drop-shadow(0 0 7px rgba(52,211,153,0.55));';
        break;
      case 'pearl':
      case 'rose-gold':
      case 'jade':
      case 'copper':
      case 'damascus':
      case 'obsidian':
      case 'candy':
        boxBg = `linear-gradient(145deg, ${accent}22 0%, #070b12 65%, ${main}1a 100%)`;
        textCss = `background:linear-gradient(180deg,#ffffff 0%,${main} 52%,${accent} 100%);-webkit-background-clip:text;-webkit-text-fill-color:transparent;filter:drop-shadow(0 0 5px ${main}66);`;
        break;
      case 'vaporwave':
        boxBg = 'linear-gradient(135deg, rgba(34,211,238,0.22) 0%, #070b12 52%, rgba(244,114,182,0.22) 100%)';
        textCss = 'color:#f8fafc;text-shadow:-1.5px 1.5px 0 #f472b6, 1.5px -1.5px 0 #22d3ee;';
        break;
      case 'pop-art':
        boxBg = 'linear-gradient(135deg, #1f1606 0%, #070b12 100%)';
        textCss = 'color:#fde047;-webkit-text-stroke:0.7px #000;text-shadow:2px 2px 0 #ef4444;';
        break;
      case 'stripes':
        boxBg = '#070b12';
        overlayBg = 'repeating-linear-gradient(-45deg, rgba(0,229,255,0.12) 0 4px, transparent 4px 10px)';
        textCss = 'color:#ffffff;text-shadow:0 0 8px #00e5ff;';
        break;
      case 'echo':
        boxBg = '#070b12';
        textCss = 'color:#ffffff;text-shadow:-3px 0 0 rgba(0,245,255,0.65), 3px 0 0 rgba(255,0,127,0.65), 0 0 10px rgba(0,245,255,0.5);';
        break;
      case 'shockwave':
      case 'laser-bloom':
        boxBg = `radial-gradient(circle at 50% 50%, ${main}30 0%, transparent 45%, ${accent}22 65%, #070b12 85%)`;
        textCss = `color:#ffffff;text-shadow:0 0 6px ${main}, 0 0 14px ${accent};`;
        break;
      case 'pixel':
        boxBg = '#090b16';
        overlayBg = 'linear-gradient(rgba(255,255,255,0.04) 1px, transparent 1px), linear-gradient(90deg, rgba(255,255,255,0.04) 1px, transparent 1px)';
        textCss = 'color:#fde047;text-shadow:2px 2px 0 #ec4899;font-family:Consolas,"Courier New",monospace;letter-spacing:0.08em;';
        break;
      case 'mirror':
        boxBg = 'linear-gradient(135deg, #1e293b 0%, #070b12 50%, #0f172a 100%)';
        overlayBg = 'linear-gradient(135deg, transparent 46%, rgba(255,255,255,0.18) 50%, transparent 54%)';
        textCss = 'background:linear-gradient(160deg,#ffffff 0%,#94a3b8 48%,#38bdf8 52%,#f8fafc 100%);-webkit-background-clip:text;-webkit-text-fill-color:transparent;';
        break;
      default:
        boxBg = `radial-gradient(circle at 50% 50%, ${accent}28 0%, #070b12 78%)`;
        textCss = `background:linear-gradient(180deg,#ffffff 0%,${main} 60%,${accent} 100%);-webkit-background-clip:text;-webkit-text-fill-color:transparent;filter:drop-shadow(0 0 6px ${accent}55);`;
        break;
    }

    return { boxBg, overlayBg, textCss };
  }

  const COLOR_PALETTES = [
    { id: 'neon_cyan',  name: 'Neon Cyan',  main: '#00f0ff', accent: '#ff00aa' },
    { id: 'gold',       name: 'Gold',       main: '#ffd75e', accent: '#b45309' },
    { id: 'rave_pink',  name: 'Rave Pink',  main: '#ff2e93', accent: '#00e5ff' },
    { id: 'ice_white',  name: 'Ice White',  main: '#f8fafc', accent: '#38bdf8' },
    { id: 'cyber_lime', name: 'Cyber Lime', main: '#a3e635', accent: '#06b6d4' },
    { id: 'magma',      name: 'Magma',      main: '#ff4500', accent: '#fde047' },
    { id: 'sakura',     name: 'Sakura',     main: '#ff7eb6', accent: '#ffe4f2' },
    { id: 'mono',       name: 'Monochrome', main: '#ffffff', accent: '#94a3b8' },
  ];

  return { STYLES, MOTION_MODES, PHRASES, BLEND_MODES, COMPOSITE_PRESETS, COLOR_PALETTES, getStylePreview };
})();
