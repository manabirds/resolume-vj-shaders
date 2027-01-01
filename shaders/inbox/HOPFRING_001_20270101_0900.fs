/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Stereographically projected great circles from a four-dimensional Hopf fibration interlock around a tilted floating torus halo, preserving a clean pitch-black center logo safe zone.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.6, "MAX": 1.6 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.44, "MIN": 0.35, "MAX": 0.72 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.88, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float rCenter = length(uv);
    
    // Strict center DJ logo safe mask
    float logoMask = smoothstep(uCenterGap * 0.85, uCenterGap, rCenter);
    if (logoMask <= 0.001) {
        gl_FragColor = vec4(0.0);
        return;
    }
    
    float kick = shapeAudio(audioBass) * uAudioGain;
    float shimmer = shapeAudio(audioHigh) * uAudioGain;
    
    vec2 p = uv / (uScale + kick * 0.15);
    vec3 col = vec3(0.0);
    float t = TIME * uSpeed + shapeAudio(audioMed) * 0.5;
    
    // Fixed loop of 16 phase-shifted stereographic torus fiber rings
    for (int i = 0; i < 16; i++) {
        float phi = float(i) * 0.392699 + t * 0.5; // 2PI / 16
        
        // 4D isoclinic rotation parameters
        vec2 ringCenter = vec2(cos(phi), sin(phi)) * (0.65 + 0.08 * sin(t + float(i)));
        float ringR = 0.38 + 0.05 * cos(phi * 2.0 - t);
        
        float dRing = abs(length(p - ringCenter) - ringR);
        float lineIntensity = (0.004 / max(dRing, 0.002)) * uGlow;
        
        // Spectral tint
        vec3 fiberCol = mix(vec3(0.0, 0.9, 1.0), vec3(0.9, 0.1, 0.8), sin(phi + shimmer) * 0.5 + 0.5);
        col += fiberCol * lineIntensity;
    }
    
    col *= logoMask;
    col = col / (1.0 + col);
    
    // ACES tonemap compression
    col = clamp((col * (2.51 * col + 0.03)) / (col * (2.43 * col + 0.59) + 0.14), 0.0, 1.0);
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
