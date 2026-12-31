/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Symmetric LED spectrum bars rise and fall with peak-hold gravity indicators around a completely open central logo protection zone.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uBarCount", "TYPE": "float", "DEFAULT": 18.0, "MIN": 8.0, "MAX": 32.0 }, { "NAME": "uSegments", "TYPE": "float", "DEFAULT": 20.0, "MIN": 8.0, "MAX": 40.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float aLow = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float aMid = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    float aHigh = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
    float xAbs = abs(uv.x);
    float barId = floor(xAbs * uBarCount);
    float barHash = fract(sin(barId * 43.12) * 43758.5453);
    float audioEnv = (barId < uBarCount * 0.33) ? aLow : ((barId < uBarCount * 0.66) ? aMid : aHigh);
    float height = 0.2 + 0.5 * abs(sin(t + barHash * 6.28)) + audioEnv * 0.8;
    vec3 col = vec3(0.0);
    if (xAbs < 0.45 && abs(uv.y) < height) {
        float segY = fract(abs(uv.y) * uSegments);
        if (segY > 0.15) {
            float lNorm = abs(uv.y) / height;
            vec3 barColor = mix(vec3(0.0, 0.6, 1.0), vec3(1.0, 0.1, 0.6), lNorm);
            col += barColor * smoothstep(1.15, 0.75, xAbs);
        }
    }
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
