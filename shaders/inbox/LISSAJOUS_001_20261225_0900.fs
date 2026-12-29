/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Luminous Lissajous parametric curves with multi-phase afterglow trails on pure black.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uFreqA", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 7.0 }, { "NAME": "uFreqB", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.008, "MIN": 0.002, "MAX": 0.025 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    float audioMod = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    
    float minDist = 1e5;
    float phaseShift = 0.0;
    
    for (int i = 0; i < 48; i++) {
        float pt = t + float(i) * 0.02;
        float curveX = sin(uFreqA * pt + phaseShift) * 0.4;
        float curveY = sin(uFreqB * pt) * 0.4;
        vec2 p = vec2(curveX, curveY);
        float d = length(uv - p);
        minDist = min(minDist, d);
    }
    
    float intensity = uGlow / (minDist * minDist + 0.001);
    intensity *= (1.0 + audioMod * 2.0);
    
    vec3 col = vec3(0.0, intensity * 0.8, intensity);
    if (minDist < 0.05) {
        col += vec3(intensity * 0.2);
    }
    
    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);
    col = (1.0 - exp(-col * 1.3));
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}
