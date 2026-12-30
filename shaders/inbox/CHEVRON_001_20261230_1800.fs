/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Stacked symmetrical V-shaped geometric chevron laser frames flank a clean pitch-black center logo safe zone with upward motion.", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.5 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.1, "MAX": 1.5 }, { "NAME": "uSlope", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uSpacing", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.05, "MAX": 0.5 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.3, "MAX": 0.6 }, { "NAME": "uDirection", "TYPE": "float", "DEFAULT": 1.0, "MIN": -1.0, "MAX": 1.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float t = mod(TIME * speed * uDirection, 8.0);
    
    vec2 foldUv = vec2(abs(uv.x), uv.y - t);
    float d = abs(foldUv.y - foldUv.x * uSlope);
    float pattern = mod(d, uSpacing);
    
    float aa = max(fwidth(d), 1e-4);
    float line = (1.0 - smoothstep(0.0, 0.02 + aa * 2.0, pattern)) * uGlow;
    
    // Audio pulse reactivity
    float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    line *= (1.0 + audioBoost * 1.5);
    
    // Center logo safe zone mask
    float centerMask = smoothstep(uCenterGap - 0.05, uCenterGap + 0.05, abs(uv.y) + abs(uv.x) * 0.5);
    
    vec3 col = vec3(0.0, 0.85, 1.0) * line * centerMask;
    col += vec3(0.8, 0.1, 1.0) * line * 0.5 * centerMask;
    
    col = col / (1.0 + col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}
