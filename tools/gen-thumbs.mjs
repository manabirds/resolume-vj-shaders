// Generate still thumbnails for threejs/inbox/*.html assets.
//
// Why pre-generated stills: control.html must not create many WebGL
// contexts for previews (context limit ~16, async release). It lazy-loads
// threejs/thumbs/<asset basename>.webp and falls back to a theme-colour
// placeholder when the file is missing (see threejs/thumb-logic.js).
//
// Usage (Windows / macOS / Linux, Chrome or Chromium required):
//   node tools/gen-thumbs.mjs [--limit N] [--force] [--chrome <path>]
//     [--base <url>]   default: https://manabirds.github.io/resolume-vj-shaders/threejs/inbox/
//   Env: CHROME_PATH overrides the Chrome executable lookup.
//
// Each asset page is opened headless with ?spout=1 (HUD hidden) at
// 640x360, given virtual time to render, screenshotted to PNG, then
// converted to 320px-wide WebP with ffmpeg or cwebp when available.
// Without a converter the PNG is kept next to the target name and
// reported, so nothing is silently half-done. Existing .webp files are
// skipped unless --force (incremental generation for new assets).
// Binary thumbnails are committed by whoever runs this on a machine
// with git push access; they cannot go through the text-only snapshot
// push used for the JS/HTML side.

import { execFileSync, spawnSync } from 'node:child_process';
import { existsSync, mkdirSync, readdirSync, rmSync, statSync, writeFileSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';

const root = join(dirname(fileURLToPath(import.meta.url)), '..');
const inboxDir = join(root, 'threejs', 'inbox');
const thumbsDir = join(root, 'threejs', 'thumbs');

const args = process.argv.slice(2);
function opt(name, fallback) {
  const i = args.indexOf(name);
  return i >= 0 && args[i + 1] ? args[i + 1] : fallback;
}
const limit = Number(opt('--limit', '0')) || Infinity;
const force = args.includes('--force');
const base = opt('--base',
  'https://manabirds.github.io/resolume-vj-shaders/threejs/inbox/');

function findChrome() {
  const candidates = [
    opt('--chrome', ''), process.env.CHROME_PATH,
    'C:\\Program Files\\Google\\Chrome\\Application\\chrome.exe',
    'C:\\Program Files (x86)\\Google\\Chrome\\Application\\chrome.exe',
    '/usr/bin/google-chrome', '/usr/bin/chromium', '/usr/bin/chromium-browser',
    '/Applications/Google Chrome.app/Contents/MacOS/Google Chrome',
  ].filter(Boolean);
  for (const c of candidates) if (existsSync(c)) return c;
  for (const name of ['google-chrome', 'chromium', 'chrome']) {
    const r = spawnSync(name, ['--version'], { encoding: 'utf8' });
    if (r.status === 0) return name;
  }
  return null;
}

function converter() {
  for (const name of ['ffmpeg', 'cwebp']) {
    const r = spawnSync(name, ['-version'], { encoding: 'utf8' });
    if (r.status === 0 || (r.stdout || '').length) return name;
  }
  return null;
}

const chrome = findChrome();
if (!chrome) {
  console.error('Chrome/Chromium not found. Pass --chrome <path> or set CHROME_PATH.');
  process.exit(1);
}
const conv = converter();
if (!conv) console.warn('WARNING: ffmpeg/cwebp not found; PNGs will be kept unconverted.');

mkdirSync(thumbsDir, { recursive: true });
const assets = readdirSync(inboxDir).filter((f) => f.endsWith('.html')).sort();
let made = 0, skipped = 0, failed = 0, unconverted = 0;

for (const file of assets) {
  if (made >= limit) break;
  const stem = file.replace(/\.html$/i, '');
  const webp = join(thumbsDir, stem + '.webp');
  if (!force && existsSync(webp)) { skipped++; continue; }
  const png = join(thumbsDir, stem + '.png');
  const url = base + encodeURIComponent(file) + '?spout=1';
  try {
    execFileSync(chrome, [
      '--headless=new', '--disable-gpu-sandbox', '--no-sandbox',
      '--window-size=640,360', '--hide-scrollbars',
      '--virtual-time-budget=6000', '--screenshot=' + png, url,
    ], { stdio: 'pipe', timeout: 60000 });
    if (!existsSync(png) || statSync(png).size < 1024) {
      throw new Error('screenshot missing or suspiciously small');
    }
    if (conv === 'ffmpeg') {
      execFileSync('ffmpeg', ['-y', '-i', png, '-vf', 'scale=320:-2',
        '-quality', '72', webp], { stdio: 'pipe' });
      rmSync(png);
    } else if (conv === 'cwebp') {
      execFileSync('cwebp', ['-quiet', '-resize', '320', '0', '-q', '72',
        png, '-o', webp], { stdio: 'pipe' });
      rmSync(png);
    } else {
      unconverted++;
      console.warn('kept PNG (no converter):', stem + '.png');
    }
    made++;
    console.log('ok', stem);
  } catch (e) {
    failed++;
    console.error('FAIL', file, String(e.message || e).slice(0, 200));
  }
}
// Publish the index control.html uses to avoid requesting missing
// thumbnails: stems of the .webp files that actually exist now.
const index = readdirSync(thumbsDir)
  .filter((f) => f.endsWith('.webp'))
  .map((f) => f.replace(/\.webp$/i, ''))
  .sort();
writeFileSync(join(thumbsDir, 'index.json'), JSON.stringify(index) + '\n');
console.log(`thumbs/index.json: ${index.length} entries`);
console.log(`done: made=${made} skipped=${skipped} failed=${failed} unconverted=${unconverted} total=${assets.length}`);
if (failed || unconverted) process.exitCode = 2;
