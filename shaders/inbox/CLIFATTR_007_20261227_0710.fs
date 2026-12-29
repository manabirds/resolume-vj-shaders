/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Dual-layer Z-parallax Clifford/De Jong strange attractor density filaments with 3-wavelength RGB dispersion and depth fog.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.8, "MIN": 0.6, "MAX": 3.5 },
    { "NAME": "uParamA", "TYPE": "float", "DEFAULT": 1.7, "MIN": -2.5, "MAX": 2.5 },
    { "NAME": "uParamB", "TYPE": "float", "DEFAULT": 1.5, "MIN": -2.5, "MAX": 2.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
vec2 rot2D(vec2 p, float a) {
  float c = cos(a);
  float s = sin(a);
  return mat2(c, -s, s, c) * p;
}

vec3 attractorPalette(float t, float highShimmer) {
  vec3 c0 = vec3(0.04, 0.22, 0.72);
  vec3 c1 = vec3(0.05, 0.85, 0.96);
  vec3 c2 = vec3(0.92, 0.24, 0.68);
  vec3 c3 = vec3(1.00, 0.82, 0.42);
  vec3 base = mix(c0, c1, smoothstep(0.0, 0.45, t));
  base = mix(base, c2, smoothstep(0.42, 0.78, t));
  base = mix(base, c3, smoothstep(0.75, 1.0, t) * (0.65 + 0.35 * highShimmer));
  return base;
}

vec2 cliffordDensity(vec2 pos, float a, float b, float c, float d, float bass) {
  const int ITER = 14;
  vec2 p = pos;
  float minTrap = 10.0;
  float accum = 0.0;
  for (int i = 0; i < ITER; i++) {
    vec2 nextP = vec2(sin(a * p.y) + c * cos(a * p.x), sin(b * p.x) + d * cos(b * p.y));
    float vel = length(nextP - p);
    float ringTrap = abs(length(nextP) - (1.12 + 0.14 * bass));
    float axisTrap = min(abs(nextP.x - nextP.y), abs(vel - 1.05));
    float trap = min(ringTrap, axisTrap * 0.75);
    minTrap = min(minTrap, trap);
    accum += exp(-trap * 7.5) * (1.0 - float(i) / 18.0);
    p = nextP;
  }
  return vec2(minTrap, accum / float(ITER));
}

float cliffordPlaneChannel(vec2 pos, float a, float b, float c, float d, float bass) {
  vec2 res = cliffordDensity(pos, a, b, c, d, bass);
  float fw = max(fwidth(res.x), 1e-4);
  float crisp = smoothstep(0.055 + fw * 1.5, 0.0, res.x);
  float filament = exp(-res.x * (16.0 - 4.5 * bass));
  return (crisp * 0.85 + filament * 1.15 + res.y * 0.9);
}

vec3 sampleParallaxClifford(vec2 uv, float depth, float rotAng, float disp, float a, float b, float c, float d, float bass, float high) {
  vec2 p = rot2D(uv * depth, rotAng);
  vec2 dir = normalize(uv + vec2(1e-4, -1e-4));
  float rVal = cliffordPlaneChannel(p - dir * disp, a, b, c, d, bass);
  float gVal = cliffordPlaneChannel(p, a, b, c, d, bass);
  float bVal = cliffordPlaneChannel(p + dir * disp, a, b, c, d, bass);
  float fog = exp(-0.62 * max(depth - 1.0, 0.0));
  vec3 tint = attractorPalette(clamp((rVal + gVal + bVal) * 0.28, 0.0, 1.0), high);
  return vec3(rVal, gVal, bVal) * tint * fog;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float gain = clamp(uAudioGain, 0.0, 2.0);
  float bass = pow(clamp(audioBass * gain, 0.0, 1.0), 2.5);
  float mid = pow(clamp(audioMed * gain, 0.0, 1.0), 2.5);
  float high = pow(clamp(audioHigh * gain, 0.0, 1.0), 2.5);

  float loopAngle = (TIME * 0.78539816339 + phase * 6.28318530718) * max(uSpeed, 0.0);
  float a = uParamA + 0.22 * sin(loopAngle);
  float b = uParamB + 0.24 * cos(loopAngle);
  float c = -1.45 + 0.30 * sin(loopAngle * 2.0 + 0.7) + 0.18 * bass;
  float d = 1.62 + 0.25 * cos(loopAngle * 2.0 - 0.4);

  vec2 scaledUv = uv * uScale;
  vec2 driftNear = vec2(sin(loopAngle), cos(loopAngle)) * 0.035;
  vec2 driftFar = vec2(cos(loopAngle), -sin(loopAngle)) * 0.06;
  float disp = 0.016 * (1.0 + 0.85 * high);

  vec3 nearPlane = sampleParallaxClifford(scaledUv + driftNear, 1.0, mid * 0.35 + 0.08 * sin(loopAngle), disp, a, b, c, d, bass, high);
  vec3 farPlane = sampleParallaxClifford(scaledUv + driftFar, 1.68, -mid * 0.28 + 1.047, disp * 1.45, a + 0.12, b - 0.12, c, d, bass, high);

  float causticSparkle = pow(clamp(length(nearPlane) * length(farPlane), 0.0, 2.0), 1.4) * (0.15 + 0.9 * high);
  vec3 col = (nearPlane * 0.95 + farPlane * 0.62) * (0.75 + 0.65 * uGlow + 0.75 * bass);
  col += vec3(0.75, 0.95, 1.0) * causticSparkle * uGlow;

  col = (1.0 - exp(-col * 1.3));
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
