# Astral Plasma Orb (VJ Visual Guide)

## Visual Concept
Astral Plasma Orb represents a hypnotic 3D energy core designed specifically for Trance, Psytrance, and Techno events. A high-subdivision icosahedron undergoes continuous real-time vertex displacement powered by 3D Simplex noise and audio-reactive envelope spikes. Encased in a luminous chromatic fresnel rim glow and surrounded by an orbiting dust field, it delivers peak visual intensity without screen-blinding whiteout artifacts.

## Target Resolume Layer
- **Layer 4 (Main Visual Loop)**: Use additive or screen blending modes in Resolume Arena 7 layered above dark abstract loops.

## VJ Browser / Spout Setup
1. Launch the VJ Browser (Chrome to Spout utility).
2. Load the visual URL appending the transparent background parameter: `http://localhost:port/index.html?layer=3`
3. Capture the window via Spout inside Resolume Arena 7 on Layer 4 with alpha transparency enabled.

## Keyboard Shortcuts & Live Controls
- **1 / 2 / 3**: Switch curated Trance color palettes (Cyan/Magenta, Violet/Emerald, Gold/DeepBlue).
- **B**: Toggle Afterimage motion trails on/off.
- **Space**: Trigger drop overdrive mode (accelerates speed and chaotic displacement).
- **Click (Anywhere)**: Initialize Web Audio API microphone / line-in reactivity (falls back to a built-in 138 BPM kick envelope if no audio input is active).