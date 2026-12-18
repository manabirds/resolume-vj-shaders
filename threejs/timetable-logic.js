/*
* VJ timetable + genre playlist logic (v1).
* Pure logic only: no DOM, no network. Loaded by control.html in the
* browser and by unit tests under Node (UMD export at the bottom).
*
* Material metadata is derived from the generation theme in the file
* name plus keyword hints in the variation name. Measured metadata
* (brightness/motion audit) is out of scope for v1; per-file manual
* overrides can be supplied via opts.overrides / localStorage
* "vj-meta-overrides" ({file: {tags, energy, brightness, motion,
* warmth, bpm:[lo,hi]}}).
*/
(function (root) {
'use strict';

var TAGS = ['宇宙', '空', '光', '幾何学', 'テクノ', '宝石', 'ディスコ',
'シルエット', 'カレイド', 'アンビエント', '自然', '日本向け', '都市',
'ネオン', 'グリッド', '粒子', '液体', '炎', '波形', 'タイポ', 'モノクロ'];

// Generation theme -> theme tags + default character.
// energy / brightness / motion: 1..5, warmth: -2 (cool).. +2 (warm),
// bpm: suitable tempo range.
var THEME_META = {
AstralPlasmaOrb: { tags: ['宇宙', '光', '液体'], energy: 3, brightness: 4, motion: 3, warmth: -1, bpm: [120, 142]},
AuroraVeil: { tags: ['空', '自然', 'アンビエント'], energy: 2, brightness: 3, motion: 2, warmth: -1, bpm: [90, 128]},
CircuitBoard: { tags: ['テクノ', '幾何学', 'グリッド'], energy: 3, brightness: 3, motion: 3, warmth: -1, bpm: [122, 140]},
CrystalCave: { tags: ['宝石', '自然', '光'], energy: 2, brightness: 3, motion: 2, warmth: -1, bpm: [100, 134]},
CyberHUDLaser: { tags: ['テクノ', 'ネオン', '光', '幾何学'], energy: 4, brightness: 4, motion: 4, warmth: -1, bpm: [128, 150]},
DataStreamTunnel: { tags: ['テクノ', 'グリッド', '波形', '宇宙'], energy: 4, brightness: 3, motion: 4, warmth: -2, bpm: [128, 150]},
HexTunnel: { tags: ['幾何学', 'テクノ'], energy: 3, brightness: 3, motion: 3, warmth: -1, bpm: [124, 142]},
HyperWormhole: { tags: ['宇宙', '粒子'], energy: 4, brightness: 3, motion: 5, warmth: -1, bpm: [130, 155]},
LaserFan: { tags: ['光', 'ディスコ', 'ネオン'], energy: 4, brightness: 5, motion: 4, warmth: 0, bpm: [124, 148]},
LaserTunnel: { tags: ['光', 'ネオン'], energy: 4, brightness: 4, motion: 4, warmth: -1, bpm: [126, 150]},
Megastructure: { tags: ['都市', '幾何学', '宇宙'], energy: 3, brightness: 2, motion: 2, warmth: -1, bpm: [118, 138]},
NeonCorridor: { tags: ['ネオン', '都市', '光'], energy: 4, brightness: 4, motion: 3, warmth: 0, bpm: [124, 146]},
OrbitRings: { tags: ['宇宙', '幾何学'], energy: 3, brightness: 3, motion: 3, warmth: -1, bpm: [120, 140]},
ParticleGalaxy: { tags: ['宇宙', '粒子'], energy: 3, brightness: 3, motion: 3, warmth: -1, bpm: [118, 140]},
PrismShard: { tags: ['宝石', '光', '幾何学'], energy: 3, brightness: 4, motion: 3, warmth: 0, bpm: [122, 144]},
PsyKaleidoFractal:{ tags: ['カレイド'], energy: 5, brightness: 4, motion: 4, warmth: 0, bpm: [132, 160]},
RingGate: { tags: ['宇宙', '光', '幾何学'], energy: 3, brightness: 4, motion: 3, warmth: -1, bpm: [122, 144]},
SmokeLaser: { tags: ['アンビエント', '光', '液体'], energy: 2, brightness: 2, motion: 2, warmth: -1, bpm: [95, 130]},
StarWarp: { tags: ['宇宙', '粒子'], energy: 4, brightness: 3, motion: 5, warmth: -2, bpm: [128, 152]},
VoxelCity: { tags: ['都市', '幾何学'], energy: 3, brightness: 3, motion: 3, warmth: 0, bpm: [116, 138]},
WaveGrid: { tags: ['グリッド', '波形', '幾何学'], energy: 3, brightness: 3, motion: 3, warmth: -1, bpm: [120, 142]}
};
var FALLBACK_META = { tags: ['光'], energy: 3, brightness: 3, motion: 3, warmth: 0, bpm: [110, 145]};

var KEYWORD_TAGS = [
[/kaleido|mirror|fractal/i, 'カレイド'],
[/neon/i, 'ネオン'],
[/city|tokyo|urban/i, '都市'],
[/crystal|gem|jewel|prism|diamond/i, '宝石'],
[/disco|mirrorball/i, 'ディスコ'],
[/silhouette|shadow|figure/i, 'シルエット'],
[/fire|flame|burn/i, '炎'],
[/wave|pulse|signal/i, '波形'],
[/particle|star|galaxy|spark/i, '粒子'],
[/liquid|fluid|smoke|veil/i, '液体'],
[/grid|circuit|data/i, 'グリッド'],
[/japan|anime|sakura/i, '日本向け'],
[/mono|noir/i, 'モノクロ'],
[/sky|cloud|aurora/i, '空'],
[/forest|nature|ocean|sea/i, '自然']
];

function clamp(v, lo, hi) { return Math.max(lo, Math.min(hi, v));}

function metaForAsset(asset, overrides) {
var base = THEME_META[asset.theme] || FALLBACK_META;
var meta = {
tags: base.tags.slice(),
energy: base.energy, brightness: base.brightness, motion: base.motion,
warmth: base.warmth, bpm: base.bpm.slice()
};
var name = (asset.variation || '') + ' ' + (asset.file || '');
KEYWORD_TAGS.forEach(function (pair) {
if (pair[0].test(name) && meta.tags.indexOf(pair[1]) === -1) meta.tags.push(pair[1]);
});
if (/strobe|flash|rave|burst/i.test(name)) {
meta.energy = clamp(meta.energy + 1, 1, 5);
meta.brightness = clamp(meta.brightness + 1, 1, 5);
}
if (/calm|slow|gentle|dream/i.test(name)) {
meta.energy = clamp(meta.energy - 1, 1, 5);
meta.motion = clamp(meta.motion - 1, 1, 5);
}
var ov = overrides && overrides[asset.file];
if (ov) {
if (ov.tags) meta.tags = ov.tags.slice();
['energy', 'brightness', 'motion', 'warmth'].forEach(function (k) {
if (typeof ov[k] === 'number') meta[k] = ov[k];
});
if (ov.bpm) meta.bpm = ov.bpm.slice();
}
return meta;
}

function recipe(id, name, tags, energy, brightness, motion, bpm, aliases) {
var t = {};
tags.forEach(function (tag) { t[tag] = 1;});
return { id: id, name: name, tags: t, energy: energy,
brightness: brightness, motion: motion, bpm: bpm,
aliases: aliases || [], preset: true};
}

var PRESET_RECIPES = [
recipe('classic-trance', 'ClassicTrance', ['宇宙', '空', '光', '幾何学', 'テクノ'], 3.5, 4, 3, [132, 142], ['classic', 'クラシック']),
recipe('cyber-trance', 'サイバートランス (EpicTrance)', ['日本向け', '宝石', '光', 'ディスコ', 'シルエット'], 4, 4, 4, [136, 150], ['cyber', 'epic', 'サイバー', 'エピック']),
recipe('psy-trance', 'サイケデリックトランス', ['カレイド', 'アンビエント', 'テクノ'], 4.5, 4, 4, [138, 150], ['psy', 'psychedelic', 'サイケ']),
recipe('progressive-trance', 'プログレッシブトランス', ['宇宙', '空', '光', 'アンビエント', '自然'], 2.5, 3, 2, [126, 136], ['progressive', 'プログレ']),
recipe('house', 'House', ['ディスコ', '光', 'シルエット', '自然'], 3, 4, 3, [120, 130], ['ハウス']),
recipe('tech-house', 'TechHouse', ['幾何学', 'テクノ', 'グリッド', '粒子'], 3.5, 3, 3, [124, 132], ['tech house', 'テックハウス']),
recipe('techno', 'Techno', ['テクノ', '幾何学', '都市', 'モノクロ'], 4, 2, 3, [128, 145], ['テクノ']),
recipe('edm', 'EDM・BigRoom', ['光', '宝石', '炎', '粒子'], 5, 5, 4, [126, 140], ['edm', 'bigroom', 'big room']),
recipe('dnb', 'Drum&Bass', ['都市', 'ネオン', 'グリッド', '波形'], 4.5, 3, 5, [170, 180], ['dnb', 'drum', 'ドラムンベース']),
recipe('dubstep', 'Dubstep・Bass', ['液体', 'カレイド', '幾何学'], 4, 3, 3, [138, 152], ['dubstep', 'bass', 'ダブステップ']),
recipe('hardstyle', 'Hardstyle', ['炎', '光', '幾何学', 'シルエット'], 5, 4, 4, [148, 162], ['hardstyle', 'ハードスタイル']),
recipe('hiphop', 'HipHop・R&B', ['都市', 'シルエット', '宝石', 'タイポ'], 2.5, 3, 2, [80, 105], ['hiphop', 'hip hop', 'r&b', 'ヒップホップ']),
recipe('disco', 'Disco・Funk', ['ディスコ', '宝石', '光', 'シルエット'], 3, 4, 3, [112, 126], ['disco', 'funk', 'ディスコ', 'ファンク']),
recipe('ambient', 'Ambient・Chill', ['自然', '空', 'アンビエント', '液体'], 1, 3, 1, [80, 115], ['ambient', 'chill', 'アンビエント', 'チル']),
recipe('jpop', 'J-Pop・アニメ', ['日本向け', 'シルエット', '光', '宝石'], 3.5, 4, 3, [120, 150], ['j-pop', 'jpop', 'アニメ', 'アニソン'])
];

function findRecipe(recipes, text) {
if (!text) return null;
var norm = String(text).toLowerCase().replace(/[\s　]/g, '');
var best = null, bestLen = 0;
recipes.forEach(function (r) {
var names = [r.name, r.id].concat(r.aliases || []);
names.forEach(function (n) {
var nn = String(n).toLowerCase().replace(/[\s　]/g, '');
if (nn && norm.indexOf(nn)!== -1 && nn.length > bestLen) {
best = r; bestLen = nn.length;
}
});
});
return best;
}

function timeToMin(h, m) { return (+h) * 60 + (+m);}
function formatMin(min) {
var m = ((Math.round(min) % 1440) + 1440) % 1440;
var h = Math.floor(m / 60), mm = m % 60;
return (h < 10? '0': '') + h + ':' + (mm < 10? '0': '') + mm;
}

// Parse pasted timetable text. Accepted line shapes include:
// 23:00-24:00 DJ NAME (ClassicTrance)
// 23:00〜0:00 DJ NAME / Techno
// 23:00 DJ NAME House (end = next start, or +60min)
function parseTimetableText(text, recipes) {
var rows = [];
String(text || '').split(/\r?\n/).forEach(function (line) {
var s = line.trim();
if (!s) return;
var m = s.match(/(\d{1,2})[:：](\d{2})\s*[-–—~〜]\s*(\d{1,2})[:：](\d{2})\s*(.*)$/);
var start, end, rest;
if (m) {
start = timeToMin(m[1], m[2]); end = timeToMin(m[3], m[4]); rest = m[5];
} else {
m = s.match(/(\d{1,2})[:：](\d{2})\s*(.*)$/);
if (!m) return;
start = timeToMin(m[1], m[2]); end = null; rest = m[3];
}
var found = findRecipe(recipes, rest);
var dj = rest;
if (found) {
[found.name].concat(found.aliases || []).forEach(function (n) {
dj = dj.replace(new RegExp(n.replace(/[.*+?^${}()|[\]\\]/g, '\\$&'), 'ig'), ' ');
});
}
dj = dj.replace(/[()（）\[\]\/|｜:：\-–—~〜,、]+/g, ' ')
.replace(/\s+/g, ' ').trim();
rows.push({ dj: dj || 'DJ', startMin: start, endMin: end,
recipeId: found? found.id: (recipes[0] && recipes[0].id)});
});
// Fill missing ends from the next row's start.
rows.forEach(function (r, i) {
if (r.endMin == null) {
r.endMin = (i + 1 < rows.length)? rows[i + 1].startMin: r.startMin + 60;
}
});
return normalizeSlots(rows);
}

// Sort by start, push post-midnight slots past 1440, fix end<=start.
function normalizeSlots(rows) {
var slots = rows.map(function (r) {
return { dj: r.dj || 'DJ', startMin: r.startMin, endMin: r.endMin,
recipeId: r.recipeId};
});
var prevStart = -Infinity;
slots.forEach(function (s) {
while (prevStart - s.startMin > 360) { s.startMin += 1440; s.endMin += 1440;}
if (s.endMin <= s.startMin) s.endMin += 1440;
if (s.endMin - s.startMin > 720) s.endMin = s.startMin + 720;
prevStart = Math.max(prevStart, s.startMin);
});
return slots.sort(function (a, b) { return a.startMin - b.startMin;});
}

// Energy arc inside a DJ slot: gentle in, peak around 60%, cool down.
function energyArc(p, center) {
var delta;
if (p < 0.6) delta = -1 + (p / 0.6) * 1.5; // -1 -> +0.5
else delta = 0.5 - ((p - 0.6) / 0.4) * 1.5; // +0.5 -> -1
return clamp(center + delta, 1, 5);
}

function hashStr(s) {
var h = 2166136261;
for (var i = 0; i < s.length; i++) {
h ^= s.charCodeAt(i);
h = Math.imul(h, 16777619);
}
return (h >>> 0) / 4294967295;
}

function scoreAsset(meta, asset, recipeDef, targetEnergy, ctx) {
var tagScore = 0, totalWeight = 0;
Object.keys(recipeDef.tags || {}).forEach(function (tag) {
var w = recipeDef.tags[tag];
totalWeight += w;
if (meta.tags.indexOf(tag)!== -1) tagScore += w;
});
var score = totalWeight? (tagScore / totalWeight) * 4: 0;
score -= Math.abs(meta.energy - targetEnergy) * 0.8;
score -= Math.abs(meta.brightness - recipeDef.brightness) * 0.25;
score -= Math.abs(meta.motion - recipeDef.motion) * 0.25;
var bpm = ctx.bpm || (recipeDef.bpm[0] + recipeDef.bpm[1]) / 2;
if (bpm < meta.bpm[0] || bpm > meta.bpm[1]) {
score -= Math.min(Math.abs(bpm - clamp(bpm, meta.bpm[0], meta.bpm[1])) / 20, 1);
}
// Novelty: newer generation date in the file name scores a little more.
var dm = /^(\d{8})/.exec(asset.file || '');
if (dm) score += clamp((+dm[1] - 20261201) / 100, 0, 0.3);
if (ctx.used[asset.file]) score -= 100; // no repeat in a night
if (ctx.prevTheme && asset.theme === ctx.prevTheme) score -= 0.6;
score += hashStr(ctx.seed + '|' + ctx.index + '|' + asset.file) * 0.35;
return score;
}

function splitRange(start, end, materialMin) {
var chunks = [], t = start;
while (t < end - 0.001) {
var next = Math.min(t + materialMin, end);
if (end - next > 0 && end - next < materialMin * 0.5) next = end;
chunks.push([t, next]);
t = next;
}
return chunks;
}

/*
* Compile a whole night into material segments.
* slots: normalizeSlots() output. recipesById: {id: recipe}.
* opts: {materialMin=3, setOffMin=5, seed, overrides, bpm}
* Set-off: first setOffMin of a slot is a low-stimulus intro and the
* last setOffMin a cooldown (skipped for the very first intro / last
* cooldown only in the sense that they still play, just calmer).
* Short slots shrink the set-off proportionally.
*/
function compilePlan(slots, assets, recipesById, opts) {
opts = opts || {};
var materialMin = opts.materialMin || 3;
var setOffMin = opts.setOffMin == null? 5: opts.setOffMin;
var ambient = recipesById['ambient'] || PRESET_RECIPES[13];
var metas = {};
assets.forEach(function (a) { metas[a.file] = metaForAsset(a, opts.overrides);});
var used = {}, prevTheme = null, segments = [], index = 0;

function pick(recipeDef, targetEnergy) {
var best = null, bestScore = -Infinity;
assets.forEach(function (a) {
var s = scoreAsset(metas[a.file], a, recipeDef, targetEnergy,
{ used: used, prevTheme: prevTheme, seed: opts.seed || 'vj',
index: index, bpm: opts.bpm});
if (s > bestScore) { bestScore = s; best = a;}
});
return best;
}

slots.forEach(function (slot, slotIndex) {
var recipeDef = recipesById[slot.recipeId] || ambient;
var dur = slot.endMin - slot.startMin;
var off = dur >= 30? setOffMin: Math.max(0, Math.floor(dur / 6));
var phases = [];
if (off > 0) phases.push({ phase: 'intro', start: slot.startMin, end: slot.startMin + off});
phases.push({ phase: 'main', start: slot.startMin + off, end: slot.endMin - off});
if (off > 0) phases.push({ phase: 'cooldown', start: slot.endMin - off, end: slot.endMin});

phases.forEach(function (ph) {
if (ph.end <= ph.start) return;
splitRange(ph.start, ph.end, materialMin).forEach(function (range) {
var mid = (range[0] + range[1]) / 2;
var p = dur > 0? (mid - slot.startMin) / dur: 0.5;
var target, def;
if (ph.phase === 'main') {
def = recipeDef;
target = energyArc(p, recipeDef.energy);
} else {
def = ambient;
target = ph.phase === 'intro'? 1.5: 1;
}
var asset = pick(def, target);
if (!asset) return;
used[asset.file] = true;
prevTheme = asset.theme;
segments.push({
index: index++, slotIndex: slotIndex, dj: slot.dj,
recipeId: slot.recipeId, recipeName: recipeDef.name,
phase: ph.phase, startMin: range[0], endMin: range[1],
file: asset.file, display: asset.display || asset.file,
theme: asset.theme, energy: metas[asset.file].energy,
targetEnergy: Math.round(target * 10) / 10
});
});
});
});
return segments;
}

var api = {
TAGS: TAGS, THEME_META: THEME_META, PRESET_RECIPES: PRESET_RECIPES,
metaForAsset: metaForAsset, findRecipe: findRecipe,
parseTimetableText: parseTimetableText, normalizeSlots: normalizeSlots,
energyArc: energyArc, compilePlan: compilePlan, formatMin: formatMin,
scoreAsset: scoreAsset
};
root.VJTimetable = api;
if (typeof module!== 'undefined' && module.exports) module.exports = api;
})(typeof window!== 'undefined'? window: globalThis);
