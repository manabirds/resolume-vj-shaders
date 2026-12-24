/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Symmetric LED spectrum equalizer with multi-band audio reactivity.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uBarCount", "TYPE": "float", "DEFAULT": 18.0, "MIN": 8.0, "MAX": 32.0 }, { "NAME": "uSegments", "TYPE": "float", "DEFAULT": 20.0, "MIN": 8.0, "MAX": 40.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    vec3 col = vec3(0.0);
    float ax = abs(uv.x);
    float ay = uv.y;
    float lowMod = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float midMod = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    float highMod = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
    if (ax < 0.8 && ay > -0.6 && ay < 0.6) {
        float id = floor(ax * uBarCount);
        float normId = id / uBarCount;
        float audioVal = mix(lowMod, highMod, normId) + midMod * 0.5;
        float barHeight = 0.2 + 0.3 * sin(t + normId * 6.283) + audioVal * 0.5;
        barHeight = clamp(barHeight, 0.0, 0.5);
        if (abs(ay) < barHeight) {
            float segY = fract((ay + 0.5) * uSegments);
            if (segY > 0.15) {
                float segNorm = (ay + barHeight) / (2.0 * barHeight);
                vec3 segCol = mix(vec3(0.0, 0.8, 1.0), vec3(0.0, 0.2, 1.0), segNorm);
                if (segNorm > 0.85) segCol = vec3(1.0, 0.0, 0.8);
                col += segCol * (1.2 - abs(ay));
            }
        }
    }
    col *= smoothstep(1.15, 0.75, abs(uv.x));
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
