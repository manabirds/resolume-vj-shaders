/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Luminous Lissajous parametric curves with multi-phase afterglow trails on pure pitch-black background.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uFreqA", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 7.0 }, { "NAME": "uFreqB", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.008, "MIN": 0.002, "MAX": 0.025 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    
    vec3 col = vec3(0.0);
    float minDist = 10.0;
    float audio = shapeAudio(uAudioMid);
    
    const int MAX_SEG = 48;
    for (int i = 0; i < MAX_SEG; i++) {
        float ft = float(i) / float(MAX_SEG) * 6.2831853;
        float curveT = ft + t;
        vec2 p = vec2(
            sin(uFreqA * curveT + 1.57) * 0.4,
            sin(uFreqB * curveT) * 0.4
        );
        float d = length(uv - p);
        minDist = min(minDist, d);
    }
    
    float intensity = uGlow / max(minDist, 0.0001);
    intensity = smoothstep(0.0, 1.0, intensity);
    
    col = vec3(0.0, 1.0, 0.8) * intensity * (1.0 + audio * 2.0);
    col += vec3(0.8, 0.2, 1.0) * (uGlow * 0.5 / max(minDist + 0.05, 0.001));
    
    col = smoothstep(0.02, 0.08, col);
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}
