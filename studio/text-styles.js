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

  return { STYLES, MOTION_MODES, PHRASES, BLEND_MODES, COMPOSITE_PRESETS };
})();
