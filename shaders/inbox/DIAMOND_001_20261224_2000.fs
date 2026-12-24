/*{ "ISFVSN": "2.0", "CATEGORIES": ["DIAMOND"], "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Nested geometric diamond wireframe frames flanking center logo safe zone.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 6.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.35, "MAX": 0.7 }, { "NAME": "uAspectSkew", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "uFlareGain", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uDirection", "TYPE": "float", "DEFAULT": 1.0, "MIN": -1.0, "MAX": 1.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    if (length(uv) < uCenterGap) {
        gl_FragColor = vec4(0.0);
        return;
    }
    float loopP = mod(TIME * uSpeed, 8.0) / 8.0;
    float t = loopP * 6.2831853 * uDirection;
    
    float al = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float dNorm = (abs(uv.x) + abs(uv.y) * uAspectSkew) * uScale - t;
    float diamond = abs(fract(dNorm) - 0.5) / max(fwidth(dNorm), 0.0001);
    float line = 1.0 - smoothstep(0.0, 0.08, diamond);
    
    vec3 col = vec3(0.0, 0.9, 1.0) * line * uGlow;
    col += vec3(1.0, 0.8, 0.2) * al * line;
    
    float luma = max(col.r, max(col.g, col.b));
    luma = smoothstep(0.02, 0.08, luma);
    col *= luma;
    
    float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
