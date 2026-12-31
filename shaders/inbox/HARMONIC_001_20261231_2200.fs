/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A parallel set of glowing string curves oscillates in complex harmonic modes, visualizing multi-band audio frequencies as standing waves.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uStrings", "TYPE": "float", "DEFAULT": 10.0, "MIN": 4.0, "MAX": 16.0 }, { "NAME": "uHarmonics", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uAmplitude", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.01, "MAX": 0.16 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    vec2 tCircle = vec2(cos(t), sin(t));
    
    vec3 col = vec3(0.0);
    
    for (int i = 0; i < 16; i++) {
        if (float(i) >= uStrings) continue;
        float fi = float(i) / uStrings;
        float yOffset = mix(-0.6, 0.6, fi);
        
        float audioDrive = mix(shapeAudio(uAudioLow), mix(shapeAudio(uAudioMid), shapeAudio(uAudioHigh), fi), fi);
        float disp = sin(3.14159265 * uHarmonics * uv.x + tCircle.x * float(i)) * (uAmplitude + audioDrive * 0.1);
        
        float d = abs(uv.y - (yOffset + disp));
        float lineIntensity = smoothstep(0.015, 0.0, d);
        
        vec3 stringColor = 0.5 + 0.5 * cos(6.2831853 * (fi + vec3(0.0, 0.33, 0.67) + tCircle.y * 0.2));
        col += stringColor * lineIntensity * (1.0 + audioDrive * 2.0);
    }
    
    col = acesApprox(col);
    float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    alpha *= smoothstep(0.02, 0.08, lum);
    
    gl_FragColor = vec4(col, alpha);
}
