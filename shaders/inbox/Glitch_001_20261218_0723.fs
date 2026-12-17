/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "sliceDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "rgbShift", "TYPE": "float", "DEFAULT": 0.05, "MIN": 0.0, "MAX": 0.2 },
    { "NAME": "gridBlock", "TYPE": "float", "DEFAULT": 16.0, "MIN": 4.0, "MAX": 40.0 },
    { "NAME": "pulse", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
float hash11(float p) {
    p = fract(p * 0.1031);
    p *= p + 33.33;
    return fract(2.0 * p * p);
}

float hash21(vec2 p) {
    vec3 p3  = fract(vec3(p.xyx) * 0.1031);
    p3 += dot(p3, p3.yzx + 33.33);
    return fract((p3.x + p3.y) * p3.z);
}

float scenePattern(vec2 p, float t) {
    vec2 grid = floor(p * gridBlock);
    float r = hash21(grid);
    float stream = step(0.6, sin(grid.y * 0.5 + t * 8.0 + r * 6.0));
    float lines = step(0.85, fract(p.y * 30.0 + t * 4.0));
    return mix(stream, lines, 0.4) * step(0.2, r);
}

void main() {
    vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
    float t = mod(TIME * speed, 8.0) * 0.78539816;

    float sliceBand = floor(uv.y * (18.0 * sliceDensity));
    float sliceR = hash11(sliceBand + floor(t * 8.0));
    float isGlitch = step(0.75, sliceR);
    float offset = (sliceR - 0.5) * rgbShift * isGlitch * (1.0 + audioHigh * 1.5);

    vec2 uvR = uv + vec2(offset, 0.0);
    vec2 uvG = uv;
    vec2 uvB = uv - vec2(offset, 0.0);

    float patR = scenePattern(uvR, t);
    float patG = scenePattern(uvG, t + 0.05);
    float patB = scenePattern(uvB, t - 0.05);

    vec3 col = vec3(patR, patG * 0.9 + 0.1 * patR, patB * 1.2);
    float scanline = sin(uv.y * RENDERSIZE.y * 0.5) * 0.15;
    col -= scanline;

    vec3 tint = 0.5 + 0.5 * cos(vec3(0.0, 2.0, 4.0) + hueShift * 6.28);
    col *= tint * (1.0 + pulse * (audioMed + audioBass));

    gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
