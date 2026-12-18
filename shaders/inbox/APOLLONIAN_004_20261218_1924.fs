/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uFoldOffset", "TYPE": "float", "DEFAULT": 0.0, "MIN": -0.5, "MAX": 0.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.004, "MAX": 0.04 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float pulse = pow(clamp(uAudioLow, 0.0, 1.0), 2.5) * 0.3;
    
    vec2 p = uv * uScale;
    float s = 1.0;
    vec2 foldBase = vec2(0.5 + uFoldOffset + sin(t) * 0.1, 0.5 - uFoldOffset + cos(t) * 0.1);
    
    for (int i = 0; i < 7; i++) {
        p = abs(p - floor(p + foldBase));
        float r2 = max(dot(p, p), 0.0001);
        float k = (1.2 + pulse) / r2;
        p *= k;
        s *= k;
    }
    
    float d = abs(length(p) - 1.0) / s;
    float glow = (uGlow / (d + 0.002));
    
    vec3 cCyan = vec3(0.0, 0.9, 1.0);
    vec3 cGold = vec3(1.0, 0.75, 0.2);
    vec3 col = mix(cCyan, cGold, sin(s * 0.05 + t * 2.0) * 0.5 + 0.5) * glow;
    
    float rCenter = length(uv);
    col *= smoothstep(1.3, 0.1, rCenter);
    col = (col * (2.51 * col + 0.03)) / (col * (2.43 * col + 0.59) + 0.14);
    
    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
