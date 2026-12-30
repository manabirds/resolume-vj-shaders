/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Delicate polar rose curves continuously morph through fractional harmonic ratios, weaving luminous lace petals outward around a deep hollow center against pitch-black negative space. [Layer3 / Blend: Add or Screen]",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uPetals", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "uLayers", "TYPE": "float", "DEFAULT": 4.0, "MIN": 2.0, "MAX": 5.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.008, "MIN": 0.002, "MAX": 0.025 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816339;
    float bass = shapeAudio(uAudioLow);
    
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    vec3 col = vec3(0.0);
    vec3 palette[4];
    palette[0] = vec3(0.0, 0.9, 1.0);  // Cyan
    palette[1] = vec3(1.0, 0.2, 0.8);  // Magenta
    palette[2] = vec3(1.0, 0.8, 0.3);  // Gold
    palette[3] = vec3(0.85, 0.9, 1.0); // White
    
    // 5-layer counter-rotating Rhodonea rose curves
    for (int i = 0; i < 5; i++) {
        if (float(i) >= uLayers) continue;
        float fi = float(i);
        float rotDir = (i % 2 == 0) ? 1.0 : -1.0;
        float rotTheta = theta + t * 0.35 * rotDir + fi * 0.2;
        
        // Fractional harmonic morphing k-factor
        float k = uPetals + 0.5 * sin(t * 0.5 + fi);
        float roseR = (0.28 + fi * 0.06 + bass * 0.04) * (abs(cos(k * rotTheta * 0.5)) + 0.35);
        
        float d = abs(r - roseR);
        float glow = uGlow / (d + 0.001);
        float line = smoothstep(max(fwidth(d) * 1.5, 0.001), 0.0, d);
        
        vec3 layerCol = palette[i % 4];
        col += layerCol * (glow * 0.6 + line * 1.2);
    }
    
    // Untouched interior darkness core
    col *= smoothstep(0.12, 0.28, r);
    
    // Tonemap and black floor cut
    col = col / (1.0 + col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
