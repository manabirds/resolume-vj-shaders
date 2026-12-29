/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Layer 3 Overlay / Blend: Add or Screen - Razor-sharp sweeping laser scan beams.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 5.0 }, { "NAME": "uBeamCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 1.0, "MAX": 16.0 }, { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uSharpness", "TYPE": "float", "DEFAULT": 18.0, "MIN": 4.0, "MAX": 40.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    
    vec3 col = vec3(0.0);
    float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    for (int i = 0; i < 16; i++) {
        if (float(i) >= uBeamCount) break;
        float fi = float(i) + 1.0;
        float angle = fi * 0.523598 + sin(t * 0.5 + fi) * uSpread;
        vec2 dir = vec2(cos(angle), sin(angle));
        float d = abs(dot(uv, dir));
        float beam = pow(max(0.0, 1.0 - d * uSharpness), 4.0);
        
        float phaseOffset = sin(t + fi * 1.5);
        vec3 beamCol = vec3(0.1, 0.8, 1.0) * (0.5 + 0.5 * phaseOffset) + vec3(0.9, 0.2, 0.5) * (0.5 - 0.5 * phaseOffset);
        col += beamCol * beam * (1.0 + audioBoost * 2.0);
    }
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col = (1.0 - exp(-col * 1.3));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
