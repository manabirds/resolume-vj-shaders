/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uSplit", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.0, "MAX": 0.15 },
    { "NAME": "uGridDensity", "TYPE": "float", "DEFAULT": 40.0, "MIN": 10.0, "MAX": 100.0 },
    { "NAME": "uNoiseIntensity", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float hash11(float p) {
    p = fract(p * 0.1031);
    p *= p + 33.33;
    p *= p + p;
    return fract(p);
}

void main() {
    vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float audio = pow(clamp(uAudioHigh + audioHigh, 0.0, 1.0), 2.5);
    
    float sliceY = floor(uv.y * uGridDensity);
    float sliceNoise = hash11(sliceY + floor(t * 10.0));
    
    float shift = (sliceNoise - 0.5) * uSplit * (1.0 + audio * 2.0);
    if (sliceNoise < 0.7) shift = 0.0;
    
    vec2 uvR = uv + vec2(shift, 0.0);
    vec2 uvG = uv;
    vec2 uvB = uv - vec2(shift, 0.0);
    
    float patternR = sin(uvR.x * uGridDensity + t * 5.0) * cos(uvR.y * uGridDensity);
    float patternG = sin(uvG.x * uGridDensity + t * 5.0) * cos(uvG.y * uGridDensity);
    float patternB = sin(uvB.x * uGridDensity + t * 5.0) * cos(uvB.y * uGridDensity);
    
    vec3 col;
    col.r = smoothstep(0.1, 0.2, abs(patternR));
    col.g = smoothstep(0.1, 0.2, abs(patternG));
    col.b = smoothstep(0.1, 0.2, abs(patternB));
    
    vec3 neon = vec3(0.0, 1.0, 0.8);
    col = mix(col, neon, step(0.9, sliceNoise));
    
    gl_FragColor = vec4(col, 1.0);
}
