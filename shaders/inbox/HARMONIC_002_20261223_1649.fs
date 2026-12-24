/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Harmonic standing wave strings for LED overlay with 3-band FFT reactivity.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uStrings", "TYPE": "float", "DEFAULT": 10.0, "MIN": 4.0, "MAX": 16.0 }, { "NAME": "uHarmonics", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uAmplitude", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.01, "MAX": 0.16 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
#define PI 3.14159265359
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (2.0 * PI / 8.0);
    vec3 col = vec3(0.0);
    float low = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float mid = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    float high = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
    for (int i = 0; i < 16; i++) {
        if (float(i) >= uStrings) continue;
        float fi = float(i);
        float yOffset = (fi - uStrings * 0.5) * (0.8 / max(uStrings, 1.0));
        float mode = fi + 1.0;
        float audioFactor = (fi < 5.0) ? low : ((fi < 11.0) ? mid : high);
        float disp = sin(PI * mode * (uv.x + 0.5)) * sin(t * (1.0 + fi * 0.15)) * (uAmplitude + audioFactor * 0.08);
        float dist = abs(uv.y - (yOffset + disp));
        float intensity = 0.0025 / (dist * dist + 0.0004);
        vec3 stringCol = mix(vec3(0.0, 0.9, 1.0), vec3(0.6, 0.1, 1.0), fi / max(uStrings, 1.0));
        if (fi == 0.0 || fi == uStrings - 1.0) stringCol = vec3(1.0);
        col += stringCol * intensity * (0.7 + audioFactor * 1.5);
    }
    col *= smoothstep(0.08, 0.02, length(uv * 0.1));
    col = smoothstep(0.02, 0.08, col);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
