/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Extremely saturated neon liquid ribbons twist inward into a high-energy whirlpool of shifting ultraviolet and magenta hues.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 3.0,
      "MIN": 1.0,
      "MAX": 8.0
    },
    {
      "NAME": "uSwirl",
      "TYPE": "float",
      "DEFAULT": 2.0,
      "MIN": 0.0,
      "MAX": 5.0
    },
    {
      "NAME": "uIntensity",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0.5,
      "MAX": 2.5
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

  float r = length(uv);
  float a = atan(uv.y, uv.x);
  a += uSwirl * sin(r * 4.0 - t);
  
  vec2 p = vec2(cos(a), sin(a)) * r * uScale;
  p += vec2(sin(p.y + t), cos(p.x - t));

  vec3 col = 0.5 + 0.5 * cos(6.2831853 * (vec3(0.0, 0.33, 0.67) + p.x * 0.2 + t * 0.1 + vec3(0.0, 0.5, 1.0)));
  col *= (1.5 + audioKick * 1.5);
  col = (1.0 - exp(-col * 1.3));

  gl_FragColor = vec4(col * uIntensity, 1.0);
}
