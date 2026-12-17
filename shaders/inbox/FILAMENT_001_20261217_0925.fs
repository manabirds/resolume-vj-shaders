/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.5, "MIN": 0.5, "MAX": 8.0 },
    { "NAME": "uTightness", "TYPE": "float", "DEFAULT": 10.0, "MIN": 3.0, "MAX": 24.0 },
    { "NAME": "uSymmetry", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float hash1(vec2 p) { return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453); }
float noise(vec2 p) {
  vec2 i = floor(p), f = fract(p);
  vec2 u = f * f * (3.0 - 2.0 * f);
  return mix(mix(hash1(i + vec2(0.0, 0.0)), hash1(i + vec2(1.0, 0.0)), u.x),
             mix(hash1(i + vec2(0.0, 1.0)), hash1(i + vec2(1.0, 1.0)), u.x), u.y);
}

float ridgedMF(vec2 p, vec2 loopVec) {
  float sum = 0.0, amp = 0.5, freq = 1.0;
  for (int i = 0; i < 4; i++) {
    float n = noise(p * freq + loopVec);
    sum += (1.0 - abs(n * 2.0 - 1.0)) * amp;
    amp *= 0.5;
    freq *= 2.0;
  }
  return sum;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProg = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = loopProg * 6.2831853;
  vec2 loopVec = vec2(cos(t), sin(t)) * 1.5;

  float r = length(uv);
  float a = atan(uv.y, uv.x);
  float sym = max(1.0, floor(uSymmetry));
  a = mod(a, 6.2831853 / sym) - (3.1415926 / sym);
  vec2 pSym = vec2(cos(a), sin(a)) * r * uScale;

  float f = ridgedMF(pSym, loopVec);
  float audioBoost = pow(clamp(uAudioHigh + audioHigh, 0.0, 1.0), 2.2);
  float arc = pow(f, uTightness * (1.0 + audioBoost * 0.5));

  vec3 arcColor = mix(vec3(0.2, 0.6, 1.0), vec3(0.9, 0.2, 1.0), fract(r * 2.0 + hueShift));
  arcColor += vec3(0.9, 0.95, 1.0) * pow(arc, 2.0);
  vec3 col = arcColor * arc * 2.5;

  // Black floor clipping
  col = max(col - 0.04, 0.0);
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
