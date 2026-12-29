/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "TESSERACT: 4D hypercube undergoing Clifford XW/YZ double rotation with polar log-spiral radial interference and center-safe DJ logo protection. [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.15, "MIN": 0.5, "MAX": 2.2 },
    { "NAME": "uRotXW", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.35, "MAX": 0.68 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 }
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

vec4 hyperVertex(int idx, int dim, float bitVal) {
  float f = float(idx);
  float q0 = mod(f, 2.0) * 2.0 - 1.0;
  float q1 = mod(floor(f * 0.5), 2.0) * 2.0 - 1.0;
  float q2 = mod(floor(f * 0.25), 2.0) * 2.0 - 1.0;
  float bv = bitVal * 2.0 - 1.0;
  if (dim == 0) return vec4(bv, q0, q1, q2);
  if (dim == 1) return vec4(q0, bv, q1, q2);
  if (dim == 2) return vec4(q0, q1, bv, q2);
  return vec4(q0, q1, q2, bv);
}

vec4 rotate4D(vec4 p, float aXW, float aYZ, float aXZ) {
  p.xw = rot2(aXW) * p.xw;
  p.yz = rot2(aYZ) * p.yz;
  p.xz = rot2(aXZ) * p.xz;
  return p;
}

vec2 project4Dto2D(vec4 p4, float scaleAmt, out float depthW) {
  float wDenom = max(2.45 - p4.w, 0.55);
  vec3 p3 = p4.xyz * (2.1 / wDenom);
  float zDenom = max(2.9 - p3.z, 0.55);
  depthW = clamp(0.5 + 0.35 * p4.w, 0.0, 1.0);
  return p3.xy * (2.35 / zDenom) * 0.42 * scaleAmt;
}

float sdSegment(vec2 p, vec2 a, vec2 b) {
  vec2 pa = p - a;
  vec2 ba = b - a;
  float h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-5), 0.0, 1.0);
  return length(pa - ba * h);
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

  float r = length(uv);
  float gap = max(uCenterGap, 0.35);
  float centerMask = smoothstep(gap - 0.03, gap + 0.06, r);

  float theta = atan(uv.y, uv.x + 1e-6);
  float logR = log(max(r, 1e-4));
  float spiralA = sin(logR * 8.0 + theta * 4.0 - loop8 * 2.0 - med * 1.2);
  float spiralB = sin(logR * 8.0 - theta * 4.0 + loop8 * 2.0 + tMotion * 0.4);
  float spiralBand = pow(max(0.5 + 0.5 * spiralA * spiralB, 0.0), 4.0);
  float beatRipple = pow(max(0.5 + 0.5 * sin(r * 20.0 - loop8 * 3.0 - bass * 5.0), 0.0), 5.0);

  float aXW = loop8 + tMotion * uRotXW + med * 1.4;
  float aYZ = loop8 + tMotion * 0.7 - med * 0.5;
  float aXZ = 0.42 * sin(loop8) + tMotion * 0.35;
  float scalePulse = uScale * (1.0 + 0.16 * bass);

  const int EDGES = 32;
  vec3 col = vec3(0.0);
  float edgeGlowField = 0.0;

  for (int e = 0; e < EDGES; e++) {
    int dim = e / 8;
    int idx = e - dim * 8;

    vec4 vA = rotate4D(hyperVertex(idx, dim, 0.0), aXW, aYZ, aXZ);
    vec4 vB = rotate4D(hyperVertex(idx, dim, 1.0), aXW, aYZ, aXZ);

    float wA, wB;
    vec2 pA = project4Dto2D(vA, scalePulse, wA);
    vec2 pB = project4Dto2D(vB, scalePulse, wB);

    float d = sdSegment(uv, pA, pB);
    float aa = max(fwidth(d), 0.0016);
    float core = smoothstep(0.0055 + aa, 0.0, d);
    float halo = exp(-d * 46.0) * 0.35 * uGlow;

    float dVA = length(uv - pA);
    float dVB = length(uv - pB);
    float vHot = (exp(-dVA * 48.0) + exp(-dVB * 48.0)) * (0.35 + 0.85 * high);

    float wAvg = 0.5 * (wA + wB);
    vec3 edgeCol = mix(vec3(0.14, 0.38, 1.0), vec3(0.12, 0.96, 0.92), wAvg);
    edgeCol = mix(edgeCol, vec3(0.98, 0.42, 0.86), pow(wAvg, 2.2));

    col += edgeCol * (core + halo) * (0.45 + 0.65 * wAvg);
    col += vec3(0.85, 0.95, 1.0) * vHot * 0.42;
    edgeGlowField += exp(-d * 14.0);
  }

  vec3 rippleCol = mix(vec3(0.12, 0.62, 1.0), vec3(0.9, 0.35, 0.95), spiralBand);
  col += rippleCol * spiralBand * beatRipple * clamp(edgeGlowField * 0.16, 0.0, 0.8) * (0.4 + 0.8 * uGlow);
  col *= centerMask;

  col = (1.0 - exp(-col * 1.3));
  float alpha = layer3Alpha(col);
  gl_FragColor = vec4(col, alpha);
}
