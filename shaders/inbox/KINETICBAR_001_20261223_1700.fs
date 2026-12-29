/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Layer 3 Overlay / Blend: Add or Screen - Kinetic stage lighting rig of symmetric glowing bars.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uBarCount", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 12.0 }, { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.3, "MAX": 1.4 }, { "NAME": "uStrobe", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    
    vec2 p = vec2(abs(uv.x), uv.y);
    vec3 col = vec3(0.0);
    float audioBoost = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
    
    for (int i = 0; i < 12; i++) {
        if (float(i) >= uBarCount) break;
        float fi = float(i);
        float yPos = (fi - uBarCount * 0.5) * 0.1 * uSpread + sin(t + fi * 0.5) * 0.05;
        float dist = abs(p.y - yPos);
        
        float barWidth = 0.4 + sin(t * 2.0 + fi) * 0.1;
        float bar = smoothstep(0.02, 0.0, dist) * step(p.x, barWidth);
        
        float blink = step(0.5, sin(t * 4.0 + fi * 2.0) * uStrobe + (1.0 - uStrobe));
        vec3 barCol = mix(vec3(0.0, 0.9, 1.0), vec3(1.0, 0.5, 0.1), fi / uBarCount);
        col += barCol * bar * blink * (1.0 + audioBoost * 3.0);
    }
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col = (1.0 - exp(-col * 1.3));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
