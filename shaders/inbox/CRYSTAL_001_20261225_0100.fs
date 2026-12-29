/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Full-frame immersive crystal refraction and prismatic diamond sparkles with audio reactivity.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": 0.0,
      "MAX": 2.5
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 4.0,
      "MIN": 1.5,
      "MAX": 10.0
    },
    {
      "NAME": "uDispersion",
      "TYPE": "float",
      "DEFAULT": 0.04,
      "MIN": 0.0,
      "MAX": 0.15
    },
    {
      "NAME": "uSparkle",
      "TYPE": "float",
      "DEFAULT": 1.4,
      "MIN": 0.3,
      "MAX": 3.0
    },
    {
      "NAME": "uAudioHigh",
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
  float audioHigh = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);

  vec2 p = uv * uScale;
  p += vec2(cos(t), sin(t)) * 0.2;

  float f = sin(p.x * 3.1415 + cos(p.y * 3.1415 + t)) * cos(p.y * 3.1415 - sin(p.x * 3.1415 - t));
  float sparkle = pow(abs(f), 8.0) * uSparkle * (1.0 + audioHigh * 4.0);

  vec3 col = vec3(0.0);
  col.r += sin(f * 6.28 + uDispersion) * 0.5 + 0.5;
  col.g += sin(f * 6.28) * 0.5 + 0.5;
  col.b += sin(f * 6.28 - uDispersion) * 0.5 + 0.5;
  col *= sparkle;
  col += vec3(0.1, 0.4, 0.8) * (1.0 - length(uv));

  col = (1.0 - exp(-col * 1.3));
  gl_FragColor = vec4(col, 1.0);
}
