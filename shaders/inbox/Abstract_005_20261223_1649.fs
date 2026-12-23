/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "Vibrant, high-saturation neon plasma vortex and fluid aurora waves with strong movement and rich color contrast.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.6,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 2.5,
      "MIN": 0.5,
      "MAX": 6.0
    },
    {
      "NAME": "uComplexity",
      "TYPE": "float",
      "DEFAULT": 4.0,
      "MIN": 1.0,
      "MAX": 8.0
    },
    {
      "NAME": "uAudioBass",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= uScale;
  float t = mod(TIME * uSpeed, 8.0) * 0.785398;
  vec2 tCircle = vec2(cos(t), sin(t));

  float audioMod = pow(clamp(uAudioBass, 0.0, 1.0), 2.5);
  
  vec2 p = uv;
  for (float i = 1.0; i < 4.0; i++) {
    p += vec2(sin(p.y * i + tCircle.x), cos(p.x * i + tCircle.y)) / i;
  }

  float pattern = sin(p.x * uComplexity + t) + cos(p.y * uComplexity - t);
  pattern += audioMod * 1.5;

  vec3 col = vec3(0.0);
  col.r = sin(pattern + 0.0) * 0.5 + 0.5;
  col.g = sin(pattern + 2.094) * 0.5 + 0.5;
  col.b = sin(pattern + 4.188) * 0.5 + 0.5;

  col *= (1.0 + audioMod);
  col = col / (col + vec3(1.0));

  gl_FragColor = vec4(col, 1.0);
}
