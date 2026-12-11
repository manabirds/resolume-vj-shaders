/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Dynamic VJ Filter with Kaleido, Liquid Warp, and Chromatic Glitch",
  "INPUTS": [
    { "NAME": "inputImage", "TYPE": "image" },
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "kaleidoSlices", "TYPE": "float", "DEFAULT": 6.0, "MIN": 1.0, "MAX": 12.0 },
    { "NAME": "rgbSplit", "TYPE": "float", "DEFAULT": 0.025, "MIN": 0.0, "MAX": 0.1 },
    { "NAME": "warpIntensity", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "glitchAmount", "TYPE": "float", "DEFAULT": 0.25, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 rgb2hsv(vec3 c) {
    vec4 K = vec4(0.0, -1.0 / 3.0, 2.0 / 3.0, -1.0);
    vec4 p = mix(vec4(c.bg, K.wz), vec4(c.gb, K.xy), step(c.b, c.g));
    vec4 q = mix(vec4(p.xyw, c.r), vec4(c.r, p.yzx), step(p.x, c.r));
    float d = q.x - min(q.w, q.y);
    float e = 1.0e-10;
    return vec3(abs(q.z + (q.w - q.y) / (6.0 * d + e)), d / (q.x + e), q.x);
}

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
    vec2 p = uv - 0.5;
    p.x *= RENDERSIZE.x / RENDERSIZE.y;

    float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
    vec2 loopCirc = vec2(cos(t), sin(t));
    float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

    if (kaleidoSlices > 1.5) {
        float r = length(p);
        float a = atan(p.y, p.x);
        float seg = 6.2831853 / floor(kaleidoSlices);
        a = mod(a, seg);
        a = abs(a - seg * 0.5);
        p = vec2(cos(a), sin(a)) * r;
    }

    vec2 warp = vec2(
        sin(p.y * 7.0 + loopCirc.x * 2.0 + beat * 2.0),
        cos(p.x * 7.0 + loopCirc.y * 2.0 + beat * 2.0)
    ) * (warpIntensity * 0.06 + beat * 0.03);

    float scanline = sin(gl_FragCoord.y * 0.35 + loopCirc.y * 10.0);
    float glitchStep = step(0.92, fract(sin(floor(gl_FragCoord.y * 0.08) * 451.2 + loopCirc.x * 4.0) * 832.1));
    float gOffset = glitchStep * glitchAmount * (0.04 + 0.06 * audioHigh) * scanline;

    vec2 finalUV = p;
    finalUV.x *= RENDERSIZE.y / RENDERSIZE.x;
    finalUV += 0.5 + warp + vec2(gOffset, 0.0);

    float split = rgbSplit * (1.0 + beat * 1.5);
    vec2 rUV = clamp(finalUV + vec2(split, 0.0), 0.0, 1.0);
    vec2 gUV = clamp(finalUV, 0.0, 1.0);
    vec2 bUV = clamp(finalUV - vec2(split, 0.0), 0.0, 1.0);

    float rCol = IMG_NORM_PIXEL(inputImage, rUV).r;
    float gCol = IMG_NORM_PIXEL(inputImage, gUV).g;
    float bCol = IMG_NORM_PIXEL(inputImage, bUV).b;
    vec3 col = vec3(rCol, gCol, bCol);

    if (hueShift > 0.001) {
        vec3 hsv = rgb2hsv(col);
        hsv.x = fract(hsv.x + hueShift);
        col = hsv2rgb(hsv);
    }

    gl_FragColor = vec4(col, 1.0);
}
