/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Parallel harmonic strings suspended across pure pitch-black emptiness vibrate into crisp multi-node standing waves sculpted by three-band frequency energy.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uStrings", "TYPE": "float", "DEFAULT": 10.0, "MIN": 4.0, "MAX": 16.0 }, { "NAME": "uHarmonics", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uAmplitude", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.01, "MAX": 0.16 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    
    vec3 col = vec3(0.0);
    float lowVal = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float midVal = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    float highVal = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
    
    for (int i = 0; i < 16; i++) {
        if (float(i) >= uStrings) continue;
        float fi = float(i);
        float yBase = -0.6 + fi * (1.2 / max(uStrings - 1.0, 1.0));
        
        float audioEnergy = (fi < uStrings * 0.33) ? lowVal : ((fi < uStrings * 0.66) ? midVal : highVal);
        float disp = sin(3.14159265 * uHarmonics * (uv.x + 0.5)) * sin(t * 3.0 + fi) * uAmplitude * (1.0 + audioEnergy * 2.0);
        
        float stringDist = abs(uv.y - (yBase + disp));
        float stringGlow = 0.002 / (stringDist + 0.001);
        
        vec3 stringCol = mix(vec3(0.0, 0.9, 1.0), vec3(0.8, 0.2, 1.0), fi / uStrings);
        col += stringCol * stringGlow * (1.0 + audioEnergy);
    }
    
    col = col / (1.0 + col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
