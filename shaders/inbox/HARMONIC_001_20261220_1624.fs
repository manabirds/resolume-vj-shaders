/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Harmonic Standing Wave Strings",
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
const float PI = 3.14159265359;
const float TWO_PI = 6.28318530718;

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopT = mod(TIME * uSpeed, 8.0) * (TWO_PI / 8.0);
    float xNorm = uv.x + 0.5;
    vec3 col = vec3(0.0);

    float bassBoost = 1.0 + 3.0 * pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float midBoost = 1.0 + 3.0 * pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    float highBoost = 1.0 + 3.0 * pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);

    for (int i = 0; i < 16; i++) {
        if (float(i) >= uStrings) break;
        float fi = float(i);
        float normIdx = fi / max(uStrings - 1.0, 1.0);
        float yBase = (normIdx - 0.5) * 0.7;
        float bandWeight = normIdx < 0.33 ? bassBoost : (normIdx < 0.66 ? midBoost : highBoost);
        float mode = 1.0 + floor(normIdx * uHarmonics);
        float omega = mode * 1.5;
        float wave = sin(PI * mode * (xNorm + 0.5)) * sin(loopT * omega + fi * 0.45);
        float yPos = yBase + wave * uAmplitude * bandWeight;
        float dist = abs(uv.y - yPos);
        float core = 0.0018 / (dist + 0.0018);
        float glow = 0.008 / (dist * dist * 40.0 + 0.03);
        vec3 strCol = mix(vec3(0.0, 0.9, 1.0), vec3(0.65, 0.15, 1.0), normIdx);
        if (normIdx > 0.8) strCol = mix(strCol, vec3(1.0), 0.5);
        col += (strCol * glow + vec3(1.0) * core * 0.6) * (core + glow * 0.7);
    }

    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
