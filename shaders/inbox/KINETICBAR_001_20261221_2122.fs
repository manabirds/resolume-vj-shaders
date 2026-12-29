/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Symmetric kinetic stage lighting bars", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uBarCount", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 12.0 }, { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.3, "MAX": 1.4 }, { "NAME": "uStrobe", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    vec2 p = vec2(abs(uv.x), uv.y);
    
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.28318;
    float audioPulse = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
    
    vec3 col = vec3(0.0);
    
    for(int i = 0; i < 12; i++) {
        if (float(i) >= uBarCount) continue;
        float fi = float(i);
        float phaseOffset = fi * 0.5;
        
        float barY = sin(t + phaseOffset) * 0.3 * uSpread + (fi - uBarCount * 0.5) * 0.08;
        float barTilt = cos(t * 0.5 + phaseOffset) * 0.2;
        
        vec2 bp = p - vec2(0.2 + fi * 0.04, barY);
        // Rotate
        float c = cos(barTilt), s = sin(barTilt);
        bp = mat2(c, -s, s, c) * bp;
        
        // Capsule SDF approx
        float d = length(bp - vec2(clamp(bp.x, -0.15, 0.15), 0.0));
        
        float chase = step(0.7, sin(t * 4.0 + fi + audioPulse * 3.0)) * uStrobe;
        float intensity = (0.015 / (d + 0.005)) * (0.6 + 0.4 * chase + audioPulse * 2.0);
        
        vec3 barCol = mix(vec3(0.0, 0.8, 1.0), vec3(1.0, 0.6, 0.1), fi / 12.0);
        col += barCol * intensity;
    }
    
    // ACES tonemapping & black floor
    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}
