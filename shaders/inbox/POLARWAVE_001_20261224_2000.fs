/*{ "ISFVSN": "2.0", "CATEGORIES": ["POLARWAVE"], "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Concentric polar oscilloscope standing-wave rings with clean center gap.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.5, "MIN": 1.0, "MAX": 6.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.35, "MAX": 0.7 }, { "NAME": "uHarmonic", "TYPE": "float", "DEFAULT": 8.0, "MIN": 2.0, "MAX": 20.0 }, { "NAME": "uWaveAmp", "TYPE": "float", "DEFAULT": 0.08, "MIN": 0.01, "MAX": 0.2 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    if (r < uCenterGap) {
        gl_FragColor = vec4(0.0);
        return;
    }
    float theta = atan(uv.y, uv.x);
    float loopP = mod(TIME * uSpeed, 8.0) / 8.0;
    float t = loopP * 6.2831853;
    
    float al = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float am = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    float ah = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
    
    vec3 col = vec3(0.0);
    const int NUM_RINGS = 6;
    for (int i = 0; i < NUM_RINGS; ++i) {
        float fi = float(i);
        float targetR = uCenterGap + 0.08 * (fi + 1.0);
        float audioMod = (i < 2) ? al : ((i < 4) ? am : ah);
        float wave = sin(uHarmonic * theta + t * (fi + 1.0)) * (uWaveAmp + audioMod * 0.08);
        float ringDist = abs(r - (targetR + wave));
        float line = 1.0 - smoothstep(0.001, 0.006 + fi * 0.002, ringDist);
        
        vec3 ringCol = mix(vec3(0.0, 0.9, 1.0), vec3(0.8, 0.2, 1.0), fi / 5.0);
        col += ringCol * line * uGleow;
    }
    
    float luma = max(col.r, max(col.g, col.b));
    luma = smoothstep(0.02, 0.08, luma);
    col *= luma;
    
    float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
