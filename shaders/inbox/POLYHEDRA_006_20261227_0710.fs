/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Nested 3D Platonic laser polyhedra (outer icosahedron and counter-rotating inner octahedron) with Z-parallax dispersion, depth fog, and vertex flares.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 2.2 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uRotSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.008, "MIN": 0.002, "MAX": 0.03 },
    { "NAME": "uVertexFlare", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 rotXYZ(vec3 p, float ax, float ay, float az) {
  float cx = cos(ax), sx = sin(ax);
  float cy = cos(ay), sy = sin(ay);
  float cz = cos(az), sz = sin(az);
  p.yz = mat2(cx, -sx, sx, cx) * p.yz;
  p.xz = mat2(cy, -sy, sy, cy) * p.xz;
  p.xy = mat2(cz, -sz, sz, cz) * p.xy;
  return p;
}

vec3 projVertex(vec3 p, float camDist, float scale) {
  float z = camDist - p.z;
  float persp = 1.85 / max(z, 0.45);
  return vec3(p.xy * persp * scale, z);
}

float sdSeg(vec2 p, vec2 a, vec2 b) {
  vec2 pa = p - a;
  vec2 ba = b - a;
  float h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-6), 0.0, 1.0);
  return length(pa - ba * h);
}

vec3 evalEdgeColor(vec2 uv, vec3 a3, vec3 b3, float lineW, float disp, vec3 tint) {
  float d = sdSeg(uv, a3.xy, b3.xy);
  float fw = max(fwidth(d), 1e-4);
  float avgZ = 0.5 * (a3.z + b3.z);
  float depthAtten = exp(-0.34 * max(avgZ - 1.5, 0.0));
  vec2 dir = normalize(uv + vec2(1e-4, 1e-4));
  float dR = sdSeg(uv - dir * disp, a3.xy, b3.xy);
  float dB = sdSeg(uv + dir * disp, a3.xy, b3.xy);
  float coreR = smoothstep(lineW + fw, 0.0, dR) + 0.45 * exp(-dR / max(lineW * 1.9, 0.004));
  float coreG = smoothstep(lineW + fw, 0.0, d) + 0.45 * exp(-d / max(lineW * 1.9, 0.004));
  float coreB = smoothstep(lineW + fw, 0.0, dB) + 0.45 * exp(-dB / max(lineW * 1.9, 0.004));
  return vec3(coreR, coreG, coreB) * tint * depthAtten;
}

float diamondFlare(vec2 uv, vec2 vPos, float size) {
  vec2 q = uv - vPos;
  float l1 = abs(q.x) + abs(q.y);
  float crossStar = min(abs(q.x), abs(q.y)) + 0.18 * length(q);
  float d = min(l1 * 0.85, crossStar * 1.6);
  return exp(-d / max(size, 0.002));
}

vec3 permuteAxis(vec3 v, int axisShift) {
  if (axisShift == 1) return v.yzx;
  if (axisShift == 2) return v.zxy;
  return v;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float kick = pow(clamp(max(audioBass, uAudioLow), 0.0, 1.0), 2.5);
  float mid = pow(clamp(max(audioMed, uAudioMid), 0.0, 1.0), 2.2);
  float high = pow(clamp(max(audioHigh, uAudioHigh), 0.0, 1.0), 2.2);

  float t = (TIME * 0.78539816339 + phase * 6.28318530718) * max(uSpeed, 0.0);
  float rAng = t * uRotSpeed;
  float disp = 0.0045 * (1.0 + 0.8 * high);
  vec3 col = vec3(0.0);

  const float PHI = 1.6180339887;
  const float INV_NORM = 0.5257311121;
  vec3 icoTint = vec3(0.18, 0.92, 1.00);
  vec3 octTint = vec3(0.95, 0.32, 0.88);

  const int RECT_COUNT = 3;
  for (int rIdx = 0; rIdx < RECT_COUNT; rIdx++) {
    for (int s2 = 0; s2 < 2; s2++) {
      float f2 = s2 == 0 ? -1.0 : 1.0;
      vec3 va = permuteAxis(vec3(0.0, -1.0, f2 * PHI), rIdx) * INV_NORM;
      vec3 vb = permuteAxis(vec3(0.0, 1.0, f2 * PHI), rIdx) * INV_NORM;
      va = projVertex(rotXYZ(va, rAng * 0.7, rAng, rAng * 0.4), 3.1, uScale * 0.58);
      vb = projVertex(rotXYZ(vb, rAng * 0.7, rAng, rAng * 0.4), 3.1, uScale * 0.58);
      col += evalEdgeColor(uv, va, vb, uLineWidth, disp, icoTint) * 0.55;
      float flare = (diamondFlare(uv, va.xy, 0.014 + 0.02 * kick) + diamondFlare(uv, vb.xy, 0.014 + 0.02 * kick)) * uVertexFlare;
      col += vec3(0.75, 0.96, 1.0) * flare * 0.28;
    }

    int nextRect = rIdx == 2 ? 0 : rIdx + 1;
    for (int e = 0; e < 8; e++) {
      float s1 = mod(float(e), 2.0) < 0.5 ? -1.0 : 1.0;
      float s2 = mod(floor(float(e) * 0.5), 2.0) < 0.5 ? -1.0 : 1.0;
      float s3 = floor(float(e) * 0.25) < 0.5 ? -1.0 : 1.0;
      vec3 va = permuteAxis(vec3(0.0, s1, s2 * PHI), rIdx) * INV_NORM;
      vec3 vb = permuteAxis(vec3(s3, s1 * PHI, 0.0), rIdx) * INV_NORM;
      va = projVertex(rotXYZ(va, rAng * 0.7, rAng, rAng * 0.4), 3.1, uScale * 0.58);
      vb = projVertex(rotXYZ(vb, rAng * 0.7, rAng, rAng * 0.4), 3.1, uScale * 0.58);
      col += evalEdgeColor(uv, va, vb, uLineWidth, disp, icoTint) * 0.55;
    }
  }

  float innerAng = -rAng * (1.35 + 0.45 * kick + 0.25 * mid);
  for (int a = 0; a < 3; a++) {
    int b = a == 2 ? 0 : a + 1;
    for (int k = 0; k < 4; k++) {
      float sa = mod(float(k), 2.0) < 0.5 ? -1.0 : 1.0;
      float sb = floor(float(k) * 0.5) < 0.5 ? -1.0 : 1.0;
      vec3 va = permuteAxis(vec3(sa, 0.0, 0.0), a) * 0.62;
      vec3 vb = permuteAxis(vec3(sb, 0.0, 0.0), b) * 0.62;
      va = projVertex(rotXYZ(va, innerAng, innerAng * 0.8, -innerAng * 0.5), 2.85, uScale * 0.56);
      vb = projVertex(rotXYZ(vb, innerAng, innerAng * 0.8, -innerAng * 0.5), 2.85, uScale * 0.56);
      col += evalEdgeColor(uv, va, vb, uLineWidth * 0.9, disp * 1.25, octTint) * 0.75;
    }
  }

  float orbDist = abs(length(uv) - 0.44 * uScale);
  float orbFw = max(fwidth(orbDist), 1e-4);
  float orbRing = smoothstep(uLineWidth * 0.75 + orbFw, 0.0, orbDist) + 0.3 * exp(-orbDist * 65.0);
  col += vec3(0.35, 0.78, 1.0) * orbRing * (0.45 + 0.55 * high);
  col *= (0.7 + 0.7 * uGlow + 0.6 * kick);

  col = (1.0 - exp(-col * 1.3));
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  alpha = mix(1.0, alpha, clamp(uAlphaMode, 0.0, 1.0));
  gl_FragColor = vec4(col, alpha);
}
