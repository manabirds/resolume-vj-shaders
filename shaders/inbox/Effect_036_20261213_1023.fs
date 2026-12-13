/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "inputImage", "TYPE": "image" },
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "kaleidoSegments", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 16.0 },
    { "NAME": "chromaSplit", "TYPE": "float", "DEFAULT": 0.035, "MIN": 0.0, "MAX": 0.1 },
    { "NAME": "radialWarp", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "glitchIntensity", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
    vec2 texCoord = gl_FragCoord.xy / RENDERSIZE.xy;
    vec2 centered = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopProgress = mod(TIME * speed, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.5 + audioBass);

    float r = length(centered);
    float a = atan(centered.y, centered.x);

    float seg = 6.2831853 / kaleidoSegments;
    a = mod(a, seg) - 0.5 * seg;
    a = abs(a);

    float twist = sin(r * 4.0 - t) * radialWarp * (1.0 + beat * 0.5);
    vec2 warpedCenter = vec2(cos(a + twist), sin(a + twist)) * r;

    float glitchLine = floor(gl_FragCoord.y / 16.0);
    float gNoise = sin(glitchLine * 4.1 + t * 5.0) * cos(glitchLine * 1.9);
    float gOffset = step(0.8 - glitchIntensity * 0.3, abs(gNoise)) * gNoise * glitchIntensity * 0.08;

    vec2 uv = warpedCenter * (min(RENDERSIZE.x, RENDERSIZE.y) / RENDERSIZE.xy) + 0.5;
    uv.x += gOffset;

    vec2 splitVec = normalize(centered + vec2(0.001)) * chromaSplit * (1.0 + audioHigh * 1.5);
    vec4 colR = IMG_NORM_PIXEL(inputImage, clamp(uv + splitVec, 0.0, 1.0));
    vec4 colG = IMG_NORM_PIXEL(inputImage, clamp(uv, 0.0, 1.0));
    vec4 colB = IMG_NORM_PIXEL(inputImage, clamp(uv - splitVec, 0.0, 1.0));

    vec3 col = vec3(colR.r, colG.g, colB.b);
    if (hueShift > 0.01) {
        vec3 tint = 0.5 + 0.5 * cos(hueShift * 6.2831853 + vec3(0.0, 2.0, 4.0));
        col = mix(col, col * tint * 1.6, 0.65);
    }

    col = clamp(col / (1.0 + col * 0.15), 0.0, 1.0);
    gl_FragColor = vec4(col, 1.0);
}
