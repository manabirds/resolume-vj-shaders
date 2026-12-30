/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Three nested concentric waveform rings orbit an impenetrable pitch-black central sanctuary, dancing violently to audio impulses with high-frequency laser precision.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.35, "MAX": 0.6 }, { "NAME": "uHarmonic", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 16.0 }, { "NAME": "uWaveAmp", "TYPE": "float", "DEFAULT": 0.08, "MIN": 0.01, "MAX": 0.2 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    vec3 col = vec3(0.0);
    if (r > uCenterGap) {
        for (int i = 1; i <= 4; i++) {
            float fi = float(i);
            float targetR = 0.4 + fi * 0.12 + sin(theta * uHarmonic + t * fi) * uWaveAmp;
            float ring = smoothstep(0.012 * uScale, 0.0, abs(r - targetR));
            vec3 ringColor = mix(vec3(0.0, 0.9, 1.0), vec3(1.0, 0.4, 0.8), fi / 4.0);
            col += ringColor * ring * uGlow;
        }
    }
    col = acesApprox(col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    luma = smoothstep(0.02, 0.08, luma);
    col *= luma;
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
