/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Concentric polar oscilloscope standing-wave rings.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 16.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.2, "MAX": 0.7 }, { "NAME": "uHarmonic", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 16.0 }, { "NAME": "uWaveAmp", "TYPE": "float", "DEFAULT": 0.1, "MIN": 0.0, "MAX": 0.3 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    if (r < uCenterGap) {
        gl_FragColor = vec4(0.0);
        return;
    }
    float al = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float am = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    float ah = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
    vec3 col = vec3(0.0);
    for (int i = 1; i <= 6; i++) {
        float fi = float(i);
        float bandAudio = (i <= 2) ? al : ((i <= 4) ? am : ah);
        float rTarget = uCenterGap + fi * 0.08 + uWaveAmp * sin(uHarmonic * theta + t * fi + bandAudio * 5.0);
        float d = abs(r - rTarget);
        float w = smoothstep(0.015, 0.0, d);
        vec3 ringCol = mix(vec3(0.0, 0.8, 1.0), vec3(0.8, 0.1, 0.9), fi / 6.0);
        col += ringCol * w * (1.0 + bandAudio * 2.0) * uGlow;
    }
    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
