# PrismShardCrystalRain - VJ Visual Guide

## Visual Concept
PrismShardCrystalRain is an ultra-high-end WebGL visual designed for trance music events, featuring an elliptical orbit of instanced iridescent crystal shards cascading downward like a crystal rain. Optimized for Layer 3 overlay in Resolume Arena via Spout.

## Target Layer
- **Layer 3 (Overlay / Additive & Alpha transparent support)**: Pitch-black transparent background by default when `?layer=3` is specified.

## VJ Browser & Spout Setup
Load the asset in Chrome To Spout with `?layer=3&spout=1` for clean alpha overlay integration in Resolume Arena 7.

## Controls & Hotkeys
- **1, 2, 3**: Switch color palettes (Cyan/Magenta, Violet/Emerald, Gold/DeepBlue).
- **B**: Toggle afterimage trails.
- **Space**: Trigger drop overdrive (speed & intensity boost).
- **[ / ]**: Decrease / Increase BPM (Hold Shift for +/- 10).
- **z / x**: Halve / Double speed multiplier.
- **r**: Reset all parameters to defaults.
- **Mouse Drag**: Orbit camera view around anchor.
- **Mouse Wheel**: Zoom in/out.
- **Arrow Keys**: Move camera anchor in XY plane (Shift + Up/Down for Z depth).
- **0**: Reset camera and anchor.
- **c**: Open popup control window.

## URL Parameters
- `?bpm=138`: Set initial BPM.
- `?speed=1.0`: Set speed multiplier.
- `?layer=3`: Enable alpha transparent background.
- `?hud=1`: Force HUD to stay visible.
- `?spout=1`: Spout mode (hides launcher and HUD).