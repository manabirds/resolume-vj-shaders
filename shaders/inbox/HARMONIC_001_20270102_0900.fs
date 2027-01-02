/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Tensioned vertical light chords anchored along upper and lower frame borders resonate in distinct three-band harmonic standing waves across expansive pitch-black space.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uStrings", "TYPE": "float", "DEFAULT": 10.0, "MIN": 4.0, "MAX": 16.0 }, { "NAME": "uHarmonics", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uAmplitude", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.01, "MAX": 0.16 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ]}*/
const float PI = 3.14159265;

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    
    float aLow = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float aMid = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    float aHigh = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
    
    vec3 col = vec3(0.0);
    
    for (int i = 0; i < 16; i++) {
        float fi = float(i);
        if (fi < uStrings) {
            float xNorm = (fi - uStrings * 0.5 + 0.5) / (uStrings * 0.5);
            float bandEnergy = (i < 5) ? aLow : ((i < 11) ? aMid : aHigh);
            
            float mode = uHarmonics + mod(fi, 3.0);
            float omega = t * (2.0 + fi * 0.2);
            float disp = sin(PI * mode * (uv.y * 1.2)) * sin(omega) * uAmplitude * (1.0 + bandEnergy * 3.0);
            
            float stringX = xNorm * 0.6 + disp;
            float dist = abs(uv.x - stringX);
            
            float intensity = smoothstep(0.008, 0.0, dist) * (0.6 + bandEnergy);
            vec3 stringCol = mix(vec3(0.0, 0.9, 1.0), vec3(0.6, 0.1, 1.0), fi / max(uStrings - 1.0, 1.0));
            stringCol += vec3(0.2, 0.5, 1.0) * step(0.95, abs(uv.y));
            
            col += stringCol * intensity;
        }
    }
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
