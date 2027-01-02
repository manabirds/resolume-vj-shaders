/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Concentric polar oscilloscope rings ripple with band-split standing waves around a clean pitch-black center logo safe zone, framing central emblems with crisp orbital telemetry.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.35, "MAX": 0.7 },
    { "NAME": "uHarmonic", "TYPE": "float", "DEFAULT": 16.0, "MIN": 4.0, "MAX": 32.0 },
    { "NAME": "uWaveAmp", "TYPE": "float", "DEFAULT": 0.035, "MIN": 0.005, "MAX": 0.1 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv /= max(uScale, 0.1);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    float bass = shapeAudio(uAudioLow) + shapeAudio(audioBass) * 0.8;
    float med  = shapeAudio(uAudioMid) + shapeAudio(audioMed) * 0.8;
    float high = shapeAudio(uAudioHigh) + shapeAudio(audioHigh) * 0.8;
    
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    vec3 col = vec3(0.0);
    
    const int NUM_RINGS = 6;
    for (int i = 0; i < NUM_RINGS; i++) {
        float fi = float(i);
        float baseR = uCenterGap + fi * 0.065;
        float bandAmp = (i < 2) ? bass : ((i < 4) ? med : high);
        
        float harm = uHarmonic + fi * 2.0;
        float wave = sin(theta * harm + t * 2.0 + fi) * cos(theta * 3.0 - t);
        float targetR = baseR + wave * (uWaveAmp + bandAmp * 0.04);
        
        float d = abs(r - targetR);
        float fw = max(fwidth(d), 1e-4);
        float line = smoothstep(0.003 + fw, 0.003 - fw, d);
        float halo = exp(-d * 50.0) * 0.5;
        
        vec3 ringCol = mix(vec3(0.1, 0.85, 1.0), vec3(0.9, 0.2, 0.8), fi / float(NUM_RINGS));
        col += (vec3(1.0) * line + ringCol * halo) * (1.0 + bandAmp * 1.5);
    }
    
    float safeMask = smoothstep(uCenterGap - 0.01, uCenterGap + 0.02, r);
    col *= safeMask * uGlow;

    col = col / (1.0 + col);
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
