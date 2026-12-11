/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-Speed 2.5D Isometric Voxel Cube Wave Field",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gridScale", "TYPE": "float", "DEFAULT": 16.0, "MIN": 8.0, "MAX": 32.0 },
    { "NAME": "waveHeight", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.1, "MAX": 1.2 },
    { "NAME": "edgeGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "cubeTheme", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
    vec2 loopCirc = vec2(cos(t), sin(t));
    float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

    // Isometric transformation
    vec2 iso = vec2(uv.x * 1.7320508 - uv.y, uv.x * 1.7320508 + uv.y) * gridScale;
    vec2 cell = floor(iso);
    vec2 f = fract(iso);

    // Dynamic undulating wave per voxel cell
    float cellWave = sin(cell.x * 0.25 + loopCirc.x * 2.5) * cos(cell.y * 0.25 + loopCirc.y * 2.5);
    float height = cellWave * waveHeight + beat * 0.3;

    // Analytical 3-face cube decomposition
    float topFace = step(f.x + f.y, 1.0);
    float leftFace = step(f.x, f.y) * (1.0 - topFace);
    float rightFace = (1.0 - step(f.x, f.y)) * (1.0 - topFace);

    // 3D Directional shading (Top: Bright, Left: Mid, Right: Dark Shadow)
    float shade = topFace * 0.95 + leftFace * 0.65 + rightFace * 0.35;

    // Wireframe glowing neon edges
    float e1 = smoothstep(0.06, 0.0, abs(f.x - f.y));
    float e2 = smoothstep(0.06, 0.0, abs(f.x + f.y - 1.0));
    float e3 = smoothstep(0.06, 0.0, min(min(f.x, 1.0 - f.x), min(f.y, 1.0 - f.y)));
    float edges = max(e1, max(e2, e3)) * edgeGlow;

    // Color Themes: 0: Cyber Amber/Cyan, 1: Synth Magenta/Violet, 2: Electric Emerald
    vec3 c1 = vec3(0.0, 0.9, 1.0);
    vec3 c2 = vec3(1.0, 0.45, 0.05);
    if (cubeTheme > 0.5 && cubeTheme < 1.5) {
        c1 = vec3(1.0, 0.05, 0.7); c2 = vec3(0.4, 0.1, 1.0);
    } else if (cubeTheme >= 1.5) {
        c1 = vec3(0.05, 1.0, 0.5); c2 = vec3(0.1, 0.6, 1.0);
    }

    vec3 neonCol = mix(c1, c2, sin(height * 2.0 + t) * 0.5 + 0.5);
    vec3 matteFace = neonCol * 0.22 * shade;
    vec3 col = matteFace + neonCol * edges * (1.2 + beat * 0.6);

    if (hueShift > 0.001) {
        col = fract(col + hueShift);
    }
    col = col / (1.0 + col * 0.35);

    gl_FragColor = vec4(col, 1.0);
}
