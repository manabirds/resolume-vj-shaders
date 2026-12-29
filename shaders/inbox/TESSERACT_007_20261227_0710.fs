/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] 4D hypercube tesseract undergoing XW/YZ Clifford double rotation with dual-layer Z-parallax optical interference, 3-wavelength RGB chromatic dispersion, depth fog, and clean center logo safe zone.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.15, "MIN": 0.5, "MAX": 2.2 },
    { "NAME": "uRotXW", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.35, "MAX": 0.68 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
const float TAU = 6.28318530718;

mat2 rot2(float a) {
  float c = cos(a);
  float s = sin(a);
  return mat2(c, -s, s, c);
}

float sdSeg(vec2 p, vec2 a, vec2 b) {
  vec2 pa = p - a;
  vec2 ba = b - a;
  float h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-6), 0.0, 1.0);
  return length(pa - ba * h);
}

vec4 rotate4D(vec4 v, float aXW, float aYZ, float aXY) {
  v.xw = rot2(aXW) * v.xw;
  v.yz = rot2(aYZ) * v.yz;
  v.xy = rot2(aXY) * v.xy;
  return v;
}

vec2 stereo4DTo2D(vec4 v4, float zLayer, float scl, out float depthOut) {
  float wInv = 2.15 / max(3.05 - v4.w, 0.45);
  vec3 v3 = v4.xyz * wInv;
  float zCam = 3.25 + v3.z + zLayer;
  float zInv = 1.95 / max(zCam, 0.45);
  depthOut = max(0.0, zCam - 1.6);
  return v3.xy * zInv * scl;
}

void edgePair(int eIdx, out vec4 vA, out vec4 vB) {
  int axis = eIdx / 8;
  int rem = eIdx - axis * 8;
  float s0 = (mod(float(rem), 2.0) < 0.5) ? -1.0 : 1.0;
  float s1 = (mod(floor(float(rem) * 0.5), 2.0) < 0.5) ? -1.0 : 1.0;
  float s2 = (mod(floor(float(rem) * 0.25), 2.0) < 0.5) ? -1.0 : 1.0;

  if (axis == 0) {
    vA = vec4(-1.0, s0, s1, s2);
    vB = vec4( 1.0, s0, s1, s2);
  } else if (axis == 1) {
    vA = vec4(s0, -1.0, s1, s2);
    vB = vec4(s0,  1.0, s1, s2);
  } else if (axis == 2) {
    vA = vec4(s0, s1, -1.0, s2);
    vB = vec4(s0, s1,  1.0, s2);
  } else {
    vA = vec4(s0, s1, s2, -1.0);
    vB = vec4(s0, s1, s2,  1.0);
  }
}

vec3 traceTesseract(vec2 p, float aXW, float aYZ, float aXY, float zLayer, float scl, float highFlare) {
  const int EDGES = 32;
  vec3 acc = vec3(0.0);

  for (int i = 0; i < EDGES; i++) {
    vec4 vA, vB;
    edgePair(i, vA, vB);
    vA = rotate4D(vA, aXW, aYZ, aXY);
    vB = rotate4D(vB, aXW, aYZ, aXY);

    float dA, dB;
    vec2 pA = stereo4DTo2D(vA, zLayer, scl, dA);
    vec2 pB = stereo4DTo2D(vB, zLayer, scl, dB);

    float dEdge = sdSeg(p, pA, pB);
    float fw = max(fwidth(dEdge), 0.0018);
    float lineCore = smoothstep(fw * 2.1, 0.0, dEdge);
    float lineHalo = 0.28 * exp(-dEdge * 34.0);

    float vDist = min(length(p - pA), length(p - pB));
    float vertexHot = exp(-vDist * 44.0) * (0.28 + 0.65 * highFlare);

    float avgDepth = 0.5 * (dA + dB);
    float fog = exp(-avgDepth * 0.45);
    float wBlend = clamp(0.5 + 0.25 * (vA.w + vB.w), 0.0, 1.0);

    vec3 edgeCol = mix(vec3(0.28, 0.14, 0.92), vec3(0.10, 0.88, 1.0), wBlend);
    edgeCol = mix(edgeCol, vec3(0.92, 0.97, 1.0), lineCore * 0.65);

    acc += (edgeCol * (lineCore + lineHalo) + vec3(0.85, 0.95, 1.0) * vertexHot) * fog;
  }

  return acc;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

  float bass = pow(clamp(audioBass, 0.0, 1.0), 2.5) * uAudioGain;
  float med  = pow(clamp(audioMed,  0.0, 1.0), 2.5) * uAudioGain;
  float high = pow(clamp(audioHigh, 0.0, 1.0), 2.5) * uAudioGain;

  float tLoop = TIME * (TAU / 4.0) * uSpeed;
  float aXW = tLoop * (uRotXW + 0.55 * med);
  float aYZ = tLoop * 0.75 + 0.45;
  float aXY = tLoop * 0.25;
  float dynScale = uScale * (1.0 + 0.22 * bass);

  vec2 radDir = normalize(uv + vec2(1e-5));
  float disp = (0.004 + 0.006 * high) * length(uv);

  vec3 fgR = traceTesseract(uv + radDir * disp, aXW, aYZ, aXY, 0.0, dynScale, high);
  vec3 fgG = traceTesseract(uv,                 aXW, aYZ, aXY, 0.0, dynScale, high);
  vec3 fgB = traceTesseract(uv - radDir * disp, aXW, aYZ, aXY, 0.0, dynScale, high);
  vec3 fg = vec3(fgR.r, fgG.g, fgB.b);

  vec2 uvBack = uv * 0.86 + vec2(0.025 * cos(tLoop), 0.025 * sin(tLoop));
  vec3 bg = traceTesseract(uvBack, aXW + 0.4, aYZ - 0.35, aXY + 0.2, 0.85, dynScale * 0.92, high * 0.4);

  float interference = 0.78 + 0.22 * cos((length(fg) - length(bg)) * 2.5);
  vec3 col = (fg * interference + bg * 0.34) * (0.45 + 0.55 * uGlow);

  float gap = max(uCenterGap, 0.35);
  float centerSafe = smoothstep(gap - 0.04, gap + 0.08, length(uv));
  col *= centerSafe;

  col = (1.0 - exp(-col * 1.3));
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
