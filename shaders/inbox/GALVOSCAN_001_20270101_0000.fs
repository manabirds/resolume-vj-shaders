/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] High-speed laser mirror servos trace razor-thin geometric insect wings with blinding white pinpoint flashes at every sharp turning vertex.", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 1.8 }, { "NAME": "uDwell", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }
float sdSegmentDwell(vec2 p, vec2 a, vec2 b, out float dwell) {
    vec2 pa = p - a, ba = b - a;
    float h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-5), 0.0, 1.0);
    dwell = exp(-length(p - a) * 28.0) + exp(-length(p - b) * 28.0);
    return length(pa - ba * h);
}
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv.x = abs(uv.x);
    float t = mod(TIME * speed * 0.8, 8.0);
    float bass = shapeAudio(audioBass) * uAudioGain;
    float med = shapeAudio(audioMed) * uAudioGain;
    float high = shapeAudio(audioHigh) * uAudioGain;
    vec2 p1 = vec2(0.15 * uSpread, 0.0);
    vec2 p2 = vec2(0.55 * uSpread, 0.35 + 0.1 * sin(t + med));
    vec2 p3 = vec2(0.2 * uSpread, 0.55);
    float dwellAcc = 0.0;
    float d1, d2, d3, dw;
    d1 = sdSegmentDwell(uv, p1, p2, dw); dwellAcc += dw;
    d2 = sdSegmentDwell(uv, p2, p3, dw); dwellAcc += dw;
    d3 = sdSegmentDwell(uv, p3, p1, dw); dwellAcc += dw;
    float minDist = min(d1, min(d2, d3));
    float line = smoothstep(0.012, 0.001, minDist);
    vec3 baseCol = mix(vec3(0.0, 0.85, 1.0), vec3(1.0, 0.0, 0.8), high);
    vec3 col = baseCol * line * uGlow * (1.0 + bass * 1.5);
    col += vec3(1.0, 1.0, 1.0) * dwellAcc * uDwell * (1.0 + bass);
    col = acesApprox(col);
    float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = clamp(smoothstep(0.02, 0.08, lum) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col * alpha, alpha);
}
