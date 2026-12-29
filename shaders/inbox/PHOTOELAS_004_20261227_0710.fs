/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Circular polariscope isochromatic stress fringe rings with polar logarithmic spiral interference framing a pitch-black transparent center logo zone.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uFringeFreq", "TYPE": "float", "DEFAULT": 18.0, "MIN": 8.0, "MAX": 36.0 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.46, "MIN": 0.35, "MAX": 0.72 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uSpiralTwist", "TYPE": "float", "DEFAULT": 2.5, "MIN": 0.0, "MAX": 6.0 }
  ]
}*/
#define PI 3.14159265359
#define TAU 6.28318530718

float shapedFft(float v) {
    return pow(clamp(v, 0.0, 1.0), 2.5);
}

vec3 acesApprox(vec3 x) {
    x *= 0.65;
    return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}

float layer3Alpha(inout vec3 col) {
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    return clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

    float bass = shapedFft(audioBass) * uAudioGain;
    float med = shapedFft(audioMed) * uAudioGain;
    float high = shapedFft(audioHigh) * uAudioGain;

    float t8 = fract(TIME * 0.125) * TAU;
    float stressRot = t8 + TIME * uSpeed * 0.4 + med * 1.1;

    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    float logR = log(max(r, 1e-4));

    float gap = max(uCenterGap, 0.35);
    float safeMask = smoothstep(gap, gap + 0.06, r);
    float outerFade = 1.0 - smoothstep(0.75, 1.05, r);

    vec2 sxx = vec2(0.0);
    float sxy = 0.0;
    const int DIPOLES = 4;
    for (int i = 0; i < DIPOLES; i++) {
        float fi = float(i);
        float a = stressRot + fi * (PI * 0.5);
        vec2 loadPos = vec2(cos(a), sin(a)) * (0.72 - 0.08 * bass);
        vec2 d = uv - loadPos;
        float r2 = max(dot(d, d), 0.004);
        float invR4 = 1.0 / (r2 * r2);
        sxx.x += (d.x * d.x - d.y * d.y) * invR4;
        sxy += 2.0 * d.x * d.y * invR4;
    }

    float stressDiff = sqrt(sxx.x * sxx.x + sxy * sxy);
    float spiralA = sin(uSpiralTwist * theta + logR * 5.0 - t8 * 2.0);
    float spiralB = cos(uSpiralTwist * theta - logR * 5.0 + t8 * 2.0);
    float beatRipple = 0.35 * sin(r * 24.0 - t8 * 3.0 - bass * 4.0) * (0.3 + bass);

    float N = (stressDiff * 0.14 + 0.28 * (spiralA * spiralB) + beatRipple) * uFringeFreq * (1.0 + 0.25 * bass);
    vec3 birefringence = 0.5 + 0.5 * cos(N * vec3(1.0, 1.15, 1.32) + vec3(0.0, 0.6, 1.2) + high * 1.5);

    float fw = max(fwidth(N), 1e-4);
    float contour = exp(-abs(fract(N * 0.5) - 0.5) / max(fw * 0.18, 0.03));

    vec3 paletteCyan = vec3(0.08, 0.85, 0.96);
    vec3 paletteViolet = vec3(0.55, 0.22, 0.96);
    vec3 paletteGold = vec3(0.96, 0.78, 0.42);

    vec3 fringeColor = mix(paletteViolet, paletteCyan, birefringence.r);
    fringeColor = mix(fringeColor, paletteGold, birefringence.b * (0.45 + 0.55 * high));
    fringeColor *= (0.45 + 0.95 * birefringence.g) * (0.45 + contour * (0.7 + uGlow));

    vec3 col = fringeColor * (1.0 + 0.45 * high + 0.3 * bass) * safeMask * outerFade;
    col = acesApprox(col * 1.45);
    col = (1.0 - exp(-col * 1.3));

    float alpha = layer3Alpha(col);
    gl_FragColor = vec4(col, alpha);
}
