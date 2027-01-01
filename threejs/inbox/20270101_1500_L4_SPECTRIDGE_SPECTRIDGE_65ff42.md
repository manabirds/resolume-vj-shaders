# SPECTRIDGE_65ff42 (スペクトラム・リッジ渓谷)

Layer 4 Main Visual Loop for Trance music VJ performances, optimized for VJ Browser (Chrome To Spout) feeding Resolume Arena 7.

## Visual Concept
Twin symmetrical mountain ridges driven by audio frequencies rise along the outer XZ planes to carve a stark, pitch-black transit alleyway leading deep into infinity. Features real-time domain-warped audio spectrum canyon rendering, smoothstep corridor boundaries, and glowing wireframe strata lines.

## VJ Browser & Spout Setup
- Open the visual URL in VJ Browser or Chrome.
- Set URL parameter `?layer=3` if transparency is required for Layer blending (or use default opaque `#020308` background).
- Capture the browser window via Spout in Resolume Arena 7 Layer 4.

## Controls & Hotkeys
- **1 / 2 / 3**: Switch Color Palettes (Cyan/Magenta, Violet/Emerald, Gold/DeepBlue).
- **[ / ]**: Decrease / Increase BPM (-1 / +1).
- **Shift + [ / Shift + ]**: Decrease / Increase BPM (-10 / +10).
- **z / x**: Halve / Double speed multiplier.
- **Space**: Toggle Drop Overdrive (2x speed surge).
- **r**: Reset BPM, speed multiplier, and camera position to defaults.
- **Mouse Drag**: Orbit camera view (Yaw / Pitch).
- **Mouse Wheel**: Zoom in/out.
- **Arrow Keys**: Move camera anchor point in XY.
- **0**: Reset camera orbit, zoom, and anchor.

## URL Parameters
- `?bpm=138`: Set initial reference tempo.
- `?speed=1.0`: Set speed multiplier.
- `?width=1.0`: Scale canyon width.
- `?height=1.0`: Scale ridge height amplitude.
- `?glow=1.0`: Adjust wireframe emissive intensity.
- `?layer=3`: Enable transparent background mode.
- `?hud=1`: Keep HUD permanently visible.
- `?spout=1`: Spout output mode (hides launcher/UI).

## Technical Architecture
- Built on Three.js r169 with custom GLSL ShaderMaterial.
- 16-beat seamless loop architecture synchronized to master BPM.
- ACESFilmicToneMapping with strict dark-dominant contrast control and zero UnrealBloomPass reliance for rock-solid 60fps performance.