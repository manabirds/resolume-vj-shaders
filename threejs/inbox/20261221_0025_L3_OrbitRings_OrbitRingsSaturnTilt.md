# OrbitRingsSaturnTilt (VJ Visual Guide)

## Visual Concept
OrbitRingsSaturnTilt is an ultra-high-end VJ visual tailored for Trance music events, featuring an elegant, tilted Saturn-style ring system composed of glowing orbital tracks, precise neon energy nodes, and swirling satellite particle clouds. Designed with a dark-dominant aesthetic to maintain deep, pitch-black negative space while delivering razor-sharp additive highlights.

## Target Layer (Resolume Arena 7)
- **Layer**: Layer 3 (Overlay / Additive & Alpha transparent support)
- **Blend Mode**: Additive or Screen recommended for glowing ring overlays.

## VJ Browser Spout Setup
1. Open the visual inside VJ Browser (Chrome to Spout) with the URL parameter `?layer=3&spout=1`.
2. In Resolume Arena 7, capture the Spout source on Layer 3.
3. The transparent background (`alpha: true`) allows seamless compositing over background loops.

## Keyboard Shortcuts
- **1, 2, 3**: Switch Color Palettes (Cyan/Magenta, Violet/Emerald, Gold/DeepBlue)
- **B**: Toggle Afterimage motion trails
- **Space**: Toggle drop overdrive (speed & intensity boost)
- **[ / ]**: Decrease / Increase BPM by 1
- **Shift + [ / Shift + ]**: Decrease / Increase BPM by 10
- **Z / X**: Halve / Double global speed multiplier (`speedMul`)
- **R**: Reset BPM, speed, camera angle, and anchor offsets
- **Arrow Keys**: Pan anchor in X/Y plane (Shift + Up/Down for Z depth)
- **0**: Reset camera anchor and zoom
- **C**: Open popup control window

## URL Parameters
- `?bpm=138`: Set initial tempo (default: 138)
- `?speed=1`: Set initial speed multiplier
- `?layer=3`: Enable transparent background for Spout/alpha compositing
- `?hud=1`: Keep HUD permanently visible
- `?spout=1`: Hide HUD and browser UI for clean Spout capture

## 16-Beat Seamless Loop
The animation strictly synchronizes to a 16-beat cycle calculated against the active BPM, guaranteeing smooth, seamless looping ideal for live electronic music performances.