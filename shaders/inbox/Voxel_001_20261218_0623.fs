/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "3D Isometric Voxel Cube Field",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gridScale", "TYPE": "float", "DEFAULT": 14.0, "MIN": 6.0, "MAX": 30.0 },
    { "NAME": "waveHeight", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "edgeGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.1, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
    float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

    vec2 iso = vec2(uv.x * 1.73205 + uv.y, -uv.x * 1.73205 + uv.y) * gridScale;
    vec2 id = floor(iso);
    vec2 f = fract(iso);

    float wave = sin(id.x * 0.35 + cos(t) * 2.0) + cos(id.y * 0.35 + sin(t) * 2.0);
    wave = wave * 0.5 * waveHeight * (1.0 + beat * 0.4);

    float face = step(f.x, f.y);
    float edge = min(min(f.x, 1.0 - f.x), min(f.y, 1.0 - f.y));
    float glow = exp(-edge * 20.0) * edgeGlow;

    vec3 topShade = vec3(0.22, 0.25, 0.3);
    vec3 sideShade = vec3(0.08, 0.1, 0.14) * (face > 0.5 ? 1.4 : 0.7);
    vec3 baseCol = (f.x + f.y > 1.0) ? topShade : sideShade;

    vec3 neon = 0.5 + 0.5 * cos(vec3(0.0, 0.33, 0.67) * 6.283 + wave + hueShift * 6.283);
    vec3 col = baseCol + neon * glow * 1.6;
    col += neon * max(wave * 0.15, 0.0);

    gl_FragColor = vec4(col, 1.0);
}
