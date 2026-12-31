# ARMILLARY_5b62de - Celeste Gimbal Armillary

## Visual Concept
Four nested celestial armillary rings forged from translucent cyan crystal and etched gold filigree counter-rotate on intersecting orthogonal axes to frame an absolute dark negative space. Designed specifically for high-end Trance music events, providing crisp visual rhythm while keeping the central viewport completely open for DJ logos and live text overlays.

## Target Layer & VJ Integration
- **Resolume Arena 7 Layer:** Layer 3 (Overlay / Additive & Alpha transparent support).
- **VJ Browser / Spout Setup:** Append `?layer=3&spout=1` to the URL inside VJ Browser (Chrome to Spout) to enable transparent rendering alpha channel and automatically hide on-screen HUD elements for clean video mixing.

## Controls & Keyboard Shortcuts
- **1 / 2 / 3:** Switch color palettes (Cyan/Gold, Violet/Emerald, Gold/DeepBlue).
- **Space:** Toggle drop overdrive (2x speed boost).
- **[ / ]:** Decrease / Increase BPM (-1 / +1, or Shift for +/- 10).
- **z / x:** Halve / Double global motion speed multiplier.
- **r:** Reset BPM, speed, camera zoom and orientation to defaults.
- **Arrow Keys:** Pan anchor point in XY plane.
- **0:** Reset camera anchor and zoom.
- **Mouse Drag:** Orbit camera yaw / pitch.
- **Mouse Wheel:** Zoom in / out (0.5x to 2.5x).

## URL Parameters
- `?layer=3`: Enables WebGL transparent background alpha mode.
- `?bpm=138`: Sets the master reference BPM (default: 138).
- `?speed=1.0`: Sets initial speed multiplier.
- `?hud=1`: Forces the parameter HUD to remain permanently visible.
- `?spout=1`: Hides HUD for clean external capture integration.

## 16-Beat Seamless Loop
All gyroscopic precessions, rotations, and shader time parameters are mathematically bound to an exact 16-beat loop cycle, guaranteeing seamless VJ loop synchronization at any active BPM.