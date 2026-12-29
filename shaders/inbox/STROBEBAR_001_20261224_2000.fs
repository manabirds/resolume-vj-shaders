/*{ "ISFVSN": "2.0", "CATEGORIES": ["STROBEBAR"], "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Symmetric architectural rig of stage blinder strobe light bars.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 6.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 1.5 }, { "NAME": "uBarAngle", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.57 }, { "NAME": "uDotDensity", "TYPE": "float", "DEFAULT": 10.0, "MIN": 4.0, "MAX": 24.0 }, { "NAME": "uStrobeDuty", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 0.45 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv.x = abs(uv.x);
    float loopP = mod(TIME * uSpeed, 8.0) / 8.0;
    float t = loopP * 6.2831853;
    
    float al = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float ah = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
    
    vec2 p = uv * uScale;
    float bar = abs(p.y - sin(p.x + t) * 0.5);
    float dotCell = fract(p.x * uDotDensity);
    float dotMask = step(uStrobeDuty, dotCell);
    
    float line = (1.0 - smoothstep(0.0, 0.05, bar)) * dotMask;
    vec3 col = vec3(1.0, 0.9, 0.8) * line * uGlow * (1.0 + al + ah);
    col = (1.0 - exp(-col * 1.3));
    
    float luma = max(col.r, max(col.g, col.b));
    luma = smoothstep(0.02, 0.08, luma);
    col *= luma;
    
    float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
