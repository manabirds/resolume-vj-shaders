/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "glitchIntensity",
      "TYPE": "float",
      "DEFAULT": 0.7,
      "MIN": 0.1,
      "MAX": 1.5
    },
    {
      "NAME": "hueShift",
      "TYPE": "float",
      "DEFAULT": 0.2,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "glowIntensity",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.1,
      "MAX": 1.5
    }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  vec2 tCircle = vec2(cos(t), sin(t));
  
  float slice = floor(uv.y * 20.0 + tCircle.x * 10.0);
  float shift = step(0.8, fract(sin(slice * 43.12 + tCircle.y) * 43758.5453)) * 0.1 * glitchIntensity;
  
  vec2 uvR = uv + vec2(shift + 0.02, 0.0);
  vec2 uvG = uv + vec2(-shift, 0.0);
  vec2 uvB = uv + vec2(0.0, shift);
  
  float streamR = step(0.7, fract(uvR.x * 10.0 + uvR.y * 4.0 + tCircle.x * 5.0));
  float streamG = step(0.7, fract(uvG.x * 10.0 + uvG.y * 4.0 + tCircle.y * 5.0));
  float streamB = step(0.7, fract(uvB.x * 10.0 + uvB.y * 4.0 + t * 2.0));
  
  vec3 col = vec3(streamR, streamG, streamB);
  col += vec3(0.0, 0.8, 1.0) * (1.0 - abs(uv.x)) * 0.3;
  col *= glowIntensity * (1.0 + audioBass);
  
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
