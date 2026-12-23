/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-speed discrete digital cascade rain [Layer3 / Blend: Add or Screen]",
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
    return fract(sin(p * 127.1) * 43758.5453123);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    
    float colID = floor(uv.x * uColumns);
    float colFrac = fract(uv.x * uColumns) - 0.5;
    
    float speedVar = mix(0.7, 1.3, hash11(colID * 23.4));
    float phaseVar = hash11(colID * 67.2) * 8.0;
    float activeCol = step(1.0 - uDensity, hash11(colID * 91.8));
    
    float loopProgress = mod(TIME * uSpeed * speedVar + phaseVar, 8.0) / 8.0;
    float headY = 1.3 - loopProgress * 2.6;
    
    float dHead = headY - uv.y;
    float head = smoothstep(0.035, 0.0, abs(dHead)) * step(0.0, dHead);
    float tail = exp(-max(dHead, 0.0) * (3.5 / uTailLength)) * step(0.0, dHead);
    
    float cellY = fract(uv.y * 40.0);
    float bar = step(0.25, cellY) * (1.0 - smoothstep(0.3, 0.45, abs(colFrac)));
    float seed = hash11(floor(uv.y * 40.0) * 31.7 + colID * 73.1);
    float flicker = mix(0.5, 1.0, seed);
    
    float highPulse = shapeAudio(uAudioHigh) * 1.8;
    
    vec3 colHead = vec3(1.0, 1.0, 1.0);
    vec3 colCyan = vec3(0.1, 0.9, 0.85);
    vec3 colTeal = vec3(0.0, 0.7, 0.45);
    
    vec3 col = colTeal * tail * bar * flicker;
    col = mix(col, colCyan, tail * 0.75);
    col += colHead * head * bar * (2.4 + highPulse);
    col *= activeCol;
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
