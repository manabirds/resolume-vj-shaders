/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "4D hypercube tesseract under XW/YZ Clifford double rotation with stereographic projection, vertex dwell hotspots, bilateral mirror stepped geometric arches, and center logo safe zone. [Layer3 / Blend: Add or Screen]",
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

float segDist(vec2 p, vec2 a, vec2 b) {
  vec2 pa = p - a;
  vec2 ba = b - a;
  float h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-6), 0.0, 1.0);
  return length(pa - ba * h);
}

vec4 cliffordRotate(vec4 v, float aXW, float aYZ, float aXY) {
  float cxw = cos(aXW), sxw = sin(aXW);
  v.xw = vec2(cxw * v.x - sxw * v.w, sxw * v.x + cxw * v.w);
  float cyz = cos(aYZ), syz = sin(aYZ);
  v.yz = vec2(cyz * v.y - syz * v.z, syz * v.y + cyz * v.z);
  float cxy = cos(aXY), sxy = sin(aXY);
  v.xy = vec2(cxy * v.x - sxy * v.y, sxy * v.x + cxy * v.y);
  return v;
}

vec2 projectTesseract(vec4 p4, float scaleFactor, out float depthW) {
  vec3 p3 = p4.xyz / (2.75 - p4.w);
  depthW = clamp(0.5 + 0.35 * p4.w, 0.15, 1.15);
  return p3.xy * scaleFactor / (3.1 - p3.z);
}

float mirrorArchOverlay(vec2 uv, float loopAngle, float flare) {
  vec2 muv = vec2(abs(uv.x), uv.y);
  float qx = floor(muv.x * 12.0) / 12.0;
  float archY = 0.56 - 0.65 * pow(max(qx - 0.15, 0.0), 1.4);
  float archLine = exp(-abs(muv.y - archY) / max(fwidth(muv.y - archY), 0.0025) * 0.9);
  float sweepPos = sin(loopAngle + muv.x * 2.8) * 0.46;
  float edgePulse = exp(-abs(muv.y - sweepPos) * 10.0) * smoothstep(0.45, 0.80, muv.x);
  return (archLine * 0.55 + edgePulse * (0.7 + 0.7 * flare)) * smoothstep(0.32, 0.50, muv.x);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float bass = pow(clamp(audioBass, 0.0, 1.0), 2.5) * uAudioGain;
  float med = pow(clamp(audioMed, 0.0, 1.0), 2.5) * uAudioGain;
  float high = pow(clamp(audioHigh, 0.0, 1.0), 2.5) * uAudioGain;

  float loopAngle = mod(TIME * uSpeed, 8.0) * (TAU / 8.0);
  float aXW = loopAngle * uRotXW + med * 1.1;
  float aYZ = loopAngle + 0.45;
  float aXY = 0.35 * sin(loopAngle);
  float sc = uScale * (1.0 + 0.22 * bass);
  float fw = max(fwidth(uv.x) + fwidth(uv.y), 0.003);

  vec3 accum = vec3(0.0);
  const int EDGES = 32;
  for (int e = 0; e < EDGES; e++) {
    int axis = e / 8;
    int rem = e - axis * 8;
    float b0 = mod(float(rem), 2.0) * 2.0 - 1.0;
    float b1 = mod(floor(float(rem) * 0.5), 2.0) * 2.0 - 1.0;
    float b2 = floor(float(rem) * 0.25) * 2.0 - 1.0;

    vec4 vA = vec4(b0, b1, b2, 0.0);
    vec4 vB = vA;
    if (axis == 0) { vA = vec4(-1.0, b0, b1, b2); vB = vec4(1.0, b0, b1, b2); }
    else if (axis == 1) { vA = vec4(b0, -1.0, b1, b2); vB = vec4(b0, 1.0, b1, b2); }
    else if (axis == 2) { vA = vec4(b0, b1, -1.0, b2); vB = vec4(b0, b1, 1.0, b2); }
    else { vA = vec4(b0, b1, b2, -1.0); vB = vec4(b0, b1, b2, 1.0); }

    float wA, wB;
    vec2 pA = projectTesseract(cliffordRotate(vA, aXW, aYZ, aXY), sc, wA);
    vec2 pB = projectTesseract(cliffordRotate(vB, aXW, aYZ, aXY), sc, wB);

    float dEdge = segDist(uv, pA, pB);
    float line = exp(-dEdge / fw * 0.72) + 0.35 * exp(-dEdge * 32.0) * uGlow;
    float hotspot = exp(-min(length(uv - pA), length(uv - pB)) * 24.0) * (0.4 + 0.9 * high);

    vec3 edgeCol = mix(vec3(0.15, 0.85, 1.0), vec3(0.92, 0.30, 1.0), clamp(0.5 * (wA + wB), 0.0, 1.0));
    accum += (edgeCol * line + vec3(1.0, 0.85, 0.45) * hotspot) * 0.5 * (wA + wB);
  }

  float r = length(uv);
  float centerMask = smoothstep(uCenterGap - 0.02, uCenterGap + 0.06, r);
  float archVal = mirrorArchOverlay(uv, loopAngle, high);
  vec3 col = (accum * 0.45 + vec3(0.22, 0.68, 1.0) * archVal * uGlow) * centerMask;
  col = (1.0 - exp(-col * 1.3));

  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
