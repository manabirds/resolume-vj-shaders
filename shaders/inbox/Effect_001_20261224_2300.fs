/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    {
      "NAME": "inputImage",
      "TYPE": "image"
    },
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 1,
      "MIN": 0,
      "MAX": 3
    },
    {
      "NAME": "splitAmount",
      "TYPE": "float",
      "DEFAULT": 0.012,
      "MIN": 0,
      "MAX": 0.05
    },
    {
      "NAME": "kaleis",
      "TYPE": "float",
      "DEFAULT": 6,
      "MIN": 2,
      "MAX": 16
    },
    {
      "NAME": "zoomPulse",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": 0,
      "MAX": 2
    }
  ]
}*/
void main() {
    vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
    vec2 center = uv - 0.5;
    float r = length(center);
    float theta = atan(center.y, center.x);
    float segment = 6.2831853 / kaleis;
    theta = mod(theta, segment);
    theta = abs(theta - segment * 0.5);
    float t = mod(TIME * speed * 0.5, 8.0);
    float audioMod = pow(clamp(audioBass, 0.0, 1.0), 2.5) * zoomPulse;
    float scale = 1.0 - (r * 0.2 + audioMod * 0.1) * sin(t * 0.7853);
    vec2 p = vec2(cos(theta), sin(theta)) * r * scale;
    vec2 baseUV = 0.5 + p;
    float s = splitAmount * (1.0 + audioMod);
    vec4 col;
    col.r = IMG_NORM_PIXEL(inputImage, clamp(baseUV + vec2(s, 0.0), 0.0, 1.0)).r;
    col.g = IMG_NORM_PIXEL(inputImage, clamp(baseUV, 0.0, 1.0)).g;
    col.b = IMG_NORM_PIXEL(inputImage, clamp(baseUV - vec2(s, 0.0), 0.0, 1.0)).b;
    col.a = 1.0;
    gl_FragColor = col;
}
