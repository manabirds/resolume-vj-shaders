/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Procedural digital data rain stream [Layer3 / Blend: Add or Screen]",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uColumns", "TYPE": "float", "DEFAULT": 48.0, "MIN": 16.0, "MAX": 96.0 },
    { "NAME": "uTailLength", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.1, "MAX": 0.8 },
    { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.1, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

float hash11(float p) {
    return fract(sin(p * 78.233) * 43758.5453123);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    
    float colID = floor(uv.x * uColumns);
    float colFrac = fract(uv.x * uColumns) - 0.5;
    
    float rndSpeed = mix(0.6, 1.4, hash11(colID * 13.1));
    float rndPhase = hash11(colID * 47.7) * 8.0;
    float isColActive = step(1.0 - uDensity, hash11(colID * 89.3));
    
    float loopProgress = mod(TIME * uSpeed * rndSpeed + rndPhase, 8.0) / 8.0;
    float fallY = 1.2 - loopProgress * 2.4;
    
    float distHead = fallY - uv.y;
    float headMask = smoothstep(0.04, 0.0, abs(distHead)) * step(0.0, distHead);
    float tailMask = smoothstep(uTailLength, 0.0, distHead) * step(0.0, distHead);
    
    // Discretize into pixel glyph blocks
    float row = floor(uv.y * 36.0);
    float dotPattern = step(0.2, fract(uv.y * 36.0)) * (1.0 - smoothstep(0.35, 0.45, abs(colFrac)));
    float glyphSeed = hash11(row * 17.3 + colID * 101.9);
    float flicker = mix(0.4, 1.0, glyphSeed);
    
    float flash = shapeAudio(uAudioHigh) * 1.5;
    
    vec3 colCyan = vec3(0.0, 0.9, 0.8);
    vec3 colEmerald = vec3(0.05, 0.8, 0.35);
    vec3 colWhite = vec3(1.0, 1.0, 1.0);
    
    vec3 col = colEmerald * tailMask * dotPattern * flicker;
    col = mix(col, colCyan, tailMask * 0.7);
    col += colWhite * headMask * dotPattern * (2.2 + flash);
    col *= isColActive;
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
