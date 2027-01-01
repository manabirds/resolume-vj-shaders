/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Bounded circle inversions tuck delicate osculatory ring halos into crisp tangent clusters around an empty central abyss, sparkling solely along razor fractal rims.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uFoldOffset", "TYPE": "float", "DEFAULT": 0.0, "MIN": -0.5, "MAX": 0.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.004, "MAX": 0.04 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float kick = shapeAudio(uAudioLow) * 0.25;
    
    // Conformal slow zoom-shear
    float t = TIME * uSpeed;
    vec2 p = uv * (uScale + kick * 0.3);
    
    // Guaranteed central logo void
    float centerR = length(uv);
    float centerMask = smoothstep(0.18, 0.32, centerR);
    
    float scaleAcc = 1.0;
    float minD = 100.0;
    
    // Constant-bound Apollonian inversive loop
    for (int i = 0; i < 7; i++) {
        // Box fold with animated offset
        p = abs(p - floor(p + 0.5 + uFoldOffset * 0.1)) - (0.5 + uFoldOffset * 0.05);
        
        // Bounded circle inversion
        float r2 = max(dot(p, p), 0.02);
        p /= r2;
        scaleAcc *= r2;
        
        // Measure distance to tangent circle rings
        float dCircle = abs(length(p) - 0.7) * scaleAcc;
        minD = min(minD, dCircle);
    }
    
    // Razor fractal glow
    float glow = (uGlow / max(minD, 0.001)) * centerMask;
    
    // Spectral golden-cyan glow palette
    vec3 colCyan = vec3(0.0, 0.85, 1.0);
    vec3 colGold = vec3(1.0, 0.8, 0.25);
    vec3 col = mix(colCyan, colGold, sin(t + centerR * 6.0) * 0.5 + 0.5) * glow;
    col += vec3(1.0) * pow(glow * 0.4, 2.0);
    
    col = col / (1.0 + col);
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
