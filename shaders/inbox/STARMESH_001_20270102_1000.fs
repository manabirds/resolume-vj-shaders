/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Intricate symmetrical star-polygon wireframe chords rotate cleanly around a guaranteed pitch-black central circular safe zone, framing logos with crisp geometric filigree.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.35, "MAX": 0.7 },
    { "NAME": "uVertices", "TYPE": "float", "DEFAULT": 12.0, "MIN": 8.0, "MAX": 16.0 },
    { "NAME": "uChordStep", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 7.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

float distSegment(vec2 p, vec2 a, vec2 b) {
    vec2 pa = p - a, ba = b - a;
    float h = clamp(dot(pa, ba) / dot(ba, ba), 0.0, 1.0);
    return length(pa - ba * h);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv /= max(uScale, 0.1);
    float r = length(uv);
    
    float bass = shapeAudio(uAudioLow) + shapeAudio(audioBass) * 0.8;
    float high = shapeAudio(uAudioHigh) + shapeAudio(audioHigh) * 0.8;
    
    float rot = mod(TIME * uSpeed * 0.25, 6.2831853);
    int N = int(clamp(uVertices, 8.0, 16.0));
    int stepK = int(clamp(uChordStep, 2.0, float(N / 2)));
    
    vec3 col = vec3(0.0);
    float outerR = 0.52 + 0.05 * bass;
    
    for (int i = 0; i < 16; i++) {
        if (i >= N) break;
        float angA = (float(i) / float(N)) * 6.2831853 + rot;
        float angB = (float(i + stepK) / float(N)) * 6.2831853 + rot;
        vec2 pA = vec2(cos(angA), sin(angA)) * outerR;
        vec2 pB = vec2(cos(angB), sin(angB)) * outerR;
        
        float d = distSegment(uv, pA, pB);
        float fw = max(fwidth(d), 1e-4);
        float lineIntensity = smoothstep(fw * 2.5, 0.0, d);
        float glowIntensity = exp(-d * 40.0) * 0.4;
        
        float tNorm = float(i) / float(N);
        vec3 chordCol = mix(vec3(0.1, 0.8, 1.0), vec3(0.85, 0.7, 1.0), tNorm);
        col += (lineIntensity + glowIntensity) * chordCol;
    }
    
    float safeMask = smoothstep(uCenterGap, uCenterGap + 0.03, r);
    float rim = smoothstep(0.01, 0.0, abs(r - uCenterGap)) * (1.0 + high * 2.0);
    col += vec3(0.2, 0.9, 1.0) * rim;
    col *= safeMask * uGlow;

    col = col / (1.0 + col);
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
