/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A luminous space-filling Hilbert curve traces a recursive fractal path.", "TYPE": "FF_SOURCE", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uOrder", "TYPE": "float", "DEFAULT": 3.0, "MIN": 3.0, "MAX": 5.0 }, { "NAME": "uPulseCount", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 10.0 }, { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.005, "MAX": 0.05 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    vec2 p = uv * 0.5 + 0.5;
    float d = 0.0;
    float accumDist = 0.0;
    int order = int(uOrder);
    float n = pow(2.0, float(order));
    vec2 cp = p;
    for (int i = 0; i < 5; i++) {
        if (i >= order) break;
        cp *= 2.0;
        vec2 v = floor(cp);
        cp = fract(cp);
        float idx = (v.x == 0.0 && v.y == 0.0) ? 0.0 : (v.x == 0.0 && v.y == 1.0) ? 1.0 : (v.x == 1.0 && v.y == 1.0) ? 2.0 : 3.0;
        accumDist = accumDist * 4.0 + idx;
        if (idx == 0.0) cp = cp.yx;
        else if (idx == 2.0) cp = vec2(1.0) - cp.yx;
    }
    float pathIdx = accumDist / (n * n);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float kick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float pulse = smoothstep(0.1, 0.0, abs(fract(pathIdx * uPulseCount - t * 0.5) - 0.5));
    vec3 col = mix(vec3(0.0, 0.5, 1.0), vec3(1.0, 1.0, 1.0), pulse + kick * 0.5) * (pulse * 2.0 + 0.5) * uGlow;
    col = acesApprox(col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
