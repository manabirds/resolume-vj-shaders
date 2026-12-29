/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Dual-axis ILDA galvanometer laser scan wings with 2.5D analytical SDF normals, Fresnel highlights, vertex dwell hotspots, and center safe zone.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 1.8 },
    { "NAME": "uDwell", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.40, "MIN": 0.35, "MAX": 0.68 }
  ]
}*/
#define TAU 6.28318530718

float shapedFft(float x) {
    return pow(clamp(x, 0.0, 1.0), 2.5);
}

vec3 acesApprox(vec3 x) {
    return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}

float layer3Alpha(vec3 c) {
    return clamp(max(c.r, max(c.g, c.b)) * 1.3, 0.0, 1.0);
}

vec2 sdSegmentDwell(vec2 p, vec2 a, vec2 b) {
    vec2 pa = p - a;
    vec2 ba = b - a;
    float h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-5), 0.0, 1.0);
    float dSeg = length(pa - ba * h);
    float dVtx = min(length(p - a), length(p - b));
    return vec2(dSeg, dVtx);
}

float wingEnvelopeSdf(vec2 p, float dihedral, float spread, float tLoop) {
    float minD = 1e5;
    const int N_BEAMS = 12;
    for (int i = 0; i < N_BEAMS; i++) {
        float fi = float(i) / 11.0;
        float a1 = (fi - 0.35) * 1.15 + dihedral;
        float a2 = a1 + 0.22 * sin(tLoop * 2.0 + fi * 3.14);
        vec2 pA = vec2(0.38, -0.18 + 0.36 * fi) * spread;
        vec2 pB = pA + vec2(cos(a2), sin(a2)) * (0.34 + 0.22 * fi) * spread;
        minD = min(minD, sdSegmentDwell(p, pA, pB).x);
    }
    return minD;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

    float bass = shapedFft(audioBass) * uAudioGain;
    float mid  = shapedFft(audioMed)  * uAudioGain;
    float high = shapedFft(audioHigh) * uAudioGain;

    float tLoop = TIME * (TAU / 8.0) * uSpeed;
    float r = length(uv);
    float gap = max(uCenterGap, 0.35);
    float safeMask = smoothstep(gap, gap + 0.07, r);

    // Symmetrical X-mirroring for dual ILDA galvo laser wings
    vec2 p = vec2(abs(uv.x), uv.y);
    float dihedral = 0.28 * sin(tLoop) + 0.42 * mid;

    // 2.5D analytical SDF gradient normals with orbiting 3D point light
    vec2 eps = vec2(0.004, 0.0);
    float dCenter = wingEnvelopeSdf(p, dihedral, uSpread, tLoop);
    float dX = wingEnvelopeSdf(p + eps.xy, dihedral, uSpread, tLoop) - dCenter;
    float dY = wingEnvelopeSdf(p + eps.yx, dihedral, uSpread, tLoop) - dCenter;
    vec3 N = normalize(vec3(-dX, -dY, 0.018));
    vec3 V = vec3(0.0, 0.0, 1.0);
    vec3 L = normalize(vec3(cos(tLoop * 2.0), sin(tLoop * 2.0), 0.65));
    vec3 H = normalize(L + V);

    float fresnel = pow(clamp(1.0 - max(dot(N, V), 0.0), 0.0, 1.0), 3.0);
    float spec = pow(max(dot(N, H), 0.0), 24.0);

    vec3 col = vec3(0.0);
    const int N_BEAMS = 12;
    for (int i = 0; i < N_BEAMS; i++) {
        float fi = float(i) / 11.0;
        float a1 = (fi - 0.35) * 1.15 + dihedral;
        float a2 = a1 + 0.22 * sin(tLoop * 2.0 + fi * 3.14);
        vec2 pA = vec2(0.38, -0.18 + 0.36 * fi) * uSpread;
        vec2 pB = pA + vec2(cos(a2), sin(a2)) * (0.34 + 0.22 * fi) * uSpread;

        vec2 sd = sdSegmentDwell(p, pA, pB);
        float fw = max(fwidth(sd.x), 0.0016);
        float beam = 1.0 - smoothstep(0.0, fw * 1.75, sd.x);
        float bloom = exp(-sd.x * 38.0) * 0.35 * uGlow;

        // Concentrated hot-white ILDA galvo dwell hotspots at segment vertices
        float dwell = exp(-sd.y * 62.0) * uDwell * (1.0 + 1.25 * bass);

        float alt = mod(float(i), 2.0);
        float colorMix = mix(alt, 1.0 - alt, clamp(high * 1.4, 0.0, 1.0));
        vec3 beamCol = mix(vec3(0.08, 0.94, 1.0), vec3(1.0, 0.22, 0.82), colorMix);

        float punch = 0.8 + 1.15 * bass;
        col += beamCol * (beam * punch + bloom) + vec3(1.0, 0.97, 0.92) * dwell;
    }

    // Add 2.5D Fresnel rim & metallic specular glint along wing SDF
    float rimMask = exp(-dCenter * 28.0);
    col += rimMask * (vec3(0.35, 0.85, 1.0) * fresnel * 0.65 + vec3(1.0, 0.9, 0.95) * spec * 0.55);

    col *= safeMask * (0.75 + 0.55 * uGlow);
    col = acesApprox(col * 1.3);
    col = (1.0 - exp(-col * 1.3));

    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    alpha = min(alpha, layer3Alpha(col));
    gl_FragColor = vec4(col, alpha);
}
