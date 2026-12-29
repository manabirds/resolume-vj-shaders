# ARMILLARY / feef4b - Trance VJ Visual Guide

## Visual Concept
Interlocking metallic celestial armillary rings rotate on orthogonal gyroscopic axes within a transparent matrix. Precision radial tick markers (180 instances) trace the outer perimeters, reacting dynamically to harmonic bass and high-end synth frequencies while leaving the inner viewport completely open and transparent for DJ logo overlay.

## Target Layer & Resolume Integration
- **Target Layer:** Layer 3 (Overlay / Additive & Alpha Transparent support).
- **VJ Browser Setup (Chrome To Spout):** Load the URL in Chrome with `?layer=3&spout=1`. Capture the browser window via Spout and route it into Resolume Arena 7 on Layer 3 set to Additive or Alpha blending mode. The transparent background (`alpha: true`) ensures zero box-matte artifacts.

## Keyboard & Mouse Controls
- **1 / 2 / 3:** Switch color palettes (Gold/Cyan, Magenta/Violet, Emerald/Blue).
- **Space:** Toggle drop overdrive (speed & intensity boost).
- **[ / ]:** Decrease / Increase BPM (fine adjustment).
- **{ / } (Shift + [ / ]):** Decrease / Increase BPM by 10.
- **z / x:** Halve / Double simulation speed multiplier.
- **r:** Reset BPM, speed, camera zoom, and position offsets to default.
- **Arrow Keys:** Move camera anchor in X/Y plane.
- **Shift + Arrow Up/Down:** Move camera anchor in Z depth.
- **0:** Reset camera anchor and orbit.
- **Mouse Drag:** Orbit camera view (Yaw / Pitch).
- **Mouse Wheel:** Zoom in / out.
- **c:** Open separate popup Control Window.

## URL Parameters
- `?layer=3`: Enables transparent WebGL clear color for Layer 3 compositing.
- `?bpm=138`: Sets initial reference tempo.
- `?speed=1.0`: Sets initial motion speed multiplier.
- `?hud=1`: Keeps the VJ status HUD permanently visible.
- `?spout=1`: Hides overlay HUD for clean Spout capture mode.

## 16-Beat Seamless Loop
All gyroscopic spins, harmonic tilts, and rotational oscillations are mathematically locked to a 16-beat cycle (`LOOP_BEATS = 16`), ensuring flawless loop-continuity ideal for live Trance and Techno sets.