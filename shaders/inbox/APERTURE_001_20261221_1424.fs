/*{
  "DESCRIPTION": "APERTURE v3 - Precision layered iris diaphragm blades with prismatic diffraction glow and harmonic breathing",
  "CREDIT": "Kiwami VJ-Deck v3",
  "ISFVSN": "2.0",
  "CATEGORIES": ["APERTURE", "Geometric", "v3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uBlades", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 16.0 },
    { "NAME": "uOpen", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.15, "MAX": 1.0 },
    { "NAME": "uIntensity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "uHueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

vec3 pal(float t) {
  return 0.5 + 0.5 * cos(6.28318 * (t + uHueShift + vec3(0.0, 0.33, 0.67)));
}

mat2 rot(float a) {
  float s = sin(a), c = cos(a);
  return mat2(c, -s, s, c);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float t = TIME * uSpeed;
  float r = length(uv);
  float ang = atan(uv.y, uv.x);

  vec3 col = vec3(0.0);
  float blades = floor(max(3.0, uBlades) + 0.5);
  float seg = 6.2831853 / blades;

  for (int layer = 0; layer < 4; layer++) {
    float fl = float(layer);
    float phase = t * (0.45 + 0.18 * fl) * (mod(fl, 2.0) < 0.5 ? 1.0 : -1.0);
    vec2 p = rot(phase + fl * 0.25) * uv;
    float pa = atan(p.y, p.x);
    float aMod = mod(pa + seg * 0.5, seg) - seg * 0.5;
    float rad = (0.16 + 0.17 * fl) * (0.75 + 0.45 * uOpen) + 0.04 * sin(t * 1.3 + fl * 1.7);

    float dBlade = length(vec2(cos(aMod), sin(aMod)) * length(p) - vec2(rad, 0.0));
    float dPoly = abs(length(p) * cos(aMod) - rad * cos(seg * 0.5));
    float line = exp(-dPoly * (42.0 - fl * 5.0));
    float edgeGlow = exp(-dBlade * 12.0) * 0.35;

    float seam = exp(-abs(sin(pa * blades * 0.5 + length(p) * 3.0)) * 28.0) * smoothstep(rad * 0.85, rad * 1.3, length(p));
    vec3 tint = pal(0.58 + fl * 0.14 + r * 0.22 - t * 0.08);
    col += tint * (line * 0.9 + edgeGlow + seam * 0.38);
  }

  float radialTicks = exp(-abs(sin(ang * blades * 2.0)) * 30.0) * exp(-abs(r - 0.68) * 18.0);
  float outerHalo = exp(-abs(r - 0.52 - 0.05 * sin(t)) * 10.0) * 0.45;
  col += pal(0.1 + t * 0.06 + r * 0.4) * (radialTicks * 0.65 + outerHalo);
  col += pal(0.75 + r * 0.3) * exp(-r * 2.6) * 0.35;

  col = 1.0 - exp(-col * uIntensity * 1.28);
  float alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
