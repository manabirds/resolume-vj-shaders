/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "sliceFrequency", "TYPE": "float", "DEFAULT": 24.0, "MIN": 8.0, "MAX": 64.0 },
    { "NAME": "splitAmount", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.01, "MAX": 0.15 },
    { "NAME": "dataDensity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float hash11(float p) {
    p = fract(p * 0.1031);
    p *= p + 33.33;
    p *= p + p;
    return fract(p);
}

float dataBlock(vec2 p, float loopT) {
    vec2 grid = floor(p * vec2(40.0, 15.0));
    float h = hash11(grid.x * 12.9898 + grid.y * 78.233 + floor(loopT * 8.0));
    return step(0.65, h);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopT = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
    vec2 tCircle = vec2(cos(loopT), sin(loopT));
    float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);
    
    // Horizontal Glitch Slices
    float sliceId = floor(uv.y * sliceFrequency);
    float sliceNoise = sin(sliceId * 32.1 + tCircle.x * 4.0);
    float sliceOffset = step(0.6, abs(sliceNoise)) * sign(sliceNoise) * splitAmount * (1.0 + beat * 1.5);
    
    vec2 uvR = uv + vec2(sliceOffset, 0.0);
    vec2 uvG = uv;
    vec2 uvB = uv - vec2(sliceOffset * 0.8, 0.0);
    
    // Matrix Data Streams
    float streamR = dataBlock(uvR * dataDensity + vec2(0.0, tCircle.y * 2.0), loopT);
    float streamG = dataBlock(uvG * dataDensity + vec2(0.0, tCircle.y * 2.0 + 0.1), loopT);
    float streamB = dataBlock(uvB * dataDensity + vec2(0.0, tCircle.y * 2.0 + 0.2), loopT);
    
    // Scanlines
    float scanline = sin(uv.y * 300.0) * 0.15;
    
    vec3 col = vec3(streamR, streamG, streamB) * glowIntensity;
    col += vec3(0.0, 0.8, 1.0) * abs(sin(uv.x * 10.0 + loopT * 3.0)) * 0.3;
    col -= scanline;
    
    if (hueShift > 0.001) {
        float a = hueShift * 6.2831853;
        mat3 rot = mat3(0.299, 0.587, 0.114, 0.299, 0.587, 0.114, 0.299, 0.587, 0.114) +
                   mat3(0.701, -0.587, -0.114, -0.299, 0.413, -0.114, -0.300, -0.588, 0.886) * cos(a) +
                   mat3(-0.168, -0.330, 0.497, -0.328, 0.035, 0.292, 1.250, -1.050, -0.203) * sin(a);
        col = clamp(rot * col, 0.0, 2.0);
    }
    
    gl_FragColor = vec4(col, 1.0);
}
