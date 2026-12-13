/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "sliceFrequency", "TYPE": "float", "DEFAULT": 12.0, "MIN": 2.0, "MAX": 30.0 },
    { "NAME": "rgbSplitAmount", "TYPE": "float", "DEFAULT": 0.05, "MIN": 0.0, "MAX": 0.15 },
    { "NAME": "streamDensity", "TYPE": "float", "DEFAULT": 18.0, "MIN": 5.0, "MAX": 40.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float hash11(float p) {
    return fract(sin(p * 78.233) * 43758.5453);
}
float hash21(vec2 p) {
    return fract(sin(dot(p, vec2(12.9898, 78.233))) * 43758.5453);
}

float dataBlock(vec2 uv, float t) {
    vec2 grid = floor(uv * vec2(streamDensity * 0.5, streamDensity));
    float rnd = hash21(grid + floor(t * 8.0));
    float flow = fract(uv.y * 3.0 - t * 4.0 + hash11(grid.x) * 2.0);
    return step(0.65, rnd) * smoothstep(0.0, 0.4, flow) * smoothstep(1.0, 0.7, flow);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopProgress = mod(TIME * speed, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 8.0) * (0.5 + audioBass);

    float sliceY = floor(uv.y * sliceFrequency);
    float sliceNoise = sin(sliceY * 3.7 + t * 4.0) * cos(sliceY * 1.3 - t * 2.0);
    float glitchTrigger = step(0.75 - beat * 0.25, abs(sliceNoise));
    float shift = sliceNoise * rgbSplitAmount * glitchTrigger * (1.0 + audioMed);

    vec2 uvR = uv + vec2(shift * 1.5 + 0.008 * sin(t * 2.0), 0.0);
    vec2 uvG = uv + vec2(shift * 0.2, 0.0);
    vec2 uvB = uv - vec2(shift * 1.5 + 0.008 * cos(t * 2.0), 0.0);

    float waveR = sin(uvR.y * 15.0 + t * 3.0 + uvR.x * 4.0);
    float waveG = sin(uvG.y * 15.0 + t * 3.0 + uvG.x * 4.0);
    float waveB = sin(uvB.y * 15.0 + t * 3.0 + uvB.x * 4.0);

    float scanline = sin(uv.y * 240.0 + t * 16.0) * 0.15 + 0.85;

    float rCol = smoothstep(0.2, 0.9, waveR) * 0.9 + dataBlock(uvR, loopProgress) * 1.4;
    float gCol = smoothstep(0.2, 0.9, waveG) * 0.8 + dataBlock(uvG, loopProgress) * 1.2;
    float bCol = smoothstep(0.2, 0.9, waveB) * 1.0 + dataBlock(uvB, loopProgress) * 1.6;

    vec3 col = vec3(rCol, gCol, bCol) * scanline;
    vec3 tint = 0.5 + 0.5 * cos(hueShift * 6.2831853 + vec3(0.0, 2.0, 4.0));
    col *= tint * glowIntensity * (1.0 + beat * 0.35);

    col = clamp(col / (1.0 + col * 0.25), 0.0, 1.0);
    gl_FragColor = vec4(col, 1.0);
}
