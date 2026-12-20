/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Expanding Concentric Blast Shockwave [Layer3 / Blend: Add or Screen]",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uWaves", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 4.0 },
    { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.02, "MIN": 0.0, "MAX": 0.08 },
    { "NAME": "uJaggedness", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.0, "MAX": 0.18 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float hash(float n) {
    return fract(sin(n) * 43758.5453123);
}

float noise(float x) {
    float i = floor(x);
    float f = fract(x);
    return mix(hash(i), hash(i + 1.0), f * f * (3.0 - 2.0 * f));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float bass = pow(clamp(uAudioLow + audioBass, 0.0, 1.0), 2.5);
    
    float ang = atan(uv.y, uv.x);
    float r = length(uv);
    float jag = abs(noise(ang * 8.0 + t * 2.0) - 0.5) * 2.0 * uJaggedness;
    
    vec3 col = vec3(0.0);
    
    for (int i = 0; i < 4; i++) {
        if (float(i) < uWaves) {
            float phase = fract(t * 0.5 + float(i) * 0.25);
            float waveR = phase * 0.9 + bass * 0.15;
            float falloff = 1.0 - phase;
            
            float dR = abs(r - (waveR + jag)) - uDispersion;
            float dG = abs(r - (waveR + jag));
            float dB = abs(r - (waveR + jag)) + uDispersion;
            
            float cR = smoothstep(0.04, 0.002, abs(dR)) * falloff;
            float cG = smoothstep(0.04, 0.002, abs(dG)) * falloff;
            float cB = smoothstep(0.04, 0.002, abs(dB)) * falloff;
            
            col += vec3(cR, cG * 0.8 + cB * 0.2, cB) * 1.5;
        }
    }
    
    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
    
    gl_FragColor = vec4(col, alpha);
}
