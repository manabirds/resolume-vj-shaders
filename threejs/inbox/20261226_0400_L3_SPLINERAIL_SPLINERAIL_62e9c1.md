# SPLINERAIL_62e9c1 - VJ Visual Guide

## Visual Concept
Transparent sweeping spline tracks weave an intricate external perimeter envelope around an undisturbed central safe zone while carrying synchronized luminous energy pulses. Optimized for high-energy Trance music events and seamless integration with VJ software.

## Target Layer
- **Layer 3 (Overlay / Additive & Alpha transparent support)**: Uses alpha-enabled WebGL rendering and additive blending for crisp neon highlights over lower layers without obscuring central DJ logos or visuals.

## VJ Browser Spout Capture Setup
1. Launch the visual in Chrome via VJ Browser.
2. Append `?layer=3` to enable transparent alpha blending.
3. Append `?spout=1` to hide all HUD elements for clean video capture.
4. Route into Resolume Arena 7 via Spout on Layer 3 set to Additive or Screen blending mode.

## Keyboard & Mouse Controls
- `1`, `2`, `3`: Switch color palettes (Cyan/Magenta, Violet/Emerald, Gold/DeepBlue).
- `Space`: Toggle drop overdrive (boosts speed and energy intensity).
- `[` / `]`: Decrease / increase BPM (Shift+[`/`]` for +/- 10 BPM).
- `z` / `x`: Halve / double speed multiplier.
- `r`: Reset all parameters, camera position, and speed to defaults.
- `Arrow Keys`: Move camera anchor point in X/Y.
- `0`: Reset camera anchor and zoom.
- Mouse Drag: Orbit camera view.
- Mouse Wheel: Zoom in/out.

## URL Parameters
- `?layer=3`: Enables transparent background mode.
- `?bpm=138`: Sets base synchronization BPM.
- `?speed=1.0`: Sets initial speed multiplier.
- `?hud=1`: Keeps the HUD permanently visible.
- `?spout=1`: Hides all UI elements for Spout output.

## 16-Beat Seamless Loop
The animation architecture is locked to a 16-beat master cycle at the reference 138 BPM, ensuring completely seamless phase wrapping for perfect live performance looping.

## Control Window
Press `c` inside the asset window or open `threejs/control.html` to launch a separate popup control panel for remote triggering, palette changes, and speed modulation without affecting the main Spout output canvas.