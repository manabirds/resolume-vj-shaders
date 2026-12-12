/*{
  "ISFVSN": "2.0",
  "TYPE": "filter",
  "DESCRIPTION": "Glitch Kaleido & RGB Chromatic Split",
  "INPUTS": [
    { "NAME": "inputImage", "TYPE": "image" },
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "kaleidoFolds", "TYPE": "float", "DEFAULT": 6.0, "MIN": 1.0, "MAX": 12.0 },
    { "NAME": "chromaSplit", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.0, "MAX": 0.15 },
    { "NAME": "scanJitter", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "zoomPulse", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 1.5 }
  ]
}*/
void main() {
    vec2 texUV = gl_FragCoord.xy / RENDERSIZE.xy;
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
    float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass) * zoomPulse;

    if (kaleidoFolds > 1.5) {
        float a = atan(uv.y, uv.x);
        float r = length(uv);
        float seg = 6.2831853 / floor(kaleidoFolds);
        a = abs(mod(a + seg * 0.5, seg) - seg * 0.5);
        uv = vec2(cos(a), sin(a)) * r;
    }

    float scanY = floor(texUV.y * 30.0);
    float jitter = sin(scanY * 117.3 + t * 4.0) * step(0.7, sin(scanY * 42.1 + t * 3.0)) * scanJitter * 0.03;

    vec2 center = vec2(0.5, 0.5);
    vec2 normUV = (uv * (1.0 - beat * 0.25)) + center;
    normUV.x += jitter;

    float split = chromaSplit * (1.0 + beat * 1.5);
    vec2 splitDir = normalize(uv + vec2(0.001));

    vec2 uvR = clamp(normUV + splitDir * split, 0.0, 1.0);
    vec2 uvG = clamp(normUV, 0.0, 1.0);
    vec2 uvB = clamp(normUV - splitDir * split, 0.0, 1.0);

    float r = IMG_NORM_PIXEL(inputImage, uvR).r;
    float g = IMG_NORM_PIXEL(inputImage, uvG).g;
    float b = IMG_NORM_PIXEL(inputImage, uvB).b;

    float scan = sin(gl_FragCoord.y * 1.5 + TIME * 80.0) * 0.08;
    vec3 col = vec3(r, g, b) + scan;

    gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
