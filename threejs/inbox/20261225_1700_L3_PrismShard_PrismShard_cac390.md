# PrismShard_cac390 (PrismShard)

## Visual Concept & Architecture
PrismShard_cac390 is an ultra-high-end WebGL VJ visual designed for Trance music events and Resolume Arena 7 integration. It features a swarm of instanced crystal octahedra orbiting along an oblate elliptical ring, enclosing an empty transparent center aperture designed for foreground/background layering.

- **Core Shader**: Custom analytical Fresnel dispersion and edge highlight calculations computed per-vertex and per-fragment without heavy post-processing, clamped strictly under safe luminance limits to prevent whiteouts.
- **Composition**: Depth-bracketed ring framing a voided center. Safe against single-band flattening and dark-dominant compliant (over 50% dark surrounding pixels at all times).

## Target Resolume Layer & VJ Browser Setup
- **Target Layer**: Layer 3 (Overlay / Additive & Alpha transparent support).
- **URL Parameter for Transparent Spout**: Append `?layer=3` to the browser or VJ Browser URL (e.g., `http://localhost:3000/index.html?layer=3&spout=1`).
- **Spout Capture**: Chrome to Spout extension captures the canvas with a transparent background, allowing seamless additive blending over lower video layers in Resolume Arena 7.

## 16-Beat Seamless Loop
All orbital mechanics, shard tumbles, and shader phase variables synchronize precisely to a 16-beat loop at the reference 138 BPM, ensuring seamless looping without cuts or jumps.

## Keyboard & Mouse Controls
- **'1', '2', '3'**: Switch color palettes (Cyan/Magenta, Violet/Emerald, Gold/DeepBlue).
- **'Space'**: Toggle drop overdrive / boost mode.
- **'[' / ']'**: Decrease / Increase BPM (-/+ 1 BPM; Shift + `[`/`]` for -/+ 10 BPM).
- **'x' / 'z'**: Multiply / Divide speed scale (range 0.125x to 8.0x).
- **'r'**: Reset BPM, speed, camera zoom, and position offsets.
- **Arrow Keys**: Move camera anchor in XY plane (Shift + Up/Down for Z depth).
- **'0'**: Reset camera anchor and framing.
- **Mouse Drag**: Orbit camera view around center.
- **Mouse Wheel**: Zoom in/out.
- **'c'**: Open popup control window for remote VJ triggering.

## URL Parameters
- `?bpm=138`: Set initial BPM.
- `?speed=1.0`: Set speed multiplier.
- `?layer=3`: Enable alpha transparent background mode.
- `?count=96`: Configure instance count of crystal shards.
- `?hud=1`: Keep VJ control HUD permanently visible.
- `?spout=1`: Hide HUD for clean Spout output capture.