/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Symmetric stage lighting rigs tilt and pulse rhythmically along the borders.", "TYPE": "FF_SOURCE", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uBarCount", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 12.0 }, { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.3, "MAX": 1.4 }, { "NAME": "uStrobe", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    vec2 p = vec2(abs(uv.x), uv.y);
    p.x -= 0.35 * uSpread;
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float flash = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5) * uStrobe;
    vec3 col = vec3(0.0);
    for (int i = 0; i < 12; i++) {
        if (float(i) >= uBarCount) continue;
        float fi = float(i);
        float yPos = (fi - 5.5) * 0.09;
        vec2 bp = p - vec2(0.0, yPos);
        float angle = 0.2 * sin(t + fi * 0.4);
        mat2 rot = mat2(cos(angle), -sin(angle), sin(angle), cos(angle));
        bp = rot * bp;
        float d = length(max(abs(bp) - vec2(0.04, 0.008), 0.0));
        float strobePulse = step(0.7, fract(t * 3.0 + fi * 0.2));
        float intensity = smoothstep(0.01, 0.0, d) * (0.5 + 0.5 * strobePulse + flash * 2.0);
        col += mix(vec3(0.0, 0.8, 1.0), vec3(1.0, 0.9, 0.7), fi / 12.0) * intensity;
    }
    col = acesApprox(col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
