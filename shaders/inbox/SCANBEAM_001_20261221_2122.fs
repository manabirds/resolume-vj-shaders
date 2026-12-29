/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Sharp laser scan beams and volumetric streaks", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 5.0 }, { "NAME": "uBeamCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 1.0, "MAX": 16.0 }, { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uSharpness", "TYPE": "float", "DEFAULT": 18.0, "MIN": 4.0, "MAX": 40.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 6.0) / 6.0 * 6.28318;
    float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    vec3 col = vec3(0.0);
    
    for(int i = 0; i < 16; i++) {
        if (float(i) >= uBeamCount) continue;
        float fi = float(i);
        
        float angle = t + fi * (6.28318 / uBeamCount) * uSpread;
        vec2 dir = vec2(cos(angle), sin(angle));
        
        // Line SDF from origin
        float d = abs(dot(uv, vec2(-dir.y, dir.x)));
        
        float beamCore = pow(max(0.0, 1.0 - d * uSharpness), 3.0);
        beamCore *= (0.8 + 0.5 * sin(t * 2.0 + fi) + audioBoost * 1.5);
        
        vec3 beamCol = vec3(0.1, 0.9, 1.0);
        if (mod(fi, 3.0) == 1.0) beamCol = vec3(1.0, 0.2, 0.6);
        if (mod(fi, 3.0) == 2.0) beamCol = vec3(0.2, 1.0, 0.4);
        
        col += beamCol * beamCore;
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
