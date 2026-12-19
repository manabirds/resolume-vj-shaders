/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Prismatic Crystal Facets",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uFacets", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.05, "MIN": 0.01, "MAX": 0.2 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
#define PI 3.14159265359

vec2 rot2(vec2 p, float a) {
  float c = cos(a), s = sin(a);
  return vec2(p.x * c - p.y * s, p.x * s + p.y * c);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * (2.0 * PI / 8.0);
  uv = rot2(uv, sin(t * 0.5) * 0.3);

  float r = length(uv);
  float a = atan(uv.y, uv.x);

  float fSeg = 2.0 * PI / uFacets;
  float localA = abs(mod(a, fSeg) - fSeg * 0.5);
  vec2 facetUV = vec2(cos(localA), sin(localA)) * r;

  float audioSpark = pow(clamp(max(uAudioHigh, audioHigh), 0.0, 1.0), 2.5) * 1.5;
  vec3 col = vec3(0.0);

  for (int i = 0; i < 3; i++) {
    float shift = float(i - 1) * uDispersion;
    vec2 p = facetUV + vec2(shift * 0.5, shift);
    float edge = abs(sin(p.x * 20.0 + t)) * exp(-p.y * 3.0);
    float spec = pow(max(0.0, 1.0 - length(p - vec2(0.25, 0.15))), 16.0);
    col[i] = (edge * 0.8 + spec * 2.0) * (1.0 + audioSpark);
  }

  float coreMask = smoothstep(0.48, 0.40, r);
  col *= coreMask * glowIntensity;

  col *= smoothstep(0.02, 0.08, max(col.r, max(col.g, col.b)));
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
