/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] 4D tesseract hypercube undergoing XW/YZ Clifford double rotation projected stereographically around a clean center logo safe zone with 2.5D analytical SDF surface normals, orbiting 3D point light, and Fresnel rim highlights.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.15, "MIN": 0.5, "MAX": 2.2 },
    { "NAME": "uRotXW", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.35, "MAX": 0.68 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
#define PI 3.14159265359
#define TAU 6.28318530718

mat2 rot2(float a) {
  float c = cos(a);
  float s = sin(a);
  return mat2(c, -s, s, c);
}

vec4 rotate4D(vec4 v, float angXW, float angYZ, float angXZ) {
  v.xw = rot2(angXW) * v.xw;
  v.yz = rot2(angYZ) * v.yz;
  v.xz = rot2(angXZ) * v.xz;
  return v;
}

vec2 project4Dto2D(vec4 p4, float scaleFactor, out float depthWeight) {
  float wPersp = 2.65 / max(2.65 - p4.w, 0.45);
  vec3 p3 = p4.xyz * wPersp;
  float zPersp = 2.85 / max(2.85 - p3.z, 0.5);
  depthWeight = clamp(0.45 * wPersp * zPersp, 0.2, 1.45);
  return p3.xy * zPersp * 0.42 * scaleFactor;
}

vec3 edgeClosest(vec2 p, vec2 a, vec2 b) {
  vec2 pa = p - a;
  vec2 ba = b - a;
  float h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-6), 0.0, 1.0);
  vec2 d = pa - ba * h;
  return vec3(length(d), d.x, d.y);
}

vec3 tesseractPalette(float wCoord) {
  vec3 cOuter = vec3(0.18, 0.85, 1.0);
  vec3 cMid = vec3(0.42, 0.35, 1.0);
  vec3 cInner = vec3(1.0, 0.28, 0.78);
  float m = clamp(0.5 + 0.5 * wCoord, 0.0, 1.0);
  return mix(mix(cOuter, cMid, smoothstep(0.0, 0.55, m)), cInner, smoothstep(0.45, 1.0, m));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float bass = pow(clamp(audioBass, 0.0, 1.0), 2.5) * uAudioGain;
  float med = pow(clamp(audioMed, 0.0, 1.0), 2.5) * uAudioGain;
  float high = pow(clamp(audioHigh, 0.0, 1.0), 2.5) * uAudioGain;

  float loop8 = mod(TIME, 8.0) / 8.0;
  float angBase = loop8 * TAU * max(floor(uSpeed * 2.0 + 0.5), 1.0) + TIME * 0.1 * uSpeed;
  float angXW = angBase * max(uRotXW, 0.2) + med * 0.85;
  float angYZ = angBase + 0.35 * sin(angBase);
  float angXZ = 0.4 * sin(loop8 * TAU);

  float scalePulse = uScale * (1.0 + 0.16 * bass);
  float safeGap = max(uCenterGap, 0.35);
  float rUV = length(uv);
  float centerMask = smoothstep(safeGap - 0.06, safeGap + 0.08, rUV);

  vec3 lightPos = vec3(0.95 * cos(loop8 * TAU), 0.95 * sin(loop8 * TAU), 1.1);
  vec3 viewDir = vec3(0.0, 0.0, 1.0);
  float aa = max(fwidth(uv.x) + fwidth(uv.y), 0.0018);

  const int EDGES = 32;
  vec3 col = vec3(0.0);
  float minDist = 10.0;
  vec2 bestGrad = vec2(0.0, 1.0);
  float bestW = 0.0;
  float bestDepth = 1.0;

  for (int e = 0; e < EDGES; e++) {
    int axis = e / 8;
    int rem = e - axis * 8;
    float b0 = mod(float(rem), 2.0) * 2.0 - 1.0;
    float b1 = mod(floor(float(rem) * 0.5), 2.0) * 2.0 - 1.0;
    float b2 = mod(floor(float(rem) * 0.25), 2.0) * 2.0 - 1.0;

    vec4 vA = vec4(0.0);
    vec4 vB = vec4(0.0);
    if (axis == 0) {
      vA = vec4(-1.0, b0, b1, b2);
      vB = vec4(1.0, b0, b1, b2);
    } else if (axis == 1) {
      vA = vec4(b0, -1.0, b1, b2);
      vB = vec4(b0, 1.0, b1, b2);
    } else if (axis == 2) {
      vA = vec4(b0, b1, -1.0, b2);
      vB = vec4(b0, b1, 1.0, b2);
    } else {
      vA = vec4(b0, b1, b2, -1.0);
      vB = vec4(b0, b1, b2, 1.0);
    }

    vec4 rA = rotate4D(vA, angXW, angYZ, angXZ);
    vec4 rB = rotate4D(vB, angXW, angYZ, angXZ);

    float dA; float dB;
    vec2 pA = project4Dto2D(rA, scalePulse, dA);
    vec2 pB = project4Dto2D(rB, scalePulse, dB);

    vec3 edgeInfo = edgeClosest(uv, pA, pB);
    float distE = edgeInfo.x;
    float avgDepth = 0.5 * (dA + dB);
    float avgW = 0.5 * (rA.w + rB.w);
    vec3 edgeTone = tesseractPalette(avgW);

    float core = smoothstep(0.0065 + aa, 0.0008, distE);
    float halo = exp(-distE * (28.0 - 9.0 * bass)) * 0.26 * uGlow;
    col += edgeTone * (core * 1.15 + halo) * avgDepth;

    float vDistA = length(uv - pA);
    float vDistB = length(uv - pB);
    float vFlare = (exp(-vDistA * 46.0) + exp(-vDistB * 46.0)) * (0.22 + 0.85 * high);
    col += mix(edgeTone, vec3(1.0), 0.55) * vFlare * avgDepth;

    if (distE < minDist) {
      minDist = distE;
      bestGrad = edgeInfo.yz / max(distE, 1e-4);
      bestW = avgW;
      bestDepth = avgDepth;
    }
  }

  float tubeU = clamp(minDist / 0.04, 0.0, 1.0);
  vec3 normal25D = normalize(vec3(bestGrad * sin(tubeU * PI * 0.5), max(cos(tubeU * PI * 0.5), 0.14)));
  vec3 L = normalize(lightPos - vec3(uv, bestDepth * 0.35));
  vec3 H = normalize(L + viewDir);
  float diff = max(dot(normal25D, L), 0.0);
  float spec = pow(max(dot(normal25D, H), 0.0), 40.0);
  float fresnel = pow(1.0 - max(dot(normal25D, viewDir), 0.0), 3.0);
  float rimMask = exp(-minDist * 30.0);

  col += tesseractPalette(bestW) * (diff * 0.3 + fresnel * (0.65 + 0.7 * high) + spec * (1.1 + 0.9 * bass)) * rimMask * uGlow;
  col *= centerMask;

  col = (1.0 - exp(-col * 1.3));
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
