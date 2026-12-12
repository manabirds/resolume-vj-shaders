/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "DESCRIPTION": "Dynamic RGB Glitch & Neon Data Stream",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "splitWidth", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.0, "MAX": 0.2 },
    { "NAME": "streamDensity", "TYPE": "float", "DEFAULT": 24.0, "MIN": 5.0, "MAX": 60.0 },
    { "NAME": "sliceJitter", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "pulse", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.5 }
  ]
}*/
float hash11(float p) {
    p = fract(p * 0.1031);
    p *= p + 33.33;
    p *= p + p;
    return fract(p);
}

float dataBlock(vec2 uv, float t) {
    vec2 grid = floor(uv * vec2(streamDensity, streamDensity * 0.5));
    float h = hash11(grid.x * 127.1 + grid.y * 311.7 + floor(t * 12.0));
    float shape = step(0.65, h);
    float bar = smoothstep(0.05, 0.0, abs(fract(uv.y * 8.0) - 0.5));
    return max(shape, bar * 0.5);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
    float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 5.0) * (0.4 + 0.6 * audioBass) * pulse;

    float sliceY = floor(uv.y * 14.0);
    float sliceRand = sin(sliceY * 45.12 + t * 4.0);
    float sliceDisp = step(0.65, fract(sliceRand * 13.7)) * sin(sliceRand * 6.28) * sliceJitter * (0.05 + beat * 0.08);
    vec2 p = uv + vec2(sliceDisp, 0.0);

    float shift = splitWidth * (1.0 + beat * 1.5) * (0.5 + 0.5 * sin(t * 2.0));
    float rSig = dataBlock(p + vec2(shift, 0.0) + vec2(t * 0.2, 0.0), t);
    float gSig = dataBlock(p + vec2(0.0, sin(t + p.y * 10.0) * 0.02), t);
    float bSig = dataBlock(p - vec2(shift, 0.0) - vec2(t * 0.15, 0.0), t);

    vec3 col = vec3(rSig * 1.1, gSig * 0.95, bSig * 1.3);

    float scanline = sin((gl_FragCoord.y + TIME * 120.0) * 0.8) * 0.5 + 0.5;
    col *= (0.75 + 0.25 * scanline);

    float rad = length(uv);
    float centerFade = smoothstep(0.85, 0.25, rad);
    col *= centerFade * glowIntensity;

    float h = hueShift * 6.2831853;
    mat3 hueMat = mat3(
        0.299 + 0.701*cos(h) + 0.168*sin(h), 0.587 - 0.587*cos(h) + 0.330*sin(h), 0.114 - 0.114*cos(h) - 0.497*sin(h),
        0.299 - 0.299*cos(h) - 0.328*sin(h), 0.587 + 0.413*cos(h) + 0.035*sin(h), 0.114 - 0.114*cos(h) + 0.288*sin(h),
        0.299 - 0.300*cos(h) + 1.250*sin(h), 0.587 - 0.588*cos(h) - 1.050*sin(h), 0.114 + 0.886*cos(h) - 0.203*sin(h)
    );
    col = clamp(hueMat * col, 0.0, 1.0);

    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
