/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Tensioned acoustic strings span wide pitch-black margins between crisp bridge pins, blossoming into shimmering multi-band standing-wave bellies anchored by stationary harmonic nodes.", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uStrings", "TYPE": "float", "DEFAULT": 10.0, "MIN": 4.0, "MAX": 16.0 }, { "NAME": "uHarmonics", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uAmplitude", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.01, "MAX": 0.16 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
    
    vec3 col = vec3(0.0);
    for(int i = 0; i < 16; i++) {
        if(float(i) >= uStrings) continue;
        float fi = float(i) - uStrings * 0.5;
        float yPos = fi * 0.05;
        
        float audioMod = mix(shapeAudio(uAudioLow), mix(shapeAudio(uAudioMid), shapeAudio(uAudioHigh), abs(fi)/(uStrings*0.5)), abs(fi)/(uStrings*0.5));
        float disp = sin(3.14159 * (uv.x + 0.5) * uHarmonics) * sin(t + float(i)) * uAmplitude * (1.0 + audioMod * 3.0);
        
        float d = abs(uv.y - yPos - disp);
        float line = smoothstep(0.006, 0.001, d);
        
        vec3 stringCol = mix(vec3(0.0, 0.8, 1.0), vec3(0.7, 0.2, 1.0), abs(fi)/(uStrings*0.5));
        col += stringCol * line * (1.0 + audioMod * 2.0);
    }
    
    col = acesApprox(col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
    alpha *= smoothstep(0.02, 0.08, luma);
    
    gl_FragColor = vec4(col, alpha);
}
