/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Dual-frequency parametric phase curves trace interconnected loops around an expansive dark core, leaving persistent cyan and magenta phosphor afterglow trails.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uFreqA", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 7.0 }, { "NAME": "uFreqB", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.008, "MIN": 0.002, "MAX": 0.025 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float audioShaped = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    
    vec3 col = vec3(0.0);
    float minDist = 10.0;
    
    for (int i = 0; i < 48; i++) {
        float ft = t + float(i) * 0.04;
        float delta = 1.57079632 + audioShaped * 0.5;
        float x = sin(uFreqA * ft + delta);
        float y = sin(uFreqB * ft);
        vec2 pt = vec2(x, y) * 0.38;
        float d = length(uv - pt);
        minDist = min(minDist, d);
    }
    
    float intensity = uGlow / max(minDist, 0.001);
    intensity = pow(intensity, 1.4);
    
    col += vec3(0.0, 0.9, 1.0) * intensity * (1.0 + audioShaped * 1.5);
    col += vec3(0.9, 0.1, 0.8) * (uGlow * 0.5 / max(minDist + 0.05, 0.001));
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    luma = smoothstep(0.02, 0.08, luma);
    col *= luma;
    col = col / (1.0 + col);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}
