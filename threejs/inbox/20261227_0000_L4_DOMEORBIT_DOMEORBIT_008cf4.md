# DOMEORBIT_008cf4 - VJ Visual Guide

## Visual Concept & Architecture
- **Theme:** ジオデシック・LEDドーム (ObsidianDomeGeodesic)
- **Target Resolume Layer:** Layer 4 (Main Visual Loop)
- **Core 3D & Shader Architecture:** An enormous beveled obsidian geodesic hemisphere dome canopy rendered via a high-performance `InstancedMesh` paired with 10 internal inverse-Fresnel volumetric light shafts (`AdditiveBlending`, depthWrite: false). Luminous edge seams cycle electric cyan, gold, and violet driven by radial azimuth and audio-synced kick envelope.

## VJ Browser & Spout Setup
- Optimized for **Chrome to Spout** / VJ Browser capturing into Resolume Arena 7.
- Use `?layer=3` in the URL to enable transparent background mode (`WebGLRenderer({ alpha: true })`) for compositing over lower Resolume layers.
- Use `?spout=1` to cleanly hide all HUD elements during live performance output.

## Interactive Controls & Hotkeys
- **1, 2, 3**: Switch color palettes (Cyan/Gold, Violet/Emerald, Gold/DeepBlue).
- **B**: Toggle afterimage / trail dynamics.
- **Space**: Trigger audio overdrive / motion boost multiplier (1.0x <-> 2.2x).
- **[ / ]**: Decrease / Increase BPM (-1 / +1).
- **Shift + [ / Shift + ]** (`{` / `}`): Decrease / Increase BPM in steps of 10.
- **z / x**: Halve / Double speed multiplier.
- **r**: Reset BPM, speed, camera angles, and position offsets to defaults.
- **0**: Reset camera orbit and zoom.
- **Mouse Drag**: Orbit camera view (Yaw / Pitch).
- **Mouse Wheel**: Zoom in/out.
- **Arrow Keys**: Shift anchor position in XY (Shift + Up/Down for Z depth).

## URL Parameters
- `?bpm=138`: Set baseline tempo (default 138).
- `?speed=1`: Set speed multiplier.
- `?layer=3`: Enable transparent background mode.
- `?hud=1`: Keep HUD permanently visible.
- `?spout=1`: Hide HUD and UI chrome for Spout capture.

## 16-Beat Seamless Loop
- Fully synchronized to a 16-beat cycle (`LOOP_BEATS = 16`) at 138 BPM, ensuring seamless loop wrapping suitable for live Trance and electronic music sets.