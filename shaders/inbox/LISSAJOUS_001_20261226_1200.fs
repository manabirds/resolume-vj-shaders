/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Interweaving luminous Lissajous parametric curves trace complex harmonic orbits with multi-phase afterglow trails against absolute blackness. [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.7,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uFreqA",
      "TYPE": "float",
      "DEFAULT": 3.0,
      "MIN": 1.0,
      "MAX": 7.0
    },
    {
      "NAME": "uFreqB",
      "TYPE": "float",
      "DEFAULT": 4.0,
      "MIN": 1.0,
      "MAX": 8.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 0.008,
      "MIN": 0.002,
      "MAX": 0.025
    },
    {
      "NAME": "uAudioMid",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uAlphaMode",
      "TYPE": "bool",
      "DEFAULT": true
    }
  ]
}*/
float shapedFft(float rawFft, float timeVal, float freqHz) { float idleLfo = 0.22 + 0.14 * sin(timeVal * freqHz * 6.2831853); return clamp(max(rawFft, idleLfo), 0.0, 1.0); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0);
  float mid = shapedFft(uAudioMid, TIME, 3.5);

  vec3 col = vec3(0.0);
  const int SEGMENTS = 48;
  for (int i = 0; i < SEGMENTS; i++) {
    float ft = float(i) / float(SEGMENTS) * 6.283185 + t;
    float delta = 1.5707;
    vec2 pt = vec2(sin(uFreqA * ft + delta), sin(uFreqB * ft)) * 0.45;
    float dist = length(uv - pt);
    float intensity = uGlow / (dist * dist + 0.001);
    col += vec3(0.0, 0.9, 0.8) * intensity * (0.05 + 0.05 * pow(mid, 2.5));
  }

  float luma = dot(col, vec2(0.2126, 0.7152).xyx);
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
