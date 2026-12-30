/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "A raymarched cathedral of recursively folded octahedral struts spirals endlessly away from a corkscrewing camera, snapping into breathtaking new sacred symmetries on every rhythmic beat lock.",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uComplexity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uGlowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uHueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioBass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

mat2 rot(float a) {
  float s = sin(a), c = cos(a);
  return mat2(c, -s, s, c);
}

float map(vec3 p, float foldRot) {
  p.z = mod(p.z + 1.5, 3.0) - 1.5;
  for (int i = 0; i < 4; i++) {
    p = abs(p) - vec3(0.2, 0.2, 0.0);
    if (p.x < p.y) p.xy = p.yx;
    if (p.x < p.z) p.xz = p.zx;
    if (p.y < p.z) p.yz = p.zy;
    p.xy *= rot(foldRot);
  }
  float dPillar = length(p.xy) - 0.035;
  float dRing = length(vec2(length(p.xy) - 0.5, p.z)) - 0.025;
  return min(dPillar, dRing);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.78539816339;
  float bass = shapeAudio(uAudioBass) * 1.5 + shapeAudio(audioBass) * 1.2;

  vec3 ro = vec3(0.0, 0.0, mod(TIME * uSpeed * 3.0, 3.0));
  vec3 rd = normalize(vec3(uv, 1.2));
  rd.xy *= rot(t * 0.4);

  float dTotal = 0.0;
  float glow = 0.0;
  float foldAngle = 0.785398 + 0.3 * sin(t) + bass * 0.25;

  for (int step = 0; step < 36; step++) {
    vec3 p = ro + rd * dTotal;
    float d = map(p, foldAngle);
    if (d < 0.002 || dTotal > 12.0) break;
    dTotal += d * 0.65;
    glow += exp(-d * 22.0) * (0.04 + bass * 0.03);
  }

  vec3 cBase = 0.5 + 0.5 * cos(6.2831853 * (vec3(0.0, 0.33, 0.67) + uHueShift + dTotal * 0.1));
  vec3 col = cBase * glow * uGlowIntensity;
  col += vec3(0.1, 0.85, 1.0) * exp(-dTotal * 0.3) * glow * 0.8;

  col = col / (col + vec3(1.0));
  gl_FragColor = vec4(col, 1.0);
}
