# CORONADISK_94d78e - VJ Visual Guide

## Visual Concept
CORONADISK is a macro stellar focal point featuring a dense obsidian core treated with Eddington Limb-Darkening rim shaders. Encircled by concentric translucent Fresnel plasma shells and symmetric magnetic dipole flux loops, it projects twin collimated inverse-Fresnel synchrotron cones across space. Designed specifically for deep space, cyberpunk, and peak-time Trance music events.

## Target Layer & VJ Browser Spout Setup
- **Target Resolume Layer:** Layer 4 (Main Visual Loop)
- **Spout Capture:** Use Chrome to Spout / VJ Browser capturing the viewport.
- **Transparent Mode (?layer=3):** Append `?layer=3` to the URL to run `WebGLRenderer({ alpha: true })` for overlaying visual layers seamlessly in Resolume.

## Keyboard & Mouse Controls
- **1 / 2 / 3:** Switch between color palettes (Cyan/Gold/Cobalt, Magenta/Emerald/Violet, Gold/Cyan/Amber).
- **[ / ]:** Decrease / Increase BPM (-/+ 1 BPM).
- **Shift + [ / ] (or { / }):** Decrease / Increase BPM in steps of 10.
- **x / z:** Multiply / Divide speed scale (Range: 0.125x to 8x).
- **Space:** Toggle drop overdrive (2x speed boost).
- **r:** Reset BPM, speed, camera zoom, rotation, and anchor point.
- **Mouse Drag:** Orbit camera yaw and pitch around anchor.
- **Mouse Wheel:** Zoom in/out.
- **c:** Open the popup control window.

## URL Parameters
- `?bpm=138`: Sets initial BPM (default: 138).
- `?speed=1.0`: Sets speed multiplier.
- `?layer=3`: Enables alpha transparency mode.
- `?hud=1`: Forces HUD display always visible.
- `?spout=1`: Hides HUD and launchers for clean Spout output.

## 16-Beat Seamless Loop Architecture
All animations and rotations strictly adhere to a 16-beat cycle derived from `loopPhase` (0..1), guaranteeing perfectly seamless looping at any BPM without discontinuities or phase drifts.

## Control Window Integration
Supports full remote operation via BroadcastChannel `vj-control` connected to `threejs/control.html` for external VJ console integration.