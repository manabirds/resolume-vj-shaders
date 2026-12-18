/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "inputImage", "TYPE": "image" },
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "segments", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "chromaSplit", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.0, "MAX": 0.1 },
    { "NAME": "zoomPinch", "TYPE": "float", "DEFAULT": 0.3, "MIN": -0.5, "MAX": 0.8 },
    { "NAME": "glitchSlice", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float hash1(float n) { return fract(sin(n) * 43758.5453123); }

void main() {
    vec2 normUV = gl_FragCoord.xy / RENDERSIZE.xy;
    vec2 p = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * 0.78539816;

    float r = length(p);
    float a = atan(p.y, p.x);
    float sector = 6.2831853 / segments;
    a = mod(a + t * 0.25, sector);
    if (a > 0.5 * sector) a = sector - a;
    vec2 kp = vec2(cos(a), sin(a)) * r;

    float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0);
    float pinch = 1.0 + zoomPinch * (1.0 - r * 1.5) + beat * audioBass * 0.4;
    kp *= pinch;

    float sliceId = floor(normUV.y * 24.0);
    float sHash = hash1(sliceId + floor(mod(TIME * 6.0, 16.0)));
    float sliceOffset = (sHash > 0.7) ? (sHash - 0.7) * glitchSlice * 0.15 : 0.0;

    vec2 sampleUV = kp + 0.5;
    sampleUV.x += sliceOffset;
    sampleUV = fract(sampleUV);

    vec2 split = vec2(chromaSplit * (1.0 + audioHigh * 2.0), 0.0);
    float red = IMG_NORM_PIXEL(inputImage, clamp(sampleUV + split, 0.0, 1.0)).r;
    float green = IMG_NORM_PIXEL(inputImage, clamp(sampleUV, 0.0, 1.0)).g;
    float blue = IMG_NORM_PIXEL(inputImage, clamp(sampleUV - split, 0.0, 1.0)).b;

    gl_FragColor = vec4(red, green, blue, 1.0);
}
