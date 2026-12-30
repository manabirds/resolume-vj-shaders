/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Motorized light bars pivot symmetrically from dual overhead rigs, executing precise angular ballets that carve clean glowing lines across the surrounding darkness.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uBarCount", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 12.0 }, { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.3, "MAX": 1.4 }, { "NAME": "uStrobe", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    vec2 p = vec2(abs(uv.x), uv.y);
    float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    float audioHigh = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
    vec3 col = vec3(0.0);
    for (int i = 0; i < 12; i++) {
        if (float(i) < uBarCount) {
            float fi = float(i);
            float angle = sin(t + fi * 0.4) * 0.6 * uSpread;
            vec2 barPos = vec2(-0.25 - fi * 0.04 * uSpread, 0.3 - fi * 0.07);
            vec2 dir = vec2(cos(angle), sin(angle));
            vec2 pa = p - barPos;
            float h = clamp(dot(pa, dir) / dot(dir, dir), -0.2, 0.2);
            float d = length(pa - dir * h);
            float strobePulse = step(0.5, sin(t * 4.0 + fi * 1.5) * uStrobe + 0.5);
            float intensity = (0.015 / (d + 0.005)) * (0.6 + 0.4 * strobePulse + audioHigh * 2.0);
            vec3 barColor = mix(vec3(0.0, 0.9, 1.0), vec3(1.0, 0.6, 0.1), fi / 12.0);
            col += barColor * intensity;
        }
    }
    col = acesApprox(col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    luma = smoothstep(0.02, 0.08, luma);
    col *= luma;
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
