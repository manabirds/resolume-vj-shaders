/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Stereographic projection of 4D Hopf fibration torus fiber rings with bilateral mirror architectural framing and center logo safe zone.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.6, "MAX": 1.6 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.44, "MIN": 0.35, "MAX": 0.72 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.88, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uFiberCount", "TYPE": "float", "DEFAULT": 16.0, "MIN": 12.0, "MAX": 18.0 }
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

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

    float bass = shapedFft(audioBass) * uAudioGain;
    float mid  = shapedFft(audioMed)  * uAudioGain;
    float high = shapedFft(audioHigh) * uAudioGain;

    float tLoop = TIME * (TAU / 8.0) * uSpeed;
    float r = length(uv);
    float gap = max(uCenterGap, 0.35);
    float safeMask = smoothstep(gap, gap + 0.075, r);

    // Bilateral mirror architectural framing (abs(uv.x)) with stepped geometric arches & edge sweeps
    vec2 bUv = vec2(abs(uv.x), uv.y);
    float stepX = abs(fract(bUv.x * 6.0) - 0.5);
    float archBand = abs(length(vec2(bUv.x * 0.85, max(bUv.y, 0.0))) - 0.72);
    float fwArch = max(fwidth(archBand), 0.002);
    float archLine = (1.0 - smoothstep(0.0, fwArch * 2.0, archBand)) * smoothstep(0.32, 0.5, bUv.x);
    float edgeSweep = exp(-abs(bUv.x - 0.78 - 0.05 * sin(tLoop * 2.0)) * 36.0) *
                      pow(clamp(0.5 + 0.5 * sin(bUv.y * 10.0 - tLoop * 4.0), 0.0, 1.0), 4.0);
    float stepGrid = (1.0 - smoothstep(0.0, max(fwidth(stepX), 0.002) * 1.8, stepX)) * smoothstep(0.55, 0.85, bUv.x);

    // 4D Hopf fibration stereographic projection of linked great-circle fibers
    vec2 p = uv / max(uScale, 0.1);
    float precess = tLoop + mid * 1.4;
    float spread = 0.56 + 0.14 * sin(tLoop * 2.0) + 0.12 * bass;
    int fiberCap = int(clamp(floor(uFiberCount + 0.5), 12.0, 18.0));

    vec3 ringAccum = vec3(0.0);
    const int MAX_FIBERS = 18;
    for (int i = 0; i < MAX_FIBERS; i++) {
        if (i < fiberCap) {
            float fi = float(i) / float(fiberCap);
            float eta = 0.55 + 0.35 * sin(fi * TAU + precess * 0.5);
            float phi = fi * TAU + precess;

            // Stereographic projection of S^3 Hopf torus circle into R^2
            float ringRad = spread * (0.45 + 0.35 / max(sin(eta), 0.35));
            vec2 center = spread * 0.55 * vec2(cos(phi), sin(phi)) * cos(eta * 0.85);
            // Elliptical foreshortening from 4D camera tilt
            vec2 rel = p - center;
            float tilt = 0.65 + 0.25 * cos(phi - tLoop);
            float dCircle = abs(length(vec2(rel.x, rel.y / max(tilt, 0.35))) - ringRad * 0.55);

            float fwC = max(fwidth(dCircle), 0.0018);
            float core = 1.0 - smoothstep(0.0, fwC * 1.8, dCircle);
            float halo = exp(-dCircle * 34.0) * 0.42 * uGlow;

            vec3 cCyan = vec3(0.08, 0.92, 1.0);
            vec3 cViolet = vec3(0.58, 0.24, 1.0);
            vec3 cMag = vec3(1.0, 0.22, 0.76);
            float specPhase = fract(fi + 0.25 * sin(tLoop) + 0.35 * high);
            vec3 fiberCol = mix(cCyan, cViolet, smoothstep(0.0, 0.5, specPhase));
            fiberCol = mix(fiberCol, cMag, smoothstep(0.5, 1.0, specPhase));

            ringAccum += fiberCol * (core * (0.85 + 0.9 * bass) + halo);
        }
    }

    vec3 frameCol = vec3(0.18, 0.78, 1.0) * (archLine * 0.7 + stepGrid * 0.35)
                  + vec3(0.92, 0.35, 0.98) * edgeSweep * (0.6 + 1.1 * high);

    vec3 col = (ringAccum * 0.42 + frameCol) * safeMask * (0.7 + uGlow * 0.6);
    col = acesApprox(col * 1.35);
    col = (1.0 - exp(-col * 1.3));

    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    alpha = min(alpha, layer3Alpha(col));
    gl_FragColor = vec4(col, alpha);
}
