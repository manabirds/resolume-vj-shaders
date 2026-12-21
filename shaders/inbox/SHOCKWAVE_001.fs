/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Concentric Blast Shockwave with Chromatic Dispersion",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uWaves", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 4.0 },
    { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.02, "MIN": 0.0, "MAX": 0.08 },
    { "NAME": "uJaggedness", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.0, "MAX": 0.18 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    
    float loopT = mod(TIME * uSpeed, 8.0) / 8.0;
    float kick = shapeAudio(uAudioLow);
    
    float jagged = abs(sin(a * 16.0 + loopT * 6.2831853)) * uJaggedness;
    jagged += abs(cos(a * 32.0 - loopT * 12.56637)) * (uJaggedness * 0.5);
    
    vec3 col = vec3(0.0);
    
    for (int i = 0; i < 4; i++) {
        if (float(i) < uWaves) {
            float phaseOffset = float(i) / uWaves;
            float progress = fract(loopT + phaseOffset);
            float waveR = progress * 1.1 + kick * 0.15;
            float life = 1.0 - smoothstep(0.6, 1.1, waveR);
            
            float dr = r - (waveR + jagged);
            
            float dR = abs(dr + uDispersion);
            float dG = abs(dr);
            float dB = abs(dr - uDispersion);
            
            float cR = exp(-dR * 35.0) * life;
            float cG = exp(-dG * 35.0) * life;
            float cB = exp(-dB * 35.0) * life;
            
            col += vec3(cR * 1.2, cG * 0.9, cB * 1.4) * (1.0 + kick * 1.5);
        }
    }
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
