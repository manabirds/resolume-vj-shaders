# CrystalCave - Vaulted Geode Fissure (Layer 4)

## Visual Concept
Jagged instanced crystal formations (`VaultedGeodeFissure`) jut inward from a pitch-black cylindrical cavern while slanted volumetric light shafts (`Inverse-Fresnel`) slice through rising mineral veins as the camera drifts low between obsidian rock pillars. Optimized as a main visual loop for trance music events.

## Target Layer & VJ Integration
- **Target Resolume Layer:** Layer 4 (Main Visual Loop)
- **VJ Browser Spout Capture:** Open the visual in Chrome via VJ Browser or standard browser, and capture via Spout/Syphon directly into Resolume Arena 7.
- **Transparent Background Mode (`?layer=3`):** Append `?layer=3` to the URL to enable `alpha: true` transparent background rendering for compositing over lower layers in Resolume.

## Controls & Hotkeys
- **Palette Switching:** Press `1` (Emerald / Basalt), `2` (Cyber Cyan / Obsidian), or `3` (Amethyst / Void).
- **BPM Adjustment:** Press `[` to decrease BPM by 1, `]` to increase BPM by 1. Shift + `[` / `]` adjust by 10.
- **Speed Multiplier:** Press `z` to halve speed (`0.125x` to `8x`), `x` to double speed.
- **Overdrive Boost:** Hold `Space` for temporal overdrive burst (`2.0x`).
- **Reset:** Press `r` to reset BPM, speed, camera anchor, and rotation back to defaults.
- **Camera Orbit & Zoom:** Click and drag with the mouse to rotate yaw/pitch offsets. Use the mouse scroll wheel to zoom in/out (`0.5x` to `2.5x`).
- **Camera Anchor Positioning:** Use `Arrow Keys` to pan the anchor point in X/Y space.
- **Camera Reset:** Press `0` (or `r`) to reset camera framing.

## URL Parameters
- `?bpm=138` : Sets initial reference BPM (default: `138`).
- `?speed=1` : Sets initial speed multiplier (default: `1`).
- `?layer=3` : Enables transparent canvas background for Layer 3/4 compositing.
- `?hud=1` : Keeps the VJ status HUD permanently visible.
- `?spout=1` : Hides launcher UI and HUD for clean Spout capture mode.

## 16-Beat Seamless Loop
The animation architecture locks all cavern drift, crystal thermal pulses, and light shaft oscillations strictly to a 16-beat cycle (`LOOP_BEATS = 16`), ensuring flawless loop seamlessness for live VJ performances.

## Popup Control Window
Press `c` in the asset window (or open `threejs/control.html`) to launch a separate control panel window for remote asset switching, BPM/speed fine-tuning, and palette management without cluttering the main Spout output.