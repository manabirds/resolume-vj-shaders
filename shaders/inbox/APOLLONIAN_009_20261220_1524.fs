/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Apollonian Tangent Gasket Neon Overlay [Layer3 / Blend: Add or Screen]",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uFoldOffset", "TYPE": "float", "DEFAULT": 0.0, "MIN": -0.5, "MAX": 0.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.004, "MAX": 0.04 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float kick = pow(clamp(uAudioLow + audioBass, 0.0, 1.0), 2.5);
    
    vec2 p = uv * uScale;
    p += vec2(cos(t), sin(t)) * 0.05;
    
    float scale = 1.0;
    float d = 1000.0;
    
    for (int i = 0; i < 8; i++) {
        p = abs(p - floor(p + 0.5 + uFoldOffset));
        float r2 = max(dot(p, p), 0.0001);
        float k = (1.15 + 0.2 * kick) / r2;
        p *= k;
        scale *= k;
        float circleDist = abs(length(p) - 0.6) / scale;
        d = min(d, circleDist);
    }
    
    float glow = uGlow / max(d, 0.0008);
    vec3 colA = vec3(0.1, 0.9, 1.0);
    vec3 colB = vec3(1.0, 0.85, 0.3);
    vec3 col = mix(colA, colB, clamp(length(uv) * 1.5, 0.0, 1.0)) * glow;
    col += vec3(0.9, 0.95, 1.0) * pow(glow * 0.25, 2.0);
    
    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
    
    gl_FragColor = vec4(col, alpha);
}
