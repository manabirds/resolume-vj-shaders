/*{
  "ISFVSN": "2.0",
  "TYPE": "IMAGE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "sliceFrequency", "TYPE": "float", "DEFAULT": 18.0, "MIN": 4.0, "MAX": 40.0 },
    { "NAME": "splitIntensity", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.0, "MAX": 0.15 },
    { "NAME": "streamDensity", "TYPE": "float", "DEFAULT": 30.0, "MIN": 10.0, "MAX": 60.0 },
    { "NAME": "neonColorA", "TYPE": "color", "DEFAULT": [0.0, 1.0, 0.7, 1.0] },
    { "NAME": "neonColorB", "TYPE": "color", "DEFAULT": [1.0, 0.0, 0.5, 1.0] },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": -1.0, "MAX": 1.0 }
  ]
}*/
float hash11(float p) {
    p = fract(p * 0.1031);
    p *= p + 33.33;
    return fract(2.0 * p * p);
}

float dataBlock(vec2 p, float seed) {
    vec2 grid = floor(p);
    return step(0.65, hash11(grid.x * 127.1 + grid.y * 311.7 + seed));
}

void main() {
    vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
    float t = mod(TIME * speed, 8.0);
    
    // Stepped slice displacement synced to phase & beat
    float sliceY = floor(uv.y * sliceFrequency);
    float sliceNoise = hash11(sliceY + floor(t * 8.0));
    float sliceShift = (step(0.7, sliceNoise) * (hash11(sliceY * 3.7) - 0.5)) * splitIntensity * (1.0 + 0.8 * audioBass);
    
    vec2 streamUV = vec2(uv.x * streamDensity, uv.y * 6.0 + t * 4.0);
    
    vec3 col = vec3(0.0);
    float split = sliceShift + (0.015 * sin(uv.y * 20.0 + t * 6.2831853));
    
    // RGB Displacement
    float rD = dataBlock(vec2(streamUV.x + split * 20.0, streamUV.y), 1.0);
    float gD = dataBlock(streamUV, 2.0);
    float bD = dataBlock(vec2(streamUV.x - split * 20.0, streamUV.y), 3.0);
    
    col.r = rD * neonColorB.r;
    col.g = gD * neonColorA.g;
    col.b = bD * neonColorA.b + rD * neonColorB.b;
    
    // Scanlines
    float scan = sin(gl_FragCoord.y * 1.5) * 0.15;
    col -= vec3(scan);
    
    gl_FragColor = vec4(clamp(col * (0.8 + 0.5 * audioHigh), 0.0, 1.0), 1.0);
}
