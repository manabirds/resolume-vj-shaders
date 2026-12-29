/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Triply periodic gyroid minimal-surface thin shell with hexagonal lattice folding, cell-hash sparsity, diagonal phase wave, and translucent Fresnel rims",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.2, "MIN": 1.0, "MAX": 4.5 },
    { "NAME": "uThickness", "TYPE": "float", "DEFAULT": 0.12, "MIN": 0.04, "MAX": 0.32 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 0.65 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
const float PI = 3.14159265359;
const float TAU = 6.28318530718;
const int MAX_STEPS = 56;
const float HIT_EPSILON = 0.0022;

float shapedFft(float bandVal) {
    return pow(clamp(bandVal, 0.0, 1.0), 2.5) * uAudioGain;
}

float hexCellHash(vec2 p) {
    vec2 h = floor(vec2(p.x * 1.1547, p.y + p.x * 0.57735));
    return fract(sin(dot(h, vec2(127.1, 311.7))) * 43758.5453);
}

float gyroidField(vec3 p, float thickness, float twistPhase) {
    vec3 q = p * uScale;
    float c = cos(twistPhase + q.z * 0.22);
    float s = sin(twistPhase + q.z * 0.22);
    q.xy = mat2(c, -s, s, c) * q.xy;

    // Hexagonal/triangular lattice fold modulation
    vec2 hexP = vec2(abs(q.x), abs(q.y * 0.8660254 + q.x * 0.5));
    float hexLattice = abs(fract(max(hexP.x, hexP.y) * 0.65) - 0.5);
    float g = abs(dot(sin(q), cos(q.yzx))) - thickness;
    return max(g / uScale, (hexLattice - 0.44) * 0.22);
}

vec3 calcGyroidNormal(vec3 p, float thickness, float twistPhase) {
    float e = 0.0025;
    float d0 = gyroidField(p, thickness, twistPhase);
    return normalize(vec3(
        gyroidField(p + vec3(e, 0.0, 0.0), thickness, twistPhase) - d0,
        gyroidField(p + vec3(0.0, e, 0.0), thickness, twistPhase) - d0,
        gyroidField(p + vec3(0.0, 0.0, e), thickness, twistPhase) - d0
    ));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

    float bass = shapedFft(audioBass);
    float med = shapedFft(audioMed);
    float high = shapedFft(audioHigh);

    float loopAngle = (TIME / 8.0) * TAU;
    float tFlow = TIME * uSpeed * 0.85;
    float thickness = uThickness * (0.85 + 0.2 * sin(loopAngle) + 0.55 * bass);
    float twistPhase = tFlow * 0.35 + med * 1.1;

    vec3 ro = vec3(0.35 * sin(loopAngle), 0.28 * cos(loopAngle), tFlow * 0.7 + bass * 0.35);
    vec3 rd = normalize(vec3(uv, 1.35));

    float t = 0.05;
    float minD = 1e4;
    bool hit = false;

    for (int i = 0; i < MAX_STEPS; i++) {
        vec3 pos = ro + rd * t;
        float d = gyroidField(pos, thickness, twistPhase);
        minD = min(minD, abs(d));
        if (abs(d) < HIT_EPSILON) {
            hit = true;
            break;
        }
        t += clamp(abs(d) * 0.85, 0.015, 0.28);
        if (t > 6.0) break;
    }

    vec3 col = vec3(0.0);
    if (hit) {
        vec3 hitPos = ro + rd * t;
        vec3 nrm = calcGyroidNormal(hitPos, thickness, twistPhase);
        float fresnel = pow(clamp(1.0 - abs(dot(nrm, -rd)), 0.0, 1.0), 2.4);

        float sparse = step(0.18, hexCellHash(hitPos.xy * 2.2));
        float diagWave = exp(-pow(fract((hitPos.x + hitPos.y - tFlow * 0.65) * 0.35) - 0.5, 2.0) * 28.0);
        float depthFog = exp(-t * 0.42);

        vec3 rimA = vec3(0.14, 0.84, 1.0);
        vec3 rimB = vec3(0.76, 0.34, 1.0);
        vec3 rimCol = mix(rimA, rimB, 0.5 + 0.5 * sin(hitPos.z * 1.4 + loopAngle));

        float rimDisp = 0.025 * high;
        vec3 dispTint = vec3(
            fresnel * (1.0 + rimDisp),
            fresnel,
            fresnel * (1.0 + rimDisp * 2.0)
        );

        col = rimCol * dispTint * (0.65 + 1.15 * uGlow) * (0.55 + 0.45 * sparse);
        col += vec3(0.88, 0.96, 1.0) * diagWave * (0.45 + 0.95 * high) * fresnel;
        col *= depthFog;
    }

    float aaRim = exp(-minD * 42.0) * (0.25 + 0.55 * uGlow) * (0.6 + 0.8 * high);
    col += vec3(0.15, 0.72, 0.98) * aaRim * (1.0 - clamp(fwidth(minD) * 6.0, 0.0, 0.5));

    if (uCenterGap > 0.001) {
        col *= smoothstep(uCenterGap - 0.02, uCenterGap + 0.05, length(uv));
    }

    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
