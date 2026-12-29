/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "HOPFRING: 4D stereographic Hopf fibration linked torus fiber rings with hyperbolic circle-inversion geodesic arcs, perimeter shimmer, and center-safe DJ logo protection. [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.6, "MAX": 1.6 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.44, "MIN": 0.35, "MAX": 0.72 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.88, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
float shapedFft(float v) {
  return pow(clamp(v, 0.0, 1.0), 2.5);
}

mat2 rot2(float a) {
  float c = cos(a);
  float s = sin(a);
  return mat2(c, -s, s, c);
}

vec2 invertSafe(vec2 p, vec2 c, float r2) {
  vec2 d = p - c;
  float dd = max(dot(d, d), 1e-5);
  return c + d * (r2 / dd);
}

vec3 acesApprox(vec3 x) {
  float a = 2.51;
  float b = 0.03;
  float c = 2.43;
  float d = 0.59;
  float e = 0.14;
  return clamp((x * (a * x + b)) / (x * (c * x + d) + e), 0.0, 1.0);
}

float layer3Alpha(inout vec3 col) {
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  return clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loop8 = TIME * 0.78539816339;
  float tMotion = TIME * uSpeed;

  float bass = shapedFft(audioBass) * uAudioGain;
  float med = shapedFft(audioMed) * uAudioGain;
  float high = shapedFft(audioHigh) * uAudioGain;

  float gap = max(uCenterGap, 0.35);
  float rUV = length(uv);
  float centerMask = smoothstep(gap - 0.025, gap + 0.055, rUV);

  vec2 invP = invertSafe(uv, vec2(0.0, 0.0), 0.32);
  vec2 p = mix(uv, invP * 0.75, 0.22 * smoothstep(gap, 0.85, rUV)) / max(uScale, 0.1);

  float precession = loop8 + tMotion * 0.9 + med * 1.5;
  float spread = 0.13 + 0.065 * bass;

  vec3 col = vec3(0.0);
  const int FIBERS = 16;

  for (int i = 0; i < FIBERS; i++) {
    float fi = float(i);
    float phi = 6.28318530718 * fi / float(FIBERS) + precession;

    vec2 fiberCenter = vec2(cos(phi), sin(phi)) * (gap * 0.52 + spread * 0.45);
    vec2 lp = rot2(-phi) * (p - fiberCenter);

    float majorR = gap * 0.68 + spread * (0.55 + 0.35 * sin(phi * 2.0 - loop8));
    float minorR = majorR * (0.58 + 0.18 * cos(phi + loop8));
    vec2 q = vec2(lp.x / max(majorR, 0.05), lp.y / max(minorR, 0.05));
    float dEllipse = abs(length(q) - 1.0) * min(majorR, minorR);

    float aa = max(fwidth(dEllipse), 0.0015);
    float border = smoothstep(0.0032 + aa, 0.0, dEllipse);
    float glowRing = exp(-dEllipse * 48.0) * 0.28 * uGlow;

    float fiberAng = atan(lp.y, lp.x + 1e-6);
    float spark = pow(max(0.5 + 0.5 * cos(fiberAng * 2.0 - loop8 * 4.0 - fi * 0.8), 0.0), 4.0);

    vec3 cCyan = vec3(0.08, 0.88, 1.0);
    vec3 cViolet = vec3(0.52, 0.25, 1.0);
    vec3 cMagenta = vec3(1.0, 0.28, 0.78);
    float specPhase = 0.5 + 0.5 * sin(phi + high * 2.2 + loop8);
    vec3 fCol = mix(cCyan, cViolet, specPhase);
    fCol = mix(fCol, cMagenta, clamp(high * 0.85, 0.0, 0.9) * (0.5 + 0.5 * cos(phi * 2.0)));

    col += fCol * (border * (0.65 + 0.65 * spark) + glowRing);
  }

  float theta = atan(uv.y, uv.x + 1e-6);
  float perimShimmer = exp(-abs(rUV - (gap + 0.24)) * 22.0) * pow(max(0.5 + 0.5 * sin(theta * 12.0 - loop8 * 3.0), 0.0), 3.0);
  col += vec3(0.35, 0.75, 1.0) * perimShimmer * (0.25 + 0.75 * high);
  col *= centerMask;

  col = mix((1.0 - exp(-col * 1.3)), acesApprox(col), 0.45);
  col = (1.0 - exp(-col * 1.3));
  float alpha = layer3Alpha(col);
  gl_FragColor = vec4(col, alpha);
}
