/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Nested 3D Platonic solids (outer icosahedron and counter-rotating inner octahedron) with multi-octave trigonometric domain warping, gradient-normalized iso-contour filaments, harmonic breathing, and diamond vertex flares.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uRotSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.008, "MIN": 0.002, "MAX": 0.025 },
    { "NAME": "uVertexFlare", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
#define PI 3.14159265359
#define TAU 6.28318530718

mat2 rot2(float a) {
  float c = cos(a);
  float s = sin(a);
  return mat2(c, -s, s, c);
}

vec3 icoVertex(int idx) {
  float phi = 1.61803398875;
  int grp = idx / 4;
  int sub = idx - grp * 4;
  float s1 = (sub < 2) ? 1.0 : -1.0;
  float s2 = (mod(float(sub), 2.0) < 0.5) ? 1.0 : -1.0;
  if (grp == 0) return normalize(vec3(0.0, s1, s2 * phi));
  if (grp == 1) return normalize(vec3(s1, s2 * phi, 0.0));
  return normalize(vec3(s2 * phi, 0.0, s1));
}

vec3 octVertex(int idx) {
  int axis = idx / 2;
  float s = (mod(float(idx), 2.0) < 0.5) ? 1.0 : -1.0;
  if (axis == 0) return vec3(s, 0.0, 0.0);
  if (axis == 1) return vec3(0.0, s, 0.0);
  return vec3(0.0, 0.0, s);
}

vec3 rot3D(vec3 p, float ax, float ay, float az) {
  p.yz = rot2(ax) * p.yz;
  p.xz = rot2(ay) * p.xz;
  p.xy = rot2(az) * p.xy;
  return p;
}

vec2 proj3D(vec3 p, float scaleR, out float depthW) {
  float persp = 2.6 / max(2.6 - p.z, 0.4);
  depthW = clamp(persp * 0.55, 0.25, 1.4);
  return p.xy * persp * scaleR;
}

float sdSegment(vec2 p, vec2 a, vec2 b) {
  vec2 pa = p - a;
  vec2 ba = b - a;
  float h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-6), 0.0, 1.0);
  return length(pa - ba * h);
}

float diamondFlare(vec2 d, float radius) {
  float m = (abs(d.x) + abs(d.y)) / max(radius, 1e-4);
  return exp(-m * 2.4) * smoothstep(2.2, 0.0, m);
}

vec2 trigDomainWarp(vec2 p, float t) {
  vec2 w = p;
  w += 0.045 * vec2(sin(p.y * 5.0 + t), cos(p.x * 5.0 - t));
  w += 0.022 * vec2(sin(w.y * 11.0 - t * 2.0), cos(w.x * 11.0 + t * 2.0));
  return w;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float lowB = max(pow(clamp(audioBass, 0.0, 1.0), 2.5), pow(clamp(uAudioLow, 0.0, 1.0), 2.5));
  float midB = max(pow(clamp(audioMed, 0.0, 1.0), 2.5), pow(clamp(uAudioMid, 0.0, 1.0), 2.5));
  float highB = max(pow(clamp(audioHigh, 0.0, 1.0), 2.5), pow(clamp(uAudioHigh, 0.0, 1.0), 2.5));

  float loop8 = mod(TIME, 8.0) / 8.0;
  float ang = loop8 * TAU * max(floor(uSpeed * uRotSpeed + 0.5), 1.0) + TIME * 0.1 * uSpeed;
  float breath = 1.0 + 0.08 * sin(loop8 * TAU * 2.0) + 0.12 * lowB;
  float aa = max(fwidth(uv.x) + fwidth(uv.y), 0.0018);

  vec3 col = vec3(0.0);
  float outerScale = 0.44 * uScale * breath;
  float innerScale = 0.24 * uScale * (1.0 + 0.18 * lowB);

  for (int i = 0; i < 12; i++) {
    vec3 vi = rot3D(icoVertex(i), ang * 0.5 + 0.35, ang, ang * 0.25);
    float dI;
    vec2 pI = proj3D(vi, outerScale, dI);
    float flare = diamondFlare(uv - pI, 0.032 * (0.7 + uVertexFlare + 1.2 * lowB));
    col += vec3(0.65, 0.95, 1.0) * flare * dI * (0.65 + 0.6 * highB);

    for (int j = 0; j < 12; j++) {
      if (j > i && dot(icoVertex(i), icoVertex(j)) > 0.3) {
        vec3 vj = rot3D(icoVertex(j), ang * 0.5 + 0.35, ang, ang * 0.25);
        float dJ;
        vec2 pJ = proj3D(vj, outerScale, dJ);
        float dEdge = sdSegment(uv, pI, pJ);
        float avgD = 0.5 * (dI + dJ);
        float line = smoothstep(uLineWidth + aa, uLineWidth * 0.18, dEdge);
        float halo = exp(-dEdge * 38.0) * 0.24 * uGlow;
        vec3 edgeTone = mix(vec3(0.1, 0.85, 1.0), vec3(0.45, 0.42, 1.0), 0.5 + 0.5 * sin(float(i + j) * 0.7));
        col += edgeTone * (line + halo) * avgD;
      }
    }
  }

  float innerAng = -ang * 1.5 - midB * 0.9 - lowB * 0.7;
  for (int i = 0; i < 6; i++) {
    vec3 vi = rot3D(octVertex(i), innerAng, innerAng * 0.7, -innerAng * 0.5);
    float dI;
    vec2 pI = proj3D(vi, innerScale, dI);
    for (int j = 0; j < 6; j++) {
      if (j > i && abs(dot(octVertex(i), octVertex(j))) < 0.1) {
        vec3 vj = rot3D(octVertex(j), innerAng, innerAng * 0.7, -innerAng * 0.5);
        float dJ;
        vec2 pJ = proj3D(vj, innerScale, dJ);
        float dEdge = sdSegment(uv, pI, pJ);
        float avgD = 0.5 * (dI + dJ);
        float line = smoothstep(uLineWidth * 0.85 + aa, uLineWidth * 0.12, dEdge);
        float halo = exp(-dEdge * 44.0) * 0.3 * uGlow;
        col += vec3(1.0, 0.35, 0.88) * (line + halo) * avgD;
      }
    }
  }

  vec2 wUV = trigDomainWarp(uv, loop8 * TAU);
  float isoField = sin(length(wUV) * 18.0 - loop8 * TAU * 2.0);
  float isoLine = smoothstep(0.08, 0.0, abs(isoField) / max(fwidth(isoField), 0.01));
  float ringDist = abs(length(uv) - 0.54 * uScale * breath);
  float orbital = smoothstep(0.004 + aa, 0.0005, ringDist) + exp(-ringDist * 48.0) * 0.25 * uGlow;
  col += vec3(0.22, 0.72, 1.0) * (orbital + isoLine * 0.12 * exp(-abs(length(uv) - 0.54 * uScale) * 7.0) * uGlow);

  col = (1.0 - exp(-col * 1.3));
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
