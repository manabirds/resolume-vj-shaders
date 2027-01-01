# StarWarp_7630ab - VJ Integration & Control Guide

## Visual Concept
StarWarp_7630ab is an ultra-high-end WebGL stellar warp visualization engineered for Trance music events. Microscopic stellar points streak radially from a central vanishing point, expressing velocity through dynamic streak length and subtle color temperature shifts. Built on a log-polar projection architecture with acceleration-driven vector stretching, it guarantees a deep, immersive spatial warp while maintaining a pitch-black background dominance.

## Target Resolume Layer
- **Layer 4 (Main Visual Loop)**
- **Blend Mode:** Add or Screen
- **Alpha Mode:** Transparent (`?layer=3` parameter support for layer compositing without background clearing).

## VJ Browser Spout Capture Setup
1. Launch the asset inside Chrome via the VJ Browser.
2. Append `?layer=3` to the URL for transparent layer overlay in Resolume Arena 7.
3. Use `?spout=1` to cleanly hide all HUD displays for direct Spout texture output.

## Interactive Keyboard & Mouse Controls
- **`1`, `2`, `3`**: Switch between distinct color palettes (Cyan/Magenta, Violet/Emerald, Gold/DeepBlue).
- **`Space`**: Toggle overdrive speed boost (x3 velocity burst).
- **`[` / `]`**: Decrease / Increase BPM by 1 (Shift + `[` / `]` by 10).
- **`z` / `x`**: Halve / Double speed multiplier.
- **`r`**: Reset all parameters, camera rotation, and zoom to defaults.
- **Mouse Drag**: Orbit view (yaw/pitch adjustments).
- **Mouse Wheel**: Smooth zoom scaling (0.5x to 2.5x).

## URL Parameters
- `?bpm=138`: Set initial tempo (default 138).
- `?speed=1.0`: Set initial speed multiplier.
- `?layer=3`: Enable transparent background for overlay composition.
- `?hud=1`: Force persistent HUD display.
- `?spout=1`: Hide HUD and launcher elements for Spout output mode.

## Seamless Loop Architecture
Engineered around a strict 16-beat seamless loop cycle (`LOOP_BEATS = 16`), ensuring flawless synchronization across all visual oscillations and stellar trajectory regenerations at any active BPM.