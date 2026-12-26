/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "Curved geometric dual-arcs tile the surface into an endless labyrinth of glowing optical pathways.",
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
  p = fract(p * vec2(234.34, 435.345));
  p += dot(p, p + 34.23);
  return fract(p.x * p.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  vec2 tCircle = vec2(cos(t), sin(t));

  vec2 st = uv * uScale;
  vec2 ip = floor(st);
  vec2 fp = fract(st);

  float h = hash21(ip);
  if (h > 0.5) {
    fp.x = 1.0 - fp.x;
  }

  float d1 = abs(length(fp) - 0.5);
  float d2 = abs(length(fp - vec2(1.0, 1.0)) - 0.5);
  float d = min(d1, d2);

  float aa = max(fwidth(d), 0.0001);
  float line = smoothstep(uLineWidth + aa, uLineWidth - aa, d);

  float angle = atan(fp.y - 0.5, fp.x - 0.5);
  float pulse = sin(angle * 4.0 - t * 3.0 + h * 6.28) * 0.5 + 0.5;
  float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);

  vec3 col = vec3(0.1, 0.7, 1.0) * line * (pulse + audioBoost * 2.0);
  col += vec3(0.8, 0.2, 0.9) * line * (1.0 - pulse);

  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
