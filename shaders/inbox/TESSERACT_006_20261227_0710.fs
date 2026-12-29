/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] 4D hypercube tesseract with Clifford XW/YZ double rotation, hyperbolic geodesic edge curvature, and center logo safe zone",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.15, "MIN": 0.5, "MAX": 2.2 },
    { "NAME": "uRotXW", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.35, "MAX": 0.68 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
#ifdef GL_ES
precision highp float;
#endif

const float TAU = 6.28318530718;
const int EDGES = 32;

vec4 rotate4D(vec4 v, float aXW, float aYZ, float aXZ) {
  float cxw = cos(aXW);
  float sxw = sin(aXW);
  v.xw = vec2(cxw * v.x - sxw * v.w, sxw * v.x + cxw * v.w);

  float cyz = cos(aYZ);
  float syz = sin(aYZ);
  v.yz = vec2(cyz * v.y - syz * v.z, syz * v.y + cyz * v.z);

  float cxz = cos(aXZ);
  float sxz = sin(aXZ);
  v.xz = vec2(cxz * v.x - sxz * v.z, sxz * v.x + cxz * v.z);
  return v;
}

vec3 project4D(vec4 p4, float sc) {
  float wInv = 1.0 / max(2.35 - p4.w, 0.40);
  vec3 p3 = p4.xyz * wInv;
  float zInv = 1.0 / max(2.65 - p3.z, 0.45);
  return vec3(p3.xy * zInv * sc * 1.42, clamp(wInv * zInv * 1.8, 0.15, 2.0));
}

float geodesicArcDist(vec2 p, vec2 a, vec2 b) {
  vec2 mid = 0.5 * (a + b);
  vec2 ab = b - a;
  float abLen = max(length(ab), 0.0001);
  vec2 perp = vec2(-ab.y, ab.x) / abLen;
  float curvePush = 0.07 * sin(atan(mid.y, mid.x) * 2.0 + length(mid) * 3.0);
  vec2 c = mid + perp * curvePush;

  vec2 pa = p - a;
  vec2 ca = c - a;
  float h1 = clamp(dot(pa, ca) / max(dot(ca, ca), 0.00001), 0.0, 1.0);
  float d1 = length(pa - ca * h1);

  vec2 pc = p - c;
  vec2 bc = b - c;
  float h2 = clamp(dot(pc, bc) / max(dot(bc, bc), 0.00001), 0.0, 1.0);
  float d2 = length(pc - bc * h2);

  return min(d1, d2);
}

vec4 decodeEdgeEnd(int axis, int bits, float endSign) {
  float b0 = mod(float(bits), 2.0) * 2.0 - 1.0;
  float b1 = mod(floor(float(bits) * 0.5), 2.0) * 2.0 - 1.0;
  float b2 = mod(floor(float(bits) * 0.25), 2.0) * 2.0 - 1.0;
  if (axis == 0) return vec4(endSign, b0, b1, b2);
  if (axis == 1) return vec4(b0, endSign, b1, b2);
  if (axis == 2) return vec4(b0, b1, endSign, b2);
  return vec4(b0, b1, b2, endSign);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

  float bass = pow(clamp(audioBass, 0.0, 1.0), 2.5) * uAudioGain;
  float med = pow(clamp(audioMed, 0.0, 1.0), 2.5) * uAudioGain;
  float high = pow(clamp(audioHigh, 0.0, 1.0), 2.5) * uAudioGain;

  float loop8 = TIME * (TAU / 8.0);
  float phase = loop8 * max(0.25, floor(uSpeed * 2.0 + 0.5) * 0.5);

  float rRaw = length(uv);
  float safeGap = max(uCenterGap, 0.35);
  float r2 = max(dot(uv, uv), 0.06);
  vec2 hUv = mix(uv, uv / (r2 + 0.55), 0.20);
  float px = max(fwidth(hUv.x) + fwidth(hUv.y), 0.0014);

  float aXW = phase * uRotXW + med * 1.35;
  float aYZ = phase + 0.45 * sin(phase);
  float aXZ = 0.55 + 0.3 * cos(phase);
  float scaleNow = uScale * (1.0 + bass * 0.26);

  vec3 col = vec3(0.0);

  for (int e = 0; e < EDGES; e++) {
    int axis = e / 8;
    int bits = e - axis * 8;

    vec4 vA = rotate4D(decodeEdgeEnd(axis, bits, -1.0), aXW, aYZ, aXZ);
    vec4 vB = rotate4D(decodeEdgeEnd(axis, bits, 1.0), aXW, aYZ, aXZ);

    vec3 pA = project4D(vA, scaleNow);
    vec3 pB = project4D(vB, scaleNow);

    float dEdge = geodesicArcDist(hUv, pA.xy, pB.xy);
    float dVert = min(length(hUv - pA.xy), length(hUv - pB.xy));

    float depth = 0.5 * (pA.z + pB.z);
    float lineCore = exp(-dEdge / (px * 2.1)) + 0.0042 / (dEdge + 0.004);
    float vertexHotspot = exp(-dVert * 34.0) * (0.55 + high * 2.4);

    vec3 edgeHue = mix(vec3(0.15, 0.85, 1.0), vec3(0.68, 0.28, 1.0), clamp(depth * 0.55, 0.0, 1.0));
    vec3 flareHue = vec3(1.0, 0.86, 0.48);

    col += edgeHue * lineCore * depth * 0.24 * uGlow;
    col += flareHue * vertexHotspot * depth * 0.35 * uGlow;
  }

  float perimRim = exp(-abs(rRaw - safeGap - 0.025) * 30.0) * (0.3 + 0.7 * sin(atan(uv.y, uv.x) * 8.0 + phase * 2.0) * 0.5 + 0.5);
  col += vec3(0.25, 0.80, 1.0) * perimRim * (0.25 + high * 0.8);

  float centerSafe = smoothstep(safeGap - 0.03, safeGap + 0.06, rRaw);
  col *= centerSafe;
  col = (1.0 - exp(-col * 1.3));

  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
