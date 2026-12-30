# CyberHUDLaser_970c1f - VJ Layer 3 Guide

## Visual Concept
Etched hexagonal telemetry brackets and pulsing tick marks rotate along absolute outer viewport limits, leaving the central canvas completely unobstructed for logos and heavy VJ content. Features volumetric-style sweeping laser planes in AdditiveBlending, precision orbital rings, and slow gyroscopic precession.

## Target Layer & VJ Browser Setup
- Designed for **Resolume Arena 7 - Layer 3 (Overlay / Additive & Alpha transparent)**.
- Append `?layer=3` to the URL for transparent rendering with a pitch-black composite floor.
- Chrome to Spout capture fully supported. Use `?spout=1` to cleanly hide all on-screen telemetry HUD elements for pristine output capture.

## Keyboard Controls
- `1`, `2`, `3`: Switch color palettes (Cyan/Magenta, Violet/Emerald, Gold/DeepBlue)
- `B`: Toggle Afterimage trails
- `Space`: Toggle drop overdrive (1.75x speed boost)
- `[` / `]`: Decrease / Increase BPM by 1 (Shift + `[` / `]`: -/+ 10 BPM)
- `x` / `z`: Multiply / Divide speed factor
- `r`: Reset parameters, camera position, and zoom
- Arrow keys / Shift + Arrow keys: Pan and move anchor point in 3D space
- `0`: Reset camera anchor and zoom

## Mouse Controls
- Click & Drag: Orbit camera yaw / pitch around anchor
- Scroll Wheel: Smooth zoom in/out (0.5x to 2.5x scale)

## URL Parameters
- `?layer=3`: Enables transparent alpha background
- `?bpm=138`: Sets initial reference BPM (default 138)
- `?speed=1`: Sets initial speed multiplier
- `?hud=1`: Keeps the telemetry HUD permanently visible
- `?spout=1`: Hides all UI elements for Spout output

## 16-Beat Seamless Loop
All animations and rotational sweeps sync mathematically to a 16-beat cycle at the active BPM, returning to exact starting states without popping or phase jumps.