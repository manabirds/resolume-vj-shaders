# LaserTunnel_dacd22 - VJ Visual Guide

## Visual Concept & Architecture
LaserTunnel_dacd22 is an ultra-high-end WebGL laser conduit built specifically for Trance music events. Concentric laser rings recede into a distant white-hot focal point across a dark reflective mirror floor. Volumetric scattering mist fills the tunnel with subtle particle drift, perfectly optimized for live VJ performance.

## Target Layer & Resolume Integration
- **Target Layer:** Layer 4 (Main Visual Loop)
- **VJ Browser Capture:** Use Chrome to Spout / VJ Browser capturing this page at 60fps.
- **Transparent Background Mode:** Add `?layer=3` to the URL to enable transparent rendering (`WebGLRenderer({ alpha: true })`) for compositing behind other Resolume layers.

## URL Parameters
- `?bpm=138` : Sets base tempo (default: 138)
- `?speed=1.0` : Multiplies animation playback speed
- `?layer=3` : Transparent background mode for Layer 3/compositing
- `?hud=1` : Keeps the VJ status HUD permanently visible
- `?spout=1` : Hides UI elements for Spout output mode

## Controls & Keyboard Shortcuts
- **1 / 2 / 3**: Switch color palettes (Cyan/Magenta, Violet/Emerald, Gold/DeepBlue)
- **B**: Toggle Afterimage trails
- **Space**: Toggle Drop Overdrive (2x speed & intensity boost)
- **[ / ]**: Decrease / Increase BPM (-/+ 1, hold Shift for 10)
- **x / z**: Double / Halve speed multiplier
- **r**: Reset all parameters and camera positions to default
- **Mouse Drag**: Orbit view (yaw/pitch)
- **Mouse Wheel**: Zoom in/out
- **Arrow Keys**: Move camera anchor in XY (Shift + Up/Down for Z)
- **0**: Reset camera anchor and zoom

## 16-Beat Seamless Loop
The visual unfolds across a strict 16-beat musical loop cycle at 138 BPM, ensuring seamless synchronization with live DJ sets and automated VJ loops.

## Popup Control Window
Press **c** in the visual window to open the external control panel window, allowing real-time parameter tweaking without cluttering the main Spout output feed.