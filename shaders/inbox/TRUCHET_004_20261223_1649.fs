/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Glowing Truchet tile dual-arc circuits on a pure pitch-black background with traveling light pulses.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.0,
      "MAX": 4.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 8.0,
      "MIN": 2.0,
      "MAX": 24.0
    },
    {
      "NAME": "uLineWidth",
      "TYPE": "float",
      "DEFAULT": 0.06,
      "MIN": 0.01,
      "MAX": 0.18
    },
    {
      "NAME": "uMultiScale",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uAudioLow",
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
float hash21(vec2 p) {
  p = fract(p * vec2(123.34, 456.21));
  p += dot(p, p + 45.32);
  return fract(p.x * p.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= uScale;
  float t = mod(TIME * uSpeed, 8.0) * 0.785398;

  vec2 id = floor(uv);
  vec2 gv = fract(uv) - 0.5;
  
  float n = hash21(id);
  if (n < 0.5) gv.x *= -1.0;

  float d1 = abs(length(gv - 0.5) - 0.5);
  float d2 = abs(length(gv + 0.5) - 0.5);
  float arcDist = min(d1, d2);

  float audioMod = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  float line = smoothstep(uLineWidth + 0.01, uLineWidth, arcDist);

  float angle = atan(gv.y, gv.x);
  float pulse = sin(angle * 4.0 - t * 6.28318 + n * 10.0);

  vec3 col = vec3(0.0);
  vec3 cyan = vec3(0.0, 0.9, 1.0);
  vec3 white = vec3(1.0);

  col += cyan * line * (0.8 + audioMod * 2.0);
  col += white * line * max(pulse, 0.0) * 1.5;

  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
