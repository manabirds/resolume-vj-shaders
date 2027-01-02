/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Harmonic parametric curves sweep through multidimensional loops, leaving lingering multi-phase afterglow trails that slowly dissolve.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uFreqA", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 7.0 }, { "NAME": "uFreqB", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.008, "MIN": 0.002, "MAX": 0.025 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    vec3 col = vec3(0.0);
    float minDist = 10.0;
    
    for (int i = 0; i < 48; i++) {
        float pt = float(i) * 0.130899 + t;
        float x = 0.5 * sin(uFreqA * pt + 1.57);
        float y = 0.5 * sin(uFreqB * pt);
        vec2 p2d = vec2(x, y);
        minDist = min(minDist, length(uv - p2d));
    }
    
    float audioBoost = pow(clamp(uAudioMid, 0.0, 1.0), 2.5) * 0.7;
    float intensity = smoothstep(uGlow + 0.015, uGlow, minDist) + audioBoost;
    col = vec3(0.1, 0.9, 0.8) * intensity + vec3(0.9, 1.0, 1.0) * intensity * 0.4;
    
    col = col / (1.0 + col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
