/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Razor-sharp laser beams fire diagonally from symmetrical corner and side emitters across pitch-black darkness, sparking bright additive hotspots wherever crossing rays intersect.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "uSweepAmp", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.1, "MAX": 0.9 },
    { "NAME": "uBeamWidth", "TYPE": "float", "DEFAULT": 0.005, "MIN": 0.001, "MAX": 0.02 },
    { "NAME": "uEmitterSpread", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.2, "MAX": 1.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

float distLine(vec2 p, vec2 a, vec2 b) {
    vec2 pa = p - a, ba = b - a;
    float h = clamp(dot(pa, ba) / dot(ba, ba), 0.0, 1.0);
    return length(pa - ba * h);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv /= max(uScale, 0.1);
    vec2 sUv = vec2(abs(uv.x), uv.y);
    
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float bass = shapeAudio(uAudioLow) + shapeAudio(audioBass) * 0.8;
    
    vec3 col = vec3(0.0);
    const int NUM_BEAMS = 6;
    for (int i = 0; i < NUM_BEAMS; i++) {
        float fi = float(i);
        vec2 emitter = vec2(uEmitterSpread, -0.55 + fi * 0.22);
        float targetY = sin(t * 1.5 + fi * 1.047) * uSweepAmp;
        float targetX = -0.1 + cos(t * 1.2 + fi * 0.8) * 0.2;
        vec2 target = vec2(targetX, targetY);
        
        float d = distLine(sUv, emitter, target);
        float fw = max(fwidth(d), 1e-4);
        float core = smoothstep(uBeamWidth + fw, uBeamWidth - fw, d) * (1.5 + bass * 2.0);
        float glow = exp(-d * 60.0) * 0.6;
        
        vec3 beamColor = mix(vec3(0.0, 0.8, 1.0), vec3(1.0, 0.1, 0.7), float(i) / float(NUM_BEAMS));
        col += (core * vec3(1.0) + glow * beamColor) * uGlow;
    }
    
    col = col / (1.0 + col);
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
