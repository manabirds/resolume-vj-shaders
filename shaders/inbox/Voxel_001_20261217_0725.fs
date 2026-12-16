/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-Speed 3D Isometric Voxel Cube Field Layer 2 Background Visual",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 10.0, "MIN": 4.0, "MAX": 22.0 },
    { "NAME": "uWaveHeight", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "uGlowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "uHueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uBassReact", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 hueRotate(vec3 col, float a) {
    vec3 k = vec3(0.57735);
    float c = cos(a * 6.2831853);
    return col * c + cross(k, col) * sin(a * 6.2831853) + k * dot(k, col) * (1.0 - c);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    vec2 tCirc = vec2(cos(t), sin(t));

    vec2 iso = vec2(uv.x * 1.73205 - uv.y, uv.x * 1.73205 + uv.y) * (uScale * 0.5);
    vec2 cell = floor(iso);
    vec2 f = fract(iso);

    float wave = sin(cell.x * 0.35 + tCirc.x * 2.0) * cos(cell.y * 0.35 + tCirc.y * 2.0);
    wave += sin((cell.x + cell.y) * 0.2 - tCirc.x) * 0.5;
    wave *= uWaveHeight * (1.0 + audioBass * uBassReact);

    float face = step(f.x, f.y);
    vec3 shade = mix(vec3(0.12, 0.12, 0.18), vec3(0.04, 0.04, 0.08), face);
    if (f.x + f.y > 1.0) shade *= 1.8;

    vec2 edgeDist = abs(f - 0.5);
    float edge = step(0.46, max(edgeDist.x, edgeDist.y));

    vec3 neonEdge = mix(vec3(0.0, 0.9, 1.0), vec3(1.0, 0.0, 0.7), sin(wave * 2.0 + t) * 0.5 + 0.5);
    neonEdge = mix(neonEdge, vec3(1.0, 0.7, 0.1), clamp(wave * 0.5, 0.0, 1.0));

    vec3 col = shade + neonEdge * (edge * uGlowIntensity * 1.4);
    col += neonEdge * (clamp(wave * 0.3, 0.0, 0.5) * 0.4);

    col = hueRotate(col, uHueShift);
    gl_FragColor = vec4(col, 1.0);
}
