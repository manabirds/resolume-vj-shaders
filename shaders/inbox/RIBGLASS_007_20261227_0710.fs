/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "RIBGLASS - Layer 4 vertical fluted glass pillars refracting iridescent liquid light with hexagonal/triangular lattice folding, cell-hash sparsity, and a sweeping diagonal luminous phase wave.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uRibs", "TYPE": "float", "DEFAULT": 24.0, "MIN": 4.0, "MAX": 64.0 },
    { "NAME": "uRefraction", "TYPE": "float", "DEFAULT": 0.18, "MIN": 0.0, "MAX": 0.5 },
    { "NAME": "uIridescence", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 }
  ]
}*/
const float TAU = 6.28318530718;

vec3 cosineIridescentPalette(float t) {
    vec3 a = vec3(0.45, 0.42, 0.55);
    vec3 b = vec3(0.42, 0.44, 0.45);
    vec3 c = vec3(1.0, 1.0, 1.0);
    vec3 d = vec3(0.05, 0.28, 0.58);
    return a + b * cos(TAU * (c * t + d));
}

float cellHash21(vec2 p) {
    p = fract(p * vec2(234.34, 435.345));
    p += dot(p, p + 34.23);
    return fract(p.x * p.y);
}

vec4 hexTriLatticeFold(vec2 p) {
    vec2 r = vec2(1.0, 1.7320508);
    vec2 h = r * 0.5;
    vec2 a = mod(p, r) - h;
    vec2 b = mod(p - h, r) - h;
    vec2 gv = (dot(a, a) < dot(b, b)) ? a : b;
    vec2 id = p - gv;
    vec2 triFold = abs(gv);
    float edge = max(dot(triFold, normalize(r)), triFold.x);
    float distToBorder = 0.5 - edge;
    return vec4(distToBorder, cellHash21(floor(id * 2.0 + 0.5)), gv.x, gv.y);
}

vec3 sampleLiquidLight(vec2 p, float phase, float iridescence, float midBoost) {
    vec4 lat = hexTriLatticeFold(p * 3.2 + vec2(0.0, phase * 0.35));
    float sparseActive = smoothstep(0.45, 0.92, lat.y);
    float triLine = exp(-lat.x * 24.0) * (0.35 + 0.85 * sparseActive);

    float flow = sin(p.x * 2.8 + sin(p.y * 3.4 - phase)) * 0.45 + cos(p.y * 2.2 + phase);
    float diagProj = dot(p, vec2(0.7071, 0.7071));
    float diagWave = pow(0.5 + 0.5 * sin(diagProj * 5.2 - phase * 2.0), 4.0);

    vec3 baseCol = cosineIridescentPalette(flow * 0.25 * iridescence + lat.y * 0.35 + phase * 0.08);
    vec3 cellGlow = cosineIridescentPalette(lat.y + 0.2 + phase * 0.12) * triLine;
    vec3 waveHighlight = vec3(0.78, 0.94, 1.0) * diagWave * (0.45 + 0.85 * midBoost);

    return baseCol * (0.38 + 0.62 * sparseActive) + cellGlow * 0.65 + waveHighlight;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t8 = fract(TIME / 8.0);
    float tau8 = t8 * TAU;
    float mid = pow(clamp(max(uAudioMid, audioMed), 0.0, 1.0), 2.5);
    float phase = tau8 * max(0.25, floor(uSpeed + 0.5));

    float ribCoord = fract(uv.x * uRibs) * 2.0 - 1.0;
    float lensNx = clamp(ribCoord, -0.98, 0.98);
    float lensNz = sqrt(max(1.0 - lensNx * lensNx, 0.01));
    vec3 ribNormal = normalize(vec3(lensNx, 0.0, lensNz));

    float refrScale = uRefraction * (1.0 + 0.45 * mid);
    vec2 refrOffset = ribNormal.xy * refrScale;

    float disp = 0.035 * uIridescence;
    float rCh = sampleLiquidLight(uv + refrOffset * (1.0 - disp), phase, uIridescence, mid).r;
    float gCh = sampleLiquidLight(uv + refrOffset, phase, uIridescence, mid).g;
    float bCh = sampleLiquidLight(uv + refrOffset * (1.0 + disp), phase, uIridescence, mid).b;
    vec3 col = vec3(rCh, gCh, bCh);

    vec3 lightDir = normalize(vec3(0.55 * sin(tau8), 0.4, 0.85));
    float spec = pow(max(dot(reflect(-lightDir, ribNormal), vec3(0.0, 0.0, 1.0)), 0.0), 18.0);
    float ribSeam = pow(abs(ribCoord), 6.0);
    col += vec3(0.65, 0.88, 1.0) * spec * (0.45 + 0.75 * mid) * uGlow;
    col *= (1.0 - 0.35 * ribSeam);

    col = (1.0 - exp(-col * 1.3));
    float alpha = 1.0;
    gl_FragColor = vec4(col, alpha);
}
