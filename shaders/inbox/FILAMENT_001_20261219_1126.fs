/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "LABEL": "Plasma Filaments",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Branching plasma discharge veins",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.5, "MIN": 0.5, "MAX": 8.0 },
    { "NAME": "uTightness", "TYPE": "float", "DEFAULT": 10.0, "MIN": 3.0, "MAX": 24.0 },
    { "NAME": "uSymmetry", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float hash12(vec2 p) {
  return fract(sin(dot(p, vec2(37.1, 91.7))) * 43758.5453);
}

float n2d(vec2 p) {
  vec2 i = floor(p);
  vec2 f = fract(p);
  f = f * f * (3.0 - 2.0 * f);
  return mix(mix(hash12(i), hash12(i + vec2(1.0, 0.0)), f.x),
             mix(hash12(i + vec2(0.0, 1.0)), hash12(i + vec2(1.0, 1.0)), f.x), f.y);
}

float ridgedFBM(vec2 p, float t) {
  float v = 0.0, a = 0.5;
  for (int i = 0; i < 4; i++) {
    float n = n2d(p + vec2(cos(t + float(i)), sin(t * 1.3)));
    v += a * (1.0 - abs(n * 2.0 - 1.0));
    p *= 2.1;
    a *= 0.5;
  }
  return v;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopT = mod(TIME * uSpeed, 8.0) * 0.785398;
  float highHit = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);

  // Radial symmetry folding
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  float sec = 6.2831853 / uSymmetry;
  a = mod(a + sec * 0.5, sec) - sec * 0.5;
  vec2 symUV = vec2(cos(a), sin(a)) * r;

  vec2 p = symUV * uScale;
  float warp = ridgedFBM(p, loopT);
  float filament = ridgedFBM(p + vec2(warp, -warp) * 1.5, loopT * 1.5);
  filament = pow(filament, uTightness * (1.0 + highHit * 0.5));

  vec3 coreColor = vec3(0.9, 0.95, 1.0);
  vec3 glowColor = 0.5 + 0.5 * cos(vec3(0.0, 1.3, 2.6) + hueShift * 6.283);
  vec3 col = mix(glowColor, coreColor, clamp(filament * 2.0, 0.0, 1.0)) * filament * (3.0 + highHit * 4.0);

  // ACES Filmic tonemapping
  col *= 0.7;
  col = (col * (2.51 * col + 0.03)) / (col * (2.43 * col + 0.59) + 0.14);
  col = clamp(col, 0.0, 1.0);
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = 1.0;
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  }
  gl_FragColor = vec4(col, alpha);
}
