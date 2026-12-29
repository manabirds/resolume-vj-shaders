/*{ "ISFVSN": "2.0", "CATEGORIES": ["KINETICBAR"], "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Kinetic stage lighting rig of symmetric glowing bars.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uBarCount", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 12.0 }, { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.3, "MAX": 1.4 }, { "NAME": "uStrobe", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    vec2 p = vec2(abs(uv.x), uv.y);
    float loopP = mod(TIME * uSpeed, 8.0) / 8.0;
    float t = loopP * 6.2831853;
    
    float ah = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
    vec3 col = vec3(0.0);
    
    for (int i = 0; i < 12; i++) {
        if (float(i) >= uBarCount) continue;
        float fi = float(i);
        float yPos = -0.7 + fi * (1.4 / uBarCount) * uSpread;
        float barDist = abs(p.y - (yPos + sin(t + fi) * 0.1));
        float line = 1.0 - smoothstep(0.0, 0.015, barDist);
        
        vec3 barCol = mix(vec3(1.0, 0.9, 0.8), vec3(0.0, 0.9, 1.0), fi / 12.0);
        col += barCol * line * (1.0 + ah * uStrobe);
    }
    col = (1.0 - exp(-col * 1.3));
    
    float luma = max(col.r, max(col.g, col.b));
    luma = smoothstep(0.02, 0.08, luma);
    col *= luma;
    
    float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
