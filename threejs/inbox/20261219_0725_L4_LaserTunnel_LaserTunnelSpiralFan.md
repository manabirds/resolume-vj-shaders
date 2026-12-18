# LaserTunnelSpiralFan - VJ Visual Guide

## Visual Concept
レーザートンネル「螺旋ファン」 (LaserTunnel / variation SpiralFan) is an ultra-high-end WebGL visual designed specifically for Trance music events and live VJ performances. It features concentric rings of thin additive laser lines receding to a central vanishing point, forming a twisting spiral fan with white-hot cores, colored glow halos, volumetric scattering haze, and mirror-like floor reflections.

## Target Resolume Layer
- **Layer 4 (Main Visual Loop)**: Best layered with additive or screen blend modes over background generative loops.

## VJ Browser Spout Capture Setup (?layer=3)
To capture this visual via Spout into Resolume Arena 7:
1. Open the visual in Chrome using the VJ Browser or standard browser window.
2. Append `?layer=3` to the URL to enable transparent background mode (`WebGLRenderer({ alpha: true })`).
3. Capture the window output using Spout/Syphon receiver in Resolume.
4. Append `?spout=1` to completely hide all HUD elements and launcher buttons for a clean output.

## Keyboard & Mouse Controls
- **'1', '2', '3'**: Switch color palettes (Cyan/Magenta, Violet/Emerald, Gold/DeepBlue).
- **'B'**: Toggle Afterimage motion trails.
- **'Space'**: Toggle drop overdrive (2.5x speed boost).
- **'[' / ']'**: Decrease / Increase BPM (-1 / +1, or Shift for +/- 10).
- **'z' / 'x'**: Halve / Double playback speed multiplier.
- **'r'**: Reset BPM, speed, camera, and offsets to defaults.
- **'0'**: Reset camera orbit/zoom/anchor.
- **Arrow Keys**: Move anchor position in XY plane (Shift + Up/Down for Z depth).
- **Mouse Drag**: Orbit camera view (Yaw / Pitch).
- **Mouse Wheel**: Zoom in / out.
- **'c'**: Open separate VJ Control Panel window.

## URL Parameters
- `?bpm=138`: Sets initial BPM (default: 138).
- `?speed=1`: Sets initial speed multiplier (default: 1).
- `?layer=3`: Enables transparent background mode.
- `?hud=1`: Forces HUD to remain permanently visible.
- `?spout=1`: Hides all HUD overlays and UI for clean Spout capture.

## 16-Beat Seamless Loop
The visual is synchronized to a strict 16-beat cycle (`LOOP_BEATS = 16`), ensuring smooth, mathematically looping motion phases ideal for continuous live VJ performance without jarring resets.

## Popup Control Window
Pressing **'c'** opens an external control panel window (`threejs/control.html`) allowing real-time parameter tweaking without cluttering the main Spout output canvas.