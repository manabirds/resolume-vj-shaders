/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Symmetric LED spectrum equalizer with peak hold.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uBarCount", "TYPE": "float", "DEFAULT": 18.0, "MIN": 8.0, "MAX": 32.0 }, { "NAME": "uSegments", "TYPE": "float", "DEFAULT": 20.0, "MIN": 8.0, "MAX": 40.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0);
    float ax = abs(uv.x);
    vec3 col = vec3(0.0);
    if (ax < 0.6 && abs(uv.y) < 0.5) {
        float id = floor(ax * uBarCount);
        float audioVal = mix(pow(clamp(uAudioLow, 0.0, 1.0), 2.5), pow(clamp(uAudioHigh, 0.0, 1.0), 2.5), id / uBarCount);
        float height = 0.2 + 0.3 * sin(id + t * 2.0) + audioVal * 0.6;
        float segY = (uv.y + 0.5) * uSegments;
        float cellId = floor(segY);
        if (cellId < height * uSegments) {
            float f = cellId / (uSegments * 0.5);
            vec3 baseCol = mix(vec3(0.0, 0.5, 1.0), vec3(0.0, 1.0, 0.8), f);
            if (cellId >= (height * uSegments - 1.0)) {
                baseCol = vec3(1.0, 0.0, 0.8);
            }
            col = baseCol * smoothstep(0.0, 0.1, fract(segY));
        }
    }
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    col *= smoothstep(1.15, 0.75, abs(uv.x));
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
