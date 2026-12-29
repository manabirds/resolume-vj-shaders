/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Luminous parametric harmonograph rails suspend crisp orbiting phase-bead cursors and tapering comet wakes inside a spacious pitch-black field. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uFreqA", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 7.0 }, { "NAME": "uFreqB", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.008, "MIN": 0.002, "MAX": 0.025 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = TIME * uSpeed;
    float mid = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    
    vec3 col = vec3(0.0);
    float minDist = 10.0;
    
    for (int i = 0; i < 48; i++) {
        float pt = float(i) * (6.2831853 / 48.0) + t;
        float px = sin(uFreqA * pt) * 0.4;
        float py = cos(uFreqB * pt) * 0.4;
        float d = length(uv - vec2(px, py));
        minDist = min(minDist, d);
    }
    
    float intensity = uGlow / (minDist + 0.01);
    col += vec3(0.0, 0.9, 0.7) * intensity * (1.0 + mid * 2.0);
    
    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}
