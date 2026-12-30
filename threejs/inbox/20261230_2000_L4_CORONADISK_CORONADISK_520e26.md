# CORONADISK (CORONADISK_520e26)

## Visual Concept
A deep-space absorbing sphere with Eddington limb-darkened boundaries enwrapped by translucent Fresnel plasma layers and symmetric magnetic field arc curves. Designed explicitly for Trance music VJ performances in Resolume Arena 7.

## Target Layer & VJ Setup
- **Target Layer**: Layer 4 (Main Visual Loop)
- **Resolume Arena 7 Integration**: Use **VJ Browser (Chrome To Spout)** capturing this window.
- **Transparent Background Mode**: Append `?layer=3` to the URL to enable transparent alpha rendering (`WebGLRenderer({ alpha: true })`) for mixing over lower layers.

## Keyboard & Mouse Controls
- **1 / 2 / 3**: Switch color palettes (Cyan/Cobalt, Violet/Emerald, Gold/Blue).
- **Space**: Toggle overdrive / boost factor (1.0x -> 2.5x speed).
- **[ / ]**: Decrease / Increase BPM by 1.
- **Shift + [ / Shift + ]**: Decrease / Increase BPM by 10.
- **z / x**: Halve / Double playback speed multiplier.
- **r**: Reset BPM, speed multiplier, and camera orientation to default.
- **0**: Reset camera anchor and zoom.
- **Mouse Drag**: Orbit view around the central core.
- **Mouse Wheel**: Zoom in/out.

## URL Parameters
- `?bpm=138`: Set initial tempo (default: 138).
- `?speed=1.0`: Set initial speed multiplier.
- `?layer=3`: Enable transparent background for Layer 3/4 integration.
- `?hud=1`: Force HUD permanently visible.
- `?spout=1`: Spout mode (hides launcher and automatic HUD).

## 16-Beat Seamless Loop
The core rotation, magnetic arc sweeps, and plasma shell pulsations are strictly synchronized to a 16-beat loop cycle (`LOOP_BEATS = 16`), ensuring seamless looping ideal for live VJ loops.

## Popup Control Window
Press **'c'** in the main asset window or open `threejs/control.html` to launch a secondary control panel for remote triggering, BPM tuning, and palette management.