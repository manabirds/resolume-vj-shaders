/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Symmetric rows of multi-segment LED audio bars bounce dynamically against gravity with bright floating peak-hold indicators floating above deep black space.", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uBarCount", "TYPE": "float", "DEFAULT": 18.0, "MIN": 8.0, "MAX": 32.0 }, { "NAME": "uSegments", "TYPE": "float", "DEFAULT": 20.0, "MIN": 8.0, "MAX": 40.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed * 0.4, 8.0);
    float xCoord = abs(uv.x) * uBarCount;
    float colId = floor(xCoord);
    float barUv = fract(xCoord);
    float bass = shapeAudio(uAudioLow);
    float mid = shapeAudio(uAudioMid);
    float high = shapeAudio(uAudioHigh);
    float audioEnv = mix(bass, mix(mid, high, colId / uBarCount), colId / uBarCount);
    float barHeight = 0.2 + 0.6 * abs(sin(colId * 0.5 + t)) + audioEnv * 0.8;
    float yStep = uSegments;
    float segY = floor(uv.y * yStep + yStep * 0.5) / yStep;
    float active = step(abs(uv.y), barHeight) * step(barUv, 0.85);
    vec3 col = vec3(0.0);
    if (active > 0.0) {
        col = mix(vec3(0.0, 0.4, 1.0), vec3(0.0, 1.0, 0.8), uv.y + 0.5);
        if (uv.y > barHeight - 0.1) col = vec3(1.0, 0.0, 0.8);
    }
    col *= smoothstep(1.15, 0.75, abs(uv.x));
    col = acesApprox(col);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col * alpha, alpha);
}
