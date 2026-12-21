/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Harmonic Standing-Wave Resonant Strings Field",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uStrings", "TYPE": "float", "DEFAULT": 10.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "uHarmonics", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uAmplitude", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.01, "MAX": 0.16 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
#define PI 3.14159265359

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopT = mod(TIME * uSpeed, 8.0) / 8.0 * 2.0 * PI;

    float bLow = pow(clamp(uAudioLow, 0.0, 1.0), 2.5) + audioBass * 0.5;
    float bMid = pow(clamp(uAudioMid, 0.0, 1.0), 2.5) + audioMed * 0.5;
    float bHigh = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5) + audioHigh * 0.5;

    vec3 col = vec3(0.0);
    float xNorm = uv.x + 0.5;

    for (int i = 0; i < 16; i++) {
        if (float(i) < uStrings) {
            float fi = float(i);
            float baseNormY = (fi / (uStrings - 1.0) - 0.5) * 0.7;
            float mode = 1.0 + mod(fi, uHarmonics);

            float audioWeight = mix(bLow, bMid, clamp(fi / (uStrings * 0.5), 0.0, 1.0));
            if (fi > uStrings * 0.6) audioWeight = mix(bMid, bHigh, (fi - uStrings * 0.6) / (uStrings * 0.4));

            float standingWave = sin(PI * mode * xNorm) * sin(loopT * (1.0 + fi * 0.15));
            float dispY = baseNormY + standingWave * uAmplitude * (1.0 + audioWeight * 2.0);
            float d = abs(uv.y - dispY);

            float filament = smoothstep(0.005, 0.0, d);
            float glow = 0.004 / (d + 0.005);

            vec3 cCyan = vec3(0.0, 0.9, 1.0);
            vec3 cViolet = vec3(0.7, 0.1, 1.0);
            vec3 strCol = mix(cCyan, cViolet, fi / uStrings);

            col += (strCol * filament * 1.5 + strCol * glow * 0.7) * (1.0 + audioWeight * 1.2);
        }
    }

    col *= smoothstep(0.55, 0.42, abs(uv.x));
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
