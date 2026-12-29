/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "Full-frame crepuscular light shafts pierce downward through swirling atmospheric smoke, brightening and fading as turbulent haze drifts across the beam path.",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.4,
      "MIN": 0.0,
      "MAX": 2.0
    },
    {
      "NAME": "uRayDensity",
      "TYPE": "float",
      "DEFAULT": 10.0,
      "MIN": 3.0,
      "MAX": 24.0
    },
    {
      "NAME": "uAngle",
      "TYPE": "float",
      "DEFAULT": -0.4,
      "MIN": -1.0,
      "MAX": 1.0
    },
    {
      "NAME": "uHaze",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.2,
      "MAX": 1.8
    },
    {
      "NAME": "uAudioLow",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "hueShift",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    }
  ]
}*/
float shapedFft(float rawFft, float timeVal, float freqHz) {
  float idleLfo = 0.22 + 0.14 * sin(timeVal * freqHz * 6.2831853);
  return clamp(max(rawFft, idleLfo), 0.0, 1.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = TIME * speed;
  float bassBoost = pow(clamp(shapedFft(audioLow, TIME, 1.0), 0.0, 1.0), 2.5);

  vec2 lightPos = vec2(uAngle * 1.5, 1.5);
  vec2 dir = uv - lightPos;
  float r = length(dir);
  float theta = atan(dir.y, dir.x);

  float rays = 0.5 + 0.5 * sin(theta * uRayDensity + t);
  float smoke = 0.5 + 0.5 * sin(uv.x * 4.0 + uv.y * 4.0 - t * 0.5);
  float intensity = rays * smoke * uHaze / (r + 0.2);
  intensity *= (1.0 + bassBoost * 1.5);

  vec3 col = vec3(0.05, 0.2, 0.5) * intensity;
  col += vec3(0.8, 0.6, 0.3) * intensity * 0.3;

  col = (1.0 - exp(-col * 1.3));
  gl_FragColor = vec4(col, 1.0);
}
