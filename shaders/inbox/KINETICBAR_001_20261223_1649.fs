/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Kinetic Stage Lighting Rig of Symmetric Glowing Bars",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uBarCount", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 12.0 },
    { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.3, "MAX": 1.4 },
    { "NAME": "uStrobe", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
#define TWO_PI 6.28318530718

float dfCapsule(vec2 p, vec2 a, vec2 b, float r) {
    vec2 pa = p - a, ba = b - a;
    float h = clamp(dot(pa, ba) / dot(ba, ba), 0.0, 1.0);
    return length(pa - ba * h) - r;
}

vec3 acesFilm(vec3 x) {
    float a = 2.51; float b = 0.03; float c = 2.43; float d = 0.59; float e = 0.14;
    return clamp((x * (a * x + b)) / (x * (c * x + d) + e), 0.0, 1.0);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    vec2 p = vec2(abs(uv.x), uv.y);
    float t = mod(TIME * uSpeed, 8.0) * TWO_PI / 8.0;
    float highPulse = pow(clamp(uAudioHigh + audioHigh, 0.0, 1.0), 2.5);

    vec3 col = vec3(0.0);
    float count = clamp(uBarCount, 4.0, 12.0);

    for (int i = 0; i < 12; i++) {
        if (float(i) >= count) continue;
        float fi = float(i);
        float normI = fi / 12.0;

        // Motion & positioning
        float xPos = (fi + 0.5) * (uSpread / count) + 0.05;
        float yOff = sin(t + fi * 0.7) * 0.25;
        float tilt = sin(t * 1.5 + fi * 0.5) * 0.18;
        float barLen = 0.18 + 0.08 * sin(fi + t);

        vec2 a = vec2(xPos - tilt, yOff - barLen);
        vec2 b = vec2(xPos + tilt, yOff + barLen);

        float d = dfCapsule(p, a, b, 0.006);
        
        // Chase strobe
        float chase = fract(t * 2.0 / TWO_PI - normI * 2.0);
        float strobeGate = step(uStrobe * 0.6, chase);
        if (uStrobe < 0.05) strobeGate = 1.0;

        // Glow & Core
        float core = smoothstep(0.008, 0.0, d);
        float glow = 0.005 / (abs(d) + 0.004);

        vec3 outerColor = mix(vec3(0.0, 0.85, 1.0), vec3(1.0, 0.65, 0.1), sin(fi * 0.8 + t) * 0.5 + 0.5);
        vec3 barRgb = (vec3(1.0) * core * 1.5 + outerColor * glow) * strobeGate;
        barRgb *= (1.0 + highPulse * 2.5);
        col += barRgb;
    }

    col = acesFilm(col);
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}
