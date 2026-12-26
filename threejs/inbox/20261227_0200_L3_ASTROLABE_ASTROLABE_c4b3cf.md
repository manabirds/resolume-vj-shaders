# ASTROLABE (c4b3cf) - VJ Visual Documentation

## Visual Concept
A multi-axis nested metallic armillary astrolabe gimbal system rotating smoothly around an open central void. Etched meridian ticks, ecliptic orbital arcs, and star-pointer needles provide precise spatial framing for DJ logos and live visual layering. Engineered specifically for trance, techno, and electronic music events.

## Target Layer & VJ Integration
- **Target Layer:** Resolume Arena 7 - Layer 3 (Overlay / Additive & Alpha transparent support).
- **Spout Capture Setup:** Load the visual in Chrome or VJ Browser with the parameter `?layer=3` enabled. In Resolume Arena 7, capture the browser window via Spout with alpha blending enabled to composite seamlessly over background loops.

## URL Parameters
- `?layer=3`: Enables transparent background mode (`WebGLRenderer({ alpha: true })`).
- `?bpm=138`: Sets initial base tempo (default: 138).
- `?speed=1.0`: Sets global speed multiplier.
- `?hud=1`: Keeps the status HUD permanently visible.
- `?spout=1`: Hides overlay UI elements for clean Spout output capture.

## Controls & Keyboard Shortcuts
- **1 / 2 / 3:** Switch color palettes (Cyan/Magenta, Violet/Emerald, Gold/DeepBlue).
- **Space:** Toggle drop overdrive boost (accelerates motion and punch).
- **[ / ]:** Decrease / Increase BPM (Hold Shift for ±10 increments).
- **z / x:** Halve / Double speed multiplier.
- **r:** Reset BPM, speed, camera zoom, and rotation offsets to default.
- **c:** Open external popup control window for remote parameter adjustments.
- **Mouse Drag:** Orbit camera yaw and pitch around the central anchor.
- **Mouse Wheel:** Zoom in and out.

## 16-Beat Seamless Loop
All rotational speeds and pulse animations are mathematically synchronized to a 16-beat loop phase, guaranteeing clean, glitch-free loop wrapping ideal for live VJ performances.