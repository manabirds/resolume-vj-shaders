# DataStreamTunnel_5e2f18

## Visual Concept
データストリームトンネル (DataStreamTunnel) is an ultra-high-end WebGL visual designed for Layer 4 (Main Visual Loop) in Resolume Arena 7. Countless luminous micro-dashes rush past the viewer along parallel cylindrical vectors toward a central compressed vanishing point, framed by steady glowing guide rails and rings.

## Target Resolume Layer
- **Layer 4**: Main Visual Loop (Additive / Screen blend mode recommended over background loops).

## VJ Browser Spout Setup
To capture this visual into Resolume Arena via Spout using VJ Browser:
1. Open the visual URL in Chrome via VJ Browser.
2. Add `?layer=3` to enable transparent background rendering if required (`WebGLRenderer` with alpha).
3. Use `?spout=1` to hide all HUD elements and cleanly capture output frames.

## Keyboard & Mouse Controls
- **1, 2, 3**: Switch color palettes (Cyan/Magenta, Violet/Emerald, Gold/DeepBlue).
- **Space**: Toggle Drop Overdrive (2.5x speed boost & kick pulse intensity).
- **[ / ]**: Decrease / Increase BPM by 1.
- **Shift + [ / ] (or { / })**: Decrease / Increase BPM by 10.
- **z / x**: Halve / Double speed multiplier.
- **r**: Reset all parameters, BPM, speed, and camera offsets to default.
- **Mouse Drag**: Orbit camera view yaw/pitch around the center axis.
- **Mouse Wheel**: Zoom in/out.
- **0**: Reset camera anchoring.

## URL Parameters
- `?bpm=138`: Set initial tempo (default: 138).
- `?speed=1.0`: Set initial speed multiplier.
- `?layer=3`: Enable transparent background mode.
- `?hud=1`: Force HUD to stay permanently visible.
- `?spout=1`: Hide HUD and launcher elements for clean Spout capture.

## 16-Beat Seamless Loop
Animations and particle flows are perfectly synchronized to a 16-beat loop duration (`LOOP_BEATS = 16`), ensuring seamless looping for live VJ mixing.