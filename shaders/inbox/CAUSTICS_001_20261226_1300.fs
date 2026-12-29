/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Interlaced networks of bright crystalline light webs refract into vivid spectral split edges as they shift across the plane.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.0,
      "MAX": 5.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 3.5,
      "MIN": 1.0,
      "MAX": 10.0
    },
    {
      "NAME": "uWarp",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uDispersion",
      "TYPE": "float",
      "DEFAULT": 0.03,
      "MIN": 0.0,
      "MAX": 0.15
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 1.4,
      "MIN": 0.5,
      "MAX": 3.0
    },
    {
      "NAME": "uAudioLow",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  float audioKick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);

  vec2 p = uv * uScale;
  for (int i = 0; i < 3; i++) {
    p += vec2(sin(p.y + t), cos(p.x - t)) * uWarp;
  }

  float dR = abs(sin(p.x + p.y + t + uDispersion));
  float dG = abs(sin(p.x + p.y + t));
  float dB = abs(sin(p.x + p.y + t - uDispersion));

  float cR = pow(1.0 / (dR + 0.05), uGlow);
  float cG = pow(1.0 / (dG + 0.05), uGlow);
  float cB = pow(1.0 / (dB + 0.05), uGlow);

  vec3 col = vec3(cR, cG, cB) * (0.4 + audioKick * 0.8);
  col = (1.0 - exp(-col * 1.3));

  gl_FragColor = vec4(col, 1.0);
}
