/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Multiple horizontal harmonic string tiers vibrate simultaneously in distinct standing-wave modes across the dark screen. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uStrings", "TYPE": "float", "DEFAULT": 10.0, "MIN": 4.0, "MAX": 16.0 }, { "NAME": "uHarmonics", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uAmplitude", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.01, "MAX": 0.16 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    
    vec3 col = vec3(0.0);
    
    for (int i = 0; i < 16; i++) {
        if (float(i) >= uStrings) continue;
        float fi = float(i) - uStrings * 0.5;
        float audioFactor = (i < 5) ? uAudioLow : ((i < 10) ? uAudioMid : uAudioHigh);
        
        float wave = uAmplitude * (1.0 + 2.0 * audioFactor) * sin(3.14159265 * uHarmonics * (uv.x + 0.5)) * sin(t + float(i));
        float d = abs(uv.y - wave - fi * 0.05);
        
        float stringGlow = 0.002 / (d + 0.001);
        vec3 strCol = mix(vec3(0.0, 0.8, 1.0), vec3(0.9, 0.2, 1.0), fract(float(i) * 0.2));
        col += strCol * stringGlow;
    }
    
    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}
