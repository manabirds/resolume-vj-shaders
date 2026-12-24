/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Volumetric laser scan beams overlay",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uBeamCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 1.0, "MAX": 16.0 },
    { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uSharpness", "TYPE": "float", "DEFAULT": 18.0, "MIN": 4.0, "MAX": 40.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
mat2 rot2D(float a) {
    float c = cos(a), s = sin(a);
    return mat2(c, -s, s, c);
}

vec3 acesTonemap(vec3 x) {
    float a = 2.51, b = 0.03, c = 2.43, d = 0.59, e = 0.14;
    return clamp((x * (a * x + b)) / (x * (c * x + d) + e), 0.0, 1.0);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopT = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float kick = pow(clamp(uAudioLow + audioBass, 0.0, 1.0), 2.5);
    
    vec3 accumCol = vec3(0.0);
    const int MAX_BEAMS = 16;
    int count = int(clamp(uBeamCount, 1.0, 16.0));
    
    for (int i = 0; i < MAX_BEAMS; i++) {
        if (i >= count) continue;
        float fi = float(i);
        float angle = sin(loopT + fi * 0.8) * uSpread;
        vec2 p = rot2D(angle) * uv;
        
        float beamOffset = (fi / float(MAX_BEAMS) - 0.5) * 0.8;
        float dist = abs(p.x - beamOffset);
        
        float core = exp(-dist * uSharpness * 4.0) * (1.5 + kick * 2.0);
        float halo = exp(-dist * (uSharpness * 0.5)) * 0.3;
        
        float vFade = exp(-abs(p.y) * 1.5);
        
        vec3 beamCol = mix(vec3(0.0, 0.9, 1.0), vec3(0.05, 1.0, 0.4), sin(fi + loopT) * 0.5 + 0.5);
        accumCol += beamCol * (core + halo) * vFade;
    }
    
    accumCol = acesTonemap(accumCol);
    accumCol *= smoothstep(0.04, 0.18, length(uv));
    
    float luma = max(accumCol.r, max(accumCol.g, accumCol.b));
    accumCol *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(accumCol.r, max(accumCol.g, accumCol.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(accumCol, alpha);
}
