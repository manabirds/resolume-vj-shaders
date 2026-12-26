/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Simulated dual-axis ILDA galvanometer laser scan wings snap across mirrored geometric segments, flaring into overexposed white dwell points at every sharp corner vertex. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 1.8 }, { "NAME": "uDwell", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 } ]}*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float layer3Alpha(vec3 col, float floorLow, float floorHigh) { float lum = dot(col, vec3(0.2126, 0.7152, 0.0722)); return smoothstep(floorLow, floorHigh, lum); }
float shapedFft(float rawFft, float timeVal, float freqHz) { float idleLfo = 0.22 + 0.14 * sin(timeVal * freqHz * 6.2831853); return clamp(max(rawFft, idleLfo), 0.0, 1.0); }
float sdSegmentDwell(vec2 p, vec2 a, vec2 b, out float dwell) {
    vec2 pa = p - a, ba = b - a;
    float h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-5), 0.0, 1.0);
    dwell = exp(-length(p - a) * 28.0) + exp(-length(p - b) * 28.0);
    return length(pa - ba * h);
}
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float bass = shapedFft(audioBass, TIME, 1.0);
    uv.x = abs(uv.x);
    vec2 a = vec2(0.1 * uSpread, -0.4);
    vec2 b = vec2(0.5 * uSpread, 0.2 + 0.1 * sin(t));
    vec2 c = vec2(0.2 * uSpread, 0.5);
    float d1, d2, dw1, dw2;
    float dist1 = sdSegmentDwell(uv, a, b, dw1);
    float dist2 = sdSegmentDwell(uv, b, c, dw2);
    float line = smoothstep(0.015, 0.0, min(dist1, dist2));
    float dwell = (dw1 + dw2) * uDwell;
    vec3 col = (vec3(0.0, 0.9, 1.0) * line + vec3(1.0) * dwell) * (1.0 + bass * uAudioGain) * uGlow;
    col = acesApprox(col);
    float alpha = layer3Alpha(col, 0.02, 0.08);
    gl_FragColor = vec4(col, alpha);
}
