/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Symmetrical magnetic dipole field lines arch cleanly between twin separated poles as brisk luminous flux packets accelerate continuously along closed orbital loops.",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 2.0,
      "MIN": 0.5,
      "MAX": 5.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.0,
      "MAX": 1.5
    },
    {
      "NAME": "uPoleDist",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.2,
      "MAX": 1.5
    },
    {
      "NAME": "uFieldDensity",
      "TYPE": "float",
      "DEFAULT": 10.0,
      "MIN": 4.0,
      "MAX": 25.0
    },
    {
      "NAME": "uPulseRate",
      "TYPE": "float",
      "DEFAULT": 1.5,
      "MIN": 0.0,
      "MAX": 4.0
    },
    {
      "NAME": "uAudioLow",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uAudioMid",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uAudioHigh",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uAlphaMode",
      "TYPE": "bool",
      "DEFAULT": true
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
  uv *= uScale;

  float t = TIME * speed;
  float bass = pow(clamp(shapedFft(uAudioLow, TIME, 1.0), 0.0, 1.0), 2.5);

  vec2 p1 = vec2(-uPoleDist * 0.5, 0.0);
  vec2 p2 = vec2(uPoleDist * 0.5, 0.0);

  vec2 d1 = uv - p1;
  vec2 d2 = uv - p2;
  float r1 = max(dot(d1, d1), 1e-4);
  float r2 = max(dot(d2, d2), 1e-4);

  float psi = d1.y / r1 - d2.y / r2;
  float field = abs(sin(psi * uFieldDensity + t * uPulseRate));
  float edge = abs(dFdx(psi)) + abs(dFdy(psi));
  float line = smoothstep(0.2, 0.0, field / max(edge * uFieldDensity, 1e-4));

  vec3 col = vec3(0.1, 0.6, 1.0) * line * uGlow * (1.0 + bass);
  col += vec3(0.8, 0.2, 0.9) * line * 0.5;

  col = (1.0 - exp(-col * 1.3));
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  float alpha = uAlphaMode ? smoothstep(0.02, 0.08, luma) * 1.3 : 1.0;
  gl_FragColor = vec4(col, clamp(alpha, 0.0, 1.0));
}
