/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Harmonic Standing-Wave Strings with 3-Band FFT",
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
#define TWO_PI 6.28318530718

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * TWO_PI / 8.0;

    float low = pow(clamp(uAudioLow + audioBass, 0.0, 1.0), 2.5);
    float mid = pow(clamp(uAudioMid + audioMed, 0.0, 1.0), 2.5);
    float high = pow(clamp(uAudioHigh + audioHigh, 0.0, 1.0), 2.5);

    vec3 col = vec3(0.0);
    float stringCount = clamp(uStrings, 4.0, 16.0);

    for (int i = 0; i < 16; i++) {
        if (float(i) >= stringCount) continue;
        float fi = float(i);
        float normI = fi / stringCount;

        // Assign audio reaction band by string height
        float bandBoost = (normI < 0.33) ? low : (normI < 0.66 ? mid : high);

        float baseHeight = (normI - 0.5) * 0.8;
        float mode = 1.0 + floor(mod(fi, uHarmonics));
        float xNorm = uv.x + 0.5;
        
        // Fixed-end standing wave calculation
        float wave = sin(PI * mode * xNorm) * sin(t * mode + fi * 0.4) * (uAmplitude + bandBoost * 0.08);
        float dist = abs(uv.y - (baseHeight + wave));

        // Resolution-independent AA filament
        float filament = 0.003 / (dist + 0.0015);
        
        vec3 stringCol = mix(vec3(0.0, 0.8, 1.0), vec3(0.7, 0.1, 1.0), normI);
        stringCol = mix(stringCol, vec3(1.0), pow(smoothstep(0.006, 0.0, dist), 2.0));
        col += stringCol * filament;
    }

    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}
