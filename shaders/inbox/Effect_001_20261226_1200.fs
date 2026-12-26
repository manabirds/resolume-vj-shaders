/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Resolume FF_EFFECT video filter shader processes live input feeds with bold RGB chromatic aberration splits, multi-fold kaleidoscopes, and musical club VJ distortions.",
  "INPUTS": [
    {
      "NAME": "inputImage",
      "TYPE": "image"
    },
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0,
      "MAX": 3
    },
    {
      "NAME": "scale",
      "TYPE": "float",
      "DEFAULT": 4,
      "MIN": 1,
      "MAX": 10
    },
    {
      "NAME": "glitchAmount",
      "TYPE": "float",
      "DEFAULT": 0.3,
      "MIN": 0,
      "MAX": 1
    }
  ]
}*/
void main() {
    vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
    vec2 cUv = uv - 0.5;
    float t = mod(TIME * speed, 8.0);
    float angle = 3.14159265 * (floor(mod(t, 4.0)) * 0.5);
    float s = sin(angle), c = cos(angle);
    mat2 rot = mat2(c, -s, s, c);
    cUv = rot * cUv;
    cUv = abs(cUv) - 0.1;
    cUv = rot * cUv;
    vec2 sampleUv = cUv + 0.5;
    float split = glitchAmount * (0.02 + 0.05 * audioBass * sin(t * 10.0));
    vec4 col;
    col.r = IMG_NORM_PIXEL(inputImage, clamp(sampleUv + vec2(split, 0.0), 0.0, 1.0)).r;
    col.g = IMG_NORM_PIXEL(inputImage, clamp(sampleUv, 0.0, 1.0)).g;
    col.b = IMG_NORM_PIXEL(inputImage, clamp(sampleUv - vec2(split, 0.0), 0.0, 1.0)).b;
    col.a = 1.0;
    gl_FragColor = col;
}
