/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Parallel vibrating filaments flex dynamically in response to audio frequency bands while maintaining fixed nodal endpoints.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uStrings", "TYPE": "float", "DEFAULT": 10.0, "MIN": 4.0, "MAX": 16.0 }, { "NAME": "uHarmonics", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uAmplitude", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.01, "MAX": 0.16 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    
    float low = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float mid = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    float high = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
    
    vec3 col = vec3(0.0);
    const int MAX_STRINGS = 16;
    for(int i=0; i<MAX_STRINGS; i++) {
        if (float(i) >= uStrings) continue;
        float yPos = (float(i) / (uStrings - 1.0) - 0.5) * 0.8;
        float freqWeight = (i < 5) ? low : ((i < 11) ? mid : high);
        
        float wave = sin(3.14159265 * uHarmonics * (uv.x + 0.5)) * sin(t * 3.0 + float(i));
        float disp = yPos + wave * uAmplitude * (1.0 + freqWeight * 3.0);
        
        float d = abs(uv.y - disp);
        float filament = smoothstep(0.008, 0.001, d);
        
        vec3 colorTint = mix(vec3(0.0, 0.9, 1.0), vec3(0.7, 0.1, 1.0), float(i) / uStrings);
        col += colorTint * filament * (1.0 + freqWeight);
    }
    
    float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    alpha *= smoothstep(0.02, 0.08, lum);
    
    gl_FragColor = vec4(col, alpha);
}
