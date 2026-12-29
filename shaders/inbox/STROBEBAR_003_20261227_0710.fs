/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Symmetric architectural rig of stage blinder strobe light bars with DMX pixel segmentation, 2.5D analytical normals, and orbiting speculars.",
  "CATEGORIES": ["Generator"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uBarAngle", "TYPE": "float", "DEFAULT": 0.35, "MIN": -1.2, "MAX": 1.2 },
    { "NAME": "uDotDensity", "TYPE": "float", "DEFAULT": 14.0, "MIN": 4.0, "MAX": 32.0 },
    { "NAME": "uStrobeDuty", "TYPE": "float", "DEFAULT": 0.32, "MIN": 0.05, "MAX": 0.45 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float sdSegmentBar(vec2 p, vec2 a, vec2 b, out float hOut, out float sideSign) {
    vec2 pa = p - a;
    vec2 ba = b - a;
    float h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-5), 0.0, 1.0);
    hOut = h;
    vec2 diff = pa - ba * h;
    vec2 perp = normalize(vec2(-ba.y, ba.x) + 1e-6);
    sideSign = dot(diff, perp);
    return length(diff);
}

float dmxStrobeCell(float normPos, float density, float seed, float duty, float speedT) {
    float cellId = floor(normPos * density);
    float cellF = 0.5 - abs(fract(normPos * density) - 0.5);
    float h = fract(sin(cellId * 113.1 + seed * 59.7) * 43758.5453123);
    float gate = 1.0 - smoothstep(duty * 0.65, duty, fract(speedT + h));
    return smoothstep(0.08, 0.18, cellF) * gate;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

    float bass = pow(clamp(max(audioBass, uAudioLow), 0.0, 1.0), 2.5);
    float mid  = pow(clamp(max(audioMed, uAudioMid), 0.0, 1.0), 2.5);
    float high = pow(clamp(max(audioHigh, uAudioHigh), 0.0, 1.0), 2.5);

    float t8 = TIME * (6.28318530718 / 8.0);
    vec2 p = vec2(abs(uv.x), uv.y) / max(uScale, 0.1);

    float lAng = t8 + TIME * uSpeed * 0.75 + mid * 1.4;
    vec3 L = normalize(vec3(cos(lAng) * 1.3, sin(lAng) * 1.3, 1.25));
    vec3 V = vec3(0.0, 0.0, 1.0);
    vec3 H = normalize(L + V);

    vec3 col = vec3(0.0);
    const int NUM_BARS = 8;
    float duty = clamp(uStrobeDuty, 0.05, 0.45);

    for (int i = 0; i < NUM_BARS; i++) {
        float fi = float(i) / 7.0;
        float row = floor(float(i) * 0.5);
        float column = mod(float(i), 2.0);

        float ang = uBarAngle * (0.45 + 0.55 * fi) + 0.12 * sin(t8 + float(i) * 0.75);
        vec2 dir = vec2(cos(ang), sin(ang));
        vec2 center = vec2(0.28 + 0.34 * column, (row - 1.5) * 0.24);
        vec2 a = center - dir * 0.165;
        vec2 b = center + dir * 0.165;

        float tSeg;
        float sideSign;
        float d = sdSegmentBar(p, a, b, tSeg, sideSign);
        float fw = max(fwidth(d), 1e-4);

        float rBar = 0.028;
        vec2 perp = vec2(-dir.y, dir.x);
        float nx = clamp(sideSign / rBar, -1.0, 1.0);
        float nz = sqrt(max(0.0, 1.0 - nx * nx));
        vec3 N = normalize(vec3(perp * nx, max(nz, 0.15)));

        float spec = pow(max(dot(N, H), 0.0), 42.0);
        float fresnel = pow(1.0 - max(dot(N, V), 0.0), 3.0);
        float housing = 1.0 - smoothstep(rBar - 1.5 * fw, rBar + 1.5 * fw, d);

        float strobeT = TIME * uSpeed * 1.65 + float(i) * 0.125;
        float cell = dmxStrobeCell(tSeg, uDotDensity, float(i), duty, strobeT);
        float ledMask = cell * (1.0 - smoothstep(0.011, 0.011 + 1.5 * fw, d));
        float halo = exp(-d * 46.0) * (0.28 + 0.85 * cell);

        float flash = 0.5 + 1.85 * bass + 1.55 * high;
        col += vec3(0.95, 0.98, 1.0) * ledMask * flash * uGlow;
        col += mix(vec3(0.14, 0.90, 1.0), vec3(0.38, 0.22, 1.0), fi) * halo * flash * uGlow;
        col += vec3(0.35, 0.72, 1.0) * housing * (spec * 0.65 + fresnel * 0.35);
    }

    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
