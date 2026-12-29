/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Dual-layer Z-parallax circular drumhead Bessel cymatic standing-wave nodal lines framing a center logo safe zone with RGB dispersion.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uRadialFreq", "TYPE": "float", "DEFAULT": 14.0, "MIN": 4.0, "MAX": 32.0 },
    { "NAME": "uAngularOrder", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 16.0 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.40, "MIN": 0.35, "MAX": 0.70 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
float besselAsymptotic(float x, float order) {
  float env = sqrt(2.0 / (3.14159265 * max(x, 0.35)));
  float phaseShift = order * 1.57079632 + 0.78539816;
  float coreMask = smoothstep(0.0, max(order * 0.45, 0.8), x);
  return coreMask * env * cos(x - phaseShift);
}

float cymaticField(vec2 p, float t, float radFreq, float angOrder, float bass, float mid, float high) {
  const int MODES = 5;
  float r = length(p);
  float theta = atan(p.y, p.x);
  float fieldSum = 0.0;
  for (int m = 0; m < MODES; m++) {
    float fm = float(m);
    float k = radFreq * (0.72 + 0.21 * fm) * (1.0 + 0.14 * bass);
    float n = floor(angOrder + 0.5) + fm * 2.0;
    float phi = t * (1.0 + 0.45 * fm) + mid * (1.4 - 0.22 * fm);
    float amp = (1.0 / (1.0 + 0.38 * fm)) * (m >= 2 ? (0.65 + 0.85 * high) : 1.0);
    float radial = besselAsymptotic(r * k, n);
    fieldSum += amp * radial * cos(n * theta + phi);
  }
  return fieldSum;
}

float nodalIntensity(vec2 p, float t, float radFreq, float angOrder, float bass, float mid, float high) {
  float val = cymaticField(p, t, radFreq, angOrder, bass, mid, high);
  float grad = max(fwidth(val), 1e-4);
  float normDist = abs(val) / grad;
  float razor = smoothstep(2.1, 0.0, normDist);
  float bloom = exp(-normDist * 0.65);
  return razor * 1.05 + bloom * 0.55;
}

vec3 cymaticPalette(float x, float overtone) {
  vec3 indigo = vec3(0.12, 0.20, 0.82);
  vec3 aqua = vec3(0.05, 0.90, 0.95);
  vec3 gold = vec3(1.00, 0.82, 0.36);
  vec3 ice = vec3(0.92, 0.98, 1.00);
  vec3 c = mix(indigo, aqua, smoothstep(0.0, 0.55, x));
  c = mix(c, gold, smoothstep(0.45, 0.85, x) * (0.35 + 0.65 * overtone));
  return mix(c, ice, smoothstep(0.78, 1.0, x));
}

vec3 sampleCymaticParallax(vec2 uv, float depth, float disp, float t, float radFreq, float angOrder, float bass, float mid, float high) {
  vec2 p = uv * depth;
  vec2 dir = normalize(uv + vec2(1e-4, -1e-4));
  float rVal = nodalIntensity(p - dir * disp, t, radFreq, angOrder, bass, mid, high);
  float gVal = nodalIntensity(p, t, radFreq, angOrder, bass, mid, high);
  float bVal = nodalIntensity(p + dir * disp, t, radFreq, angOrder, bass, mid, high);
  float fog = exp(-0.60 * max(depth - 1.0, 0.0));
  vec3 tint = cymaticPalette(clamp((rVal + gVal + bVal) * 0.26, 0.0, 1.0), high);
  return vec3(rVal, gVal, bVal) * tint * fog;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float gain = clamp(uAudioGain, 0.0, 2.0);
  float bass = pow(clamp(audioBass * gain, 0.0, 1.0), 2.5);
  float mid = pow(clamp(audioMed * gain, 0.0, 1.0), 2.5);
  float high = pow(clamp(audioHigh * gain, 0.0, 1.0), 2.5);

  float t = (TIME * 0.78539816339 + phase * 6.28318530718) * max(uSpeed, 0.0);
  float safeGap = max(uCenterGap, 0.35);
  float r = length(uv);
  float centerMask = smoothstep(safeGap - 0.02, safeGap + 0.08, r);

  float disp = 0.011 * (1.0 + 0.75 * high);
  vec3 nearLayer = sampleCymaticParallax(uv, 1.0, disp, t, uRadialFreq, uAngularOrder, bass, mid, high);
  vec3 farLayer = sampleCymaticParallax(uv, 1.54, disp * 1.45, -t * 0.65, uRadialFreq * 1.15, uAngularOrder + 2.0, bass * 0.8, mid, high);

  float haloRing = exp(-abs(r - (safeGap + 0.025)) * 26.0) * (0.3 + 0.7 * bass);
  vec3 col = (nearLayer * 0.95 + farLayer * 0.58) * (0.7 + 0.65 * uGlow + 0.6 * bass);
  col += vec3(0.25, 0.92, 1.0) * haloRing * uGlow;
  col *= centerMask;

  col = (1.0 - exp(-col * 1.3));
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
