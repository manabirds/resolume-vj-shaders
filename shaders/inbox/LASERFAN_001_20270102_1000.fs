/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Twin bottom-edge emitters project crisp upward laser fans across wide pitch-black stage space, slicing open and shut in synchronized symmetrical sweeps.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uEmitterCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 8.0 }, { "NAME": "uFanSpread", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "uBeamDensity", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 14.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    
    vec3 col = vec3(0.0);
    float highVal = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
    
    for (int i = 0; i < 4; i++) {
        if (float(i) * 2.0 >= uEmitterCount) continue;
        float fi = float(i);
        float emitterX = 0.3 + fi * 0.2;
        
        for (int s = -1; s <= 1; s += 2) {
            float ex = float(s) * emitterX;
            vec2 emitterPos = vec2(ex, -0.6);
            vec2 dir = uv - emitterPos;
            float angle = atan(dir.x, dir.y);
            
            float fan = pow(max(cos(angle * uBeamDensity + t * s), 0.0), 20.0) * uFanSpread;
            float beam = fan / (length(dir) + 0.1);
            
            vec3 beamCol = mix(vec3(0.0, 1.0, 0.8), vec3(0.2, 0.6, 1.0), abs(ex));
            col += beamCol * beam * (0.8 + highVal * 2.0);
        }
    }
    
    col = col / (1.0 + col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
