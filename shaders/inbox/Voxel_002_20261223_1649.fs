/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-Speed Isometric Voxel Field [Layer2]",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "voxelScale", "TYPE": "float", "DEFAULT": 16.0, "MIN": 6.0, "MAX": 30.0 },
    { "NAME": "waveHeight", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "edgeGlow", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "audioReact", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.5 }
  ]
}*/
vec3 palette(float t) {
    return 0.5 + 0.5 * cos(6.2831853 * (vec3(1.0, 1.0, 1.0) * t + vec3(0.0, 0.33, 0.67)));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
    float boost = pow(clamp(audioBass, 0.0, 1.0), 2.5) * audioReact;

    vec2 iso = vec2(uv.x * 1.73205 - uv.y, uv.x * 1.73205 + uv.y) * voxelScale;
    vec2 id = floor(iso);
    vec2 f = fract(iso);

    float h = sin(id.x * 0.35 + t) * cos(id.y * 0.35 + t * 0.5) * waveHeight;
    h += sin((id.x + id.y) * 0.2 + t) * 0.5 * (1.0 + boost);

    float topFace = step(0.0, 1.0 - f.x - f.y);
    vec3 baseCol = palette(h * 0.25 + hueShift);
    vec3 shade = topFace > 0.5 ? vec3(0.85) : (f.x > f.y ? vec3(0.4) : vec3(0.2));
    vec3 col = baseCol * shade * 0.45;

    float dEdge = min(min(f.x, 1.0 - f.x), min(f.y, 1.0 - f.y));
    float diag = abs(f.x + f.y - 1.0) * 0.7071;
    float edge = 1.0 - smoothstep(0.02, 0.08, min(dEdge, diag));
    vec3 neon = palette(h * 0.5 + t * 0.1 + hueShift + 0.5) * edgeGlow * (1.0 + boost * 1.2);
    col += neon * edge;

    col *= smoothstep(1.3, 0.2, length(uv));
    gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
