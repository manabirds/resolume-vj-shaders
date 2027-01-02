# TENSEGRITY_bfb60f - VJ Visual Documentation

## Visual Concept & Architecture
- **Theme:** テンセグリティー（浮遊張力均衡彫刻） (TENSEGRITY / bfb60f)
- **Assigned Concept:** FloatingCompressionMatrix via Spring-Damper Force Network Equilibrium Simulation.
- **Description:** A suspended kinetic sculpture of rigid carbon struts maintains precarious balance through invisible mathematical tension threads reacting to impulse forces. Rigid compression elements remain visually separated and suspended in dynamic equilibrium by luminous tension cables over transparent space.

## Target Layer & Resolume Integration
- **Target Layer:** Layer 3 (Overlay / Additive & Alpha transparent support).
- **Spout / VJ Browser Setup:** Open Chrome to Spout configured with `?layer=3` query parameter to achieve real-time transparent overlay compositing directly into Resolume Arena 7.
- **URL Parameters:**
  - `?layer=3` : Enables transparent canvas background (`alpha: true`).
  - `?bpm=138` : Sets internal synchronization clock tempo (Default: 138).
  - `?speed=1.0` : Global speed multiplier.
  - `?hud=1` : Keeps the status HUD permanently visible.
  - `?spout=1` : Hides launchers/HUD automatically for clean Spout capture.

## Keyboard & Mouse Controls
- **1, 2, 3** : Switch color palettes (Cyan/Magenta, Violet/Emerald, Gold/DeepBlue).
- **Space** : Toggle overdrive motion boost (2.5x dynamic burst).
- **B** : Toggle visual trailing / afterimage behavior.
- **[ / ]** : Decrease / Increase BPM by 1 (Shift + [ / ] for 10 BPM steps).
- **x / z** : Double / Halve global animation speed multiplier.
- **r** : Reset all parameters and camera framing to default state.
- **Mouse Drag** : Orbit camera view around the central structure anchor.
- **Mouse Wheel** : Zoom in / out smoothly.
- **Arrow Keys** : Translate structure anchor point in X / Y space.
- **0** : Reset camera anchor and framing.

## 16-Beat Seamless Loop Architecture
The simulation strictly adheres to a 16-beat seamless loop structure (`LOOP_BEATS = 16`), ensuring perfect loop sync across all rhythmic transformations and kinetic force oscillations without phase jumps or tracking artifacts.

## Popup Control Window
Press **'c'** inside the visual window to open the external control popup panel for live VJ performance management, or integrate directly via BroadcastChannel `vj-control` commands.