/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Parallel string bundles vibrate at integer frequency ratios to form fixed nodal nodes and vibrating antinodes.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uStrings", "TYPE": "float", "DEFAULT": 10.0, "MIN": 4.0, "MAX": 16.0 }, { "NAME": "uHarmonics", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uAmplitude", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.01, "MAX": 0.16 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    
    float aLow = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float aMid = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    float aHigh = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
    
    vec3 col = vec3(0.0);
    
    for (int i = 0; i < 16; i++) {
        if (float(i) >= uStrings) continue;
        float fi = float(i);
        float yPos = -0.4 + fi * (0.8 / max(uStrings - 1.0, 1.0));
        
        float audioFactor = (i < 5) ? aLow : ((i < 11) ? aMid : aHigh);
        float disp = sin(3.14159 * uv.x * uHarmonics + t) * uAmplitude * (1.0 + audioFactor * 3.0);
        
        float d = abs(uv.y - (yPos + disp));
        float stringGlow = 0.0015 / (d + 0.001);
        
        vec3 stringCol = mix(vec3(0.2, 0.9, 1.0), vec3(0.9, 0.2, 1.0), fi / uStrings);
        col += stringCol * stringGlow;
    }
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float clip = smoothstep(0.02, 0.08, luma);
    col *= clip;
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}
