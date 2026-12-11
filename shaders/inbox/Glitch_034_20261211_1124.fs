/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Dynamic Cyber RGB-Split & Neon Data-Stream Glitch",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "glitchIntensity", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.1, "MAX": 1.5 },
    { "NAME": "streamDensity", "TYPE": "float", "DEFAULT": 24.0, "MIN": 8.0, "MAX": 48.0 },
    { "NAME": "chromaShift", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.005, "MAX": 0.15 },
    { "NAME": "scanlines", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "neonColor", "TYPE": "color", "DEFAULT": [0.1, 1.0, 0.7, 1.0] },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float hash12(vec2 p) {
    return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
    vec2 loopCirc = vec2(cos(t), sin(t));
    float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

    // Horizontal slice displacement
    float sliceY = floor(uv.y * 14.0);
    float sliceRand = hash12(vec2(sliceY, floor(loopCirc.x * 8.0)));
    float sliceTrigger = step(0.72, sliceRand) * glitchIntensity * (0.1 + beat * 0.15);
    float xOffset = sin(sliceRand * 6.2831853 + loopCirc.y * 4.0) * sliceTrigger;
    vec2 gUV = uv + vec2(xOffset, 0.0);

    // Digital Vertical Data streams
    vec2 grid = vec2(floor(gUV.x * streamDensity), floor(gUV.y * streamDensity * 0.5));
    float streamSpeed = hash12(vec2(grid.x, 13.0)) * 3.0 + 1.0;
    float charSeed = hash12(grid + floor(vec2(0.0, (t / 6.2831853) * 8.0 * streamSpeed)));
    float streamTrail = fract(gUV.y * 3.0 + (t / 6.2831853) * 8.0 * streamSpeed * 0.25 + hash12(vec2(grid.x, 7.0)));
    float charLight = step(0.4, charSeed) * pow(streamTrail, 4.0) * 1.8;

    // RGB Chromatic Shift calculation
    float cShift = chromaShift * (1.0 + beat * 2.0);
    float rStream = step(0.35, hash12(grid + vec2(cShift * 10.0, 0.0))) * charLight;
    float gStream = charLight;
    float bStream = step(0.35, hash12(grid - vec2(cShift * 10.0, 0.0))) * charLight;

    // Crosshair blocks & scanline grid
    float cross = (abs(gUV.x) < 0.002 || abs(gUV.y) < 0.002) ? 0.7 : 0.0;
    float sl = sin(gl_FragCoord.y * 1.5) * scanlines;

    vec3 baseCol = neonColor.rgb;
    if (hueShift > 0.001) {
        baseCol = fract(baseCol + hueShift);
    }

    vec3 col = vec3(rStream, gStream, bStream) * baseCol;
    col += vec3(cross) * mix(baseCol, vec3(1.0), 0.5);
    col -= sl * col * 0.5;

    col = clamp(col, 0.0, 1.2);
    col = col / (1.0 + col * 0.3);

    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.4, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
