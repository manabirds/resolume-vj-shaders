/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Seamless dual-arc Truchet circuits weave selectively out of pitch-black shadow as high-velocity light pulses trace continuous curved paths across tile boundaries.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 8.0, "MIN": 2.0, "MAX": 24.0 },
    { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.01, "MAX": 0.18 },
    { "NAME": "uMultiScale", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

float hash21(vec2 p) {
  p = fract(p * vec2(123.34, 456.21));
  p += dot(p, p + 45.32);
  return fract(p.x * p.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopT = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  float kick = shapeAudio(uAudioLow);

  vec2 p = uv * uScale;
  vec2 id = floor(p);
  vec2 gv = fract(p) - 0.5;

  float rnd = hash21(id);
  if (rnd > 0.5) gv.x = -gv.x;

  vec2 c1 = gv - vec2(0.5, 0.5);
  vec2 c2 = gv - vec2(-0.5, -0.5);
  float d1 = abs(length(c1) - 0.5);
  float d2 = abs(length(c2) - 0.5);
  float d = min(d1, d2);

  float ang = (d1 < d2) ? atan(c1.y, c1.x) : atan(c2.y, c2.x);
  float packet = sin(ang * 4.0 - loopT * 3.0 + rnd * 6.28318);
  packet = smoothstep(0.4, 0.95, packet);

  float trace = smoothstep(uLineWidth, uLineWidth * 0.1, d);
  float glow = exp(-d * 24.0) * 0.7;

  vec3 cyan = vec3(0.1, 0.85, 0.95);
  vec3 amber = vec3(1.0, 0.65, 0.2);
  vec3 baseCol = mix(cyan, amber, rnd + hueShift);

  vec3 col = baseCol * (trace * 0.8 + glow * 0.5);
  col += vec3(1.0) * packet * trace * (1.2 + kick * 1.5);

  col = col / (1.0 + col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
