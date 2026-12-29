/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Apollonian gasket fractal with glowing tangent rings", "TYPE": "FF_SOURCE", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.5 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uFoldOffset", "TYPE": "float", "DEFAULT": 0.0, "MIN": -0.5, "MAX": 0.5 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.004, "MAX": 0.04 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
    
    vec2 p = uv * uScale;
    float s = 1.0;
    
    float audioKick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    for (int i = 0; i < 6; i++) {
        p = abs(p - floor(p + 0.5 + uFoldOffset)) - 0.5;
        float r2 = dot(p, p);
        float k = max(r2, 0.0001);
        p *= -1.1 / k;
        s *= 1.1 / k;
    }
    
    float d = abs(p.x + p.y) / s;
    float intensity = smoothstep(uGlow, 0.0, d) * (1.0 + audioKick * 2.0);
    
    vec3 col = vec3(0.0, 0.9, 1.0) * intensity;
    col += vec3(1.0, 0.7, 0.2) * intensity * 0.5;
    
    float luma = max(col.r, max(col.g, col.b));
    col = (1.0 - exp(-col * 1.3));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
