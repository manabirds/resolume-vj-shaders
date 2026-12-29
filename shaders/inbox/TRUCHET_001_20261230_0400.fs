/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Interlocking Truchet tile dual-arc circuits form an endless maze of glowing neon pathways carrying bright traveling energy pulses.",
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
float shapeAudio(float a) {
  return pow(clamp(a, 0.0, 1.0), 2.5);
}

float hash21(vec2 p) {
  p = fract(p * vec2(123.34, 456.21));
  p += dot(p, p + 45.32);
  return fract(p.x * p.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
  float audioBoost = shapeAudio(uAudioLow);
  
  vec2 st = uv * uScale;
  vec2 ip = floor(st);
  vec2 fp = fract(st);
  
  float h = hash21(ip);
  if (h > 0.5) fp.x = 1.0 - fp.x;
  
  float d1 = abs(length(fp) - 0.5);
  float d2 = abs(length(fp - vec2(1.0, 1.0)) - 0.5);
  float arcDist = min(d1, d2);
  
  float line = smoothstep(uLineWidth, uLineWidth * 0.3, arcDist);
  
  float angle = atan(fp.y - 0.5, fp.x - 0.5);
  float pulse = sin(angle * 4.0 - t * 4.0 + h * 6.28) * 0.5 + 0.5;
  
  vec3 col = mix(
    vec3(0.0, 0.5, 1.0),
    vec3(1.0, 0.2, 0.8),
    h
  ) * line * (1.0 + pulse * 1.5 * (1.0 + audioBoost));
  
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  luma = smoothstep(0.02, 0.08, luma);
  col *= luma;
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
