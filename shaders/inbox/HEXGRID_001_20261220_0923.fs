/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Hexagonal Grid Propagating Energy Waves",
  "CREDIT": "Resolume VJ Specialist",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 18.0 },
    { "NAME": "uEdgeWidth", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.01, "MAX": 0.12 },
    { "NAME": "uWaveMode", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float hexDist(vec2 p) {
    p = abs(p);
    return max(dot(p, normalize(vec2(1.0, 1.7320508))), p.x);
}

vec4 hexCoords(vec2 uv) {
    vec2 r = vec2(1.0, 1.7320508);
    vec2 h = r * 0.5;
    vec2 a = mod(uv, r) - h;
    vec2 b = mod(uv - h, r) - h;
    vec2 gv = dot(a, a) < dot(b, b) ? a : b;
    vec2 id = uv - gv;
    return vec4(gv, id);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
    vec2 tCirc = vec2(cos(t), sin(t));

    vec4 h = hexCoords(uv * uScale);
    float d = hexDist(h.xy);
    float edgeDist = 0.5 - d;
    float edgeGlow = smoothstep(uEdgeWidth, 0.0, abs(edgeDist));

    float distCenter = length(h.zw / uScale);
    float radialWave = sin(distCenter * 8.0 - t * 4.0);
    float diagWave = sin((h.z + h.w) * 0.8 + t * 4.0);
    float waveMix = mix(radialWave, diagWave, uWaveMode);

    float waveGlow = pow(max(waveMix, 0.0), 3.0);
    float audioFlash = pow(clamp(uAudioMid, 0.0, 1.0), 2.5) * 3.5;

    vec3 cyan = vec3(0.0, 0.9, 1.0);
    vec3 iceBlue = vec3(0.4, 0.7, 1.0);
    vec3 magenta = vec3(1.0, 0.1, 0.7);

    float colorPhase = sin(distCenter * 3.0 + t + hueShift * 6.2831853) * 0.5 + 0.5;
    vec3 waveCol = mix(mix(cyan, iceBlue, waveMix * 0.5 + 0.5), magenta, colorPhase);

    vec3 col = edgeGlow * (0.2 + waveGlow * 1.5) * waveCol;
    col += edgeGlow * audioFlash * vec3(0.9, 0.95, 1.0);

    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}
