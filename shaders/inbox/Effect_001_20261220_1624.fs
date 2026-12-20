/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Glitch Kaleidoscope Audio-Reactive Video Filter",
  "INPUTS": [
    { "NAME": "inputImage", "TYPE": "image" },
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "segments", "TYPE": "float", "DEFAULT": 6.0, "MIN": 1.0, "MAX": 12.0 },
    { "NAME": "chromaSplit", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.0, "MAX": 0.1 },
    { "NAME": "glitchIntensity", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "zoom", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.5, "MAX": 2.5 }
  ]
}*/
const float TWO_PI = 6.28318530718;

float hash11(float p) {
    return fract(sin(p * 78.233) * 43758.5453);
}

void main() {
    vec2 texCoord = gl_FragCoord.xy / RENDERSIZE.xy;
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopT = mod(TIME * speed, 8.0) * (TWO_PI / 8.0);

    float angle = atan(uv.y, uv.x) + loopT * 0.1;
    float r = length(uv) / zoom;
    float seg = TWO_PI / segments;
    angle = abs(mod(angle + seg * 0.5, seg) - seg * 0.5);
    vec2 kUv = vec2(cos(angle), sin(angle)) * r + 0.5;

    float lineIdx = floor(texCoord.y * 32.0);
    float stepTime = floor(TIME * 12.0 * speed);
    float gNoise = hash11(lineIdx + stepTime);
    float glitchShift = (gNoise > (1.0 - glitchIntensity * 0.4)) ? (hash11(lineIdx * 2.1) - 0.5) * 0.08 : 0.0;
    glitchShift *= (1.0 + 2.0 * audioBass);
    kUv.x += glitchShift;

    vec2 d = (kUv - 0.5) * chromaSplit * (1.0 + audioHigh * 2.0);
    float rCol = IMG_NORM_PIXEL(inputImage, clamp(kUv + d, 0.0, 1.0)).r;
    float gCol = IMG_NORM_PIXEL(inputImage, clamp(kUv, 0.0, 1.0)).g;
    float bCol = IMG_NORM_PIXEL(inputImage, clamp(kUv - d, 0.0, 1.0)).b;
    vec3 col = vec3(rCol, gCol, bCol);

    float scan = sin(texCoord.y * RENDERSIZE.y * 1.5) * 0.06;
    col -= scan;
    gl_FragColor = vec4(col, 1.0);
}
