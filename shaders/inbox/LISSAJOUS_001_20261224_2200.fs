/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Luminous Lissajous parametric curves with multi-phase afterglow trails.", "CREDIT": "VJ Expert", "CATEGORIES": [ "LISSAJOUS" ], "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uFreqA", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 7.0 }, { "NAME": "uFreqB", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.008, "MIN": 0.002, "MAX": 0.025 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopProgress = mod(TIME * uSpeed * 0.1, 1.0);
    float tBase = loopProgress * 6.2831853;
    float audioBoost = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    
    vec3 col = vec3(0.0);
    float minDist = 1.0;
    
    for (int i = 0; i < 48; i++) {
        float ft = float(i) * (6.2831853 / 48.0) + tBase;
        float x = 0.5 * sin(uFreqA * ft + 0.5);
        float y = 0.5 * sin(uFreqB * ft);
        vec2 pt = vec2(x, y);
        float d = length(uv - pt);
        minDist = min(minDist, d);
    }
    
    float glow = uGlow / (minDist + uGlow);
    vec3 curveCol = mix(vec3(0.0, 1.0, 0.8), vec3(1.0, 1.0, 1.0), glow);
    col = curveCol * glow * (1.0 + audioBoost * 2.0);
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
