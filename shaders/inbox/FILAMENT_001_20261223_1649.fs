/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Plasma discharge filaments [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.5, "MIN": 0.5, "MAX": 8.0 },
    { "NAME": "uTightness", "TYPE": "float", "DEFAULT": 10.0, "MIN": 3.0, "MAX": 24.0 },
    { "NAME": "uSymmetry", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

float hash(vec2 p) {
  return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453123);
}

float vnoise(vec2 p) {
  vec2 i = floor(p);
  vec2 f = fract(p);
  f = f * f * (3.0 - 2.0 * f);
  float a = hash(i);
  float b = hash(i + vec2(1.0, 0.0));
  float c = hash(i + vec2(0.0, 1.0));
  float d = hash(i + vec2(1.0, 1.0));
  return mix(mix(a, b, f.x), mix(c, d, f.x), f.y);
}

float ridgedFBM(vec2 p, vec2 tCirc) {
  float val = 0.0;
  float amp = 0.6;
  mat2 rot = mat2(0.8, -0.6, 0.6, 0.8);
  for (int i = 0; i < 4; i++) {
    vec2 warp = vec2(vnoise(p + tCirc), vnoise(p - tCirc));
    float n = vnoise(p + warp * 0.7);
    val += amp * (1.0 - abs(n * 2.0 - 1.0));
    p = rot * p * 2.1;
    amp *= 0.5;
  }
  return val;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  vec2 tCirc = vec2(cos(t), sin(t)) * 0.8;

  float r = length(uv);
  float ang = atan(uv.y, uv.x);
  float sym = max(1.0, floor(uSymmetry));
  ang = mod(ang + 3.1415926 / sym, 6.2831853 / sym) - 3.1415926 / sym;
  vec2 p = vec2(cos(ang), sin(ang)) * r * uScale;

  float n = ridgedFBM(p, tCirc);
  float arc = pow(clamp(n, 0.0, 1.0), uTightness);
  float aBoost = shapeAudio(uAudioHigh) * 1.5;
  arc *= (1.0 + aBoost);

  vec3 col = vec3(0.08, 0.45, 1.0) * arc * 1.4 + vec3(0.85, 0.25, 1.0) * pow(arc, 2.2) * 1.8 + vec3(1.0) * pow(arc, 4.0) * 2.0;

  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);
  col = (col * (2.51 * col + 0.03)) / (col * (2.43 * col + 0.59) + 0.14);
  col = clamp(col, 0.0, 1.0);

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
