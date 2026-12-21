/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Harmonic Standing Wave Strings Overlay",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uStrings", "TYPE": "float", "DEFAULT": 10.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "uHarmonics", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uAmplitude", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.01, "MAX": 0.16 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
#define PI 3.14159265359

float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopT = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    
    float kick = shapeAudio(uAudioLow);
    float mid = shapeAudio(uAudioMid);
    float high = shapeAudio(uAudioHigh);
    
    float xNorm = uv.x + 0.5;
    float fixedEnd = sin(clamp(xNorm, 0.0, 1.0) * PI);
    
    vec3 col = vec3(0.0);
    
    for (int i = 0; i < 16; i++) {
        if (float(i) < uStrings) {
            float normIdx = float(i) / (uStrings - 1.0);
            float baseY = (normIdx - 0.5) * 0.8;
            
            float audioWeight = mix(kick, mid, smoothstep(0.0, 0.5, normIdx));
            audioWeight = mix(audioWeight, high, smoothstep(0.5, 1.0, normIdx));
            
            float mode = 1.0 + floor(mod(float(i), uHarmonics));
            float wave = sin(PI * mode * xNorm) * sin(loopT * (1.0 + mode * 0.3) + float(i));
            wave *= uAmplitude * (1.0 + audioWeight * 1.5) * fixedEnd;
            
            float dY = abs(uv.y - (baseY + wave));
            float beam = 0.0015 / (dY + 0.001);
            float glow = 0.008 / (dY * dY * 60.0 + 0.015);
            
            vec3 sCol = mix(vec3(0.0, 0.9, 1.0), vec3(0.6, 0.1, 1.0), normIdx);
            col += sCol * glow + vec3(1.0) * beam * 0.4;
        }
    }
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
