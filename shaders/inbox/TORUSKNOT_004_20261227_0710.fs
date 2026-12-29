/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] 3D parametric (p, q) torus knot neon tube with hexagonal lattice folding, cell-hash sparsity, and diagonal luminous phase wave.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uKnotP", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 7.0 },
    { "NAME": "uKnotQ", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 9.0 },
    { "NAME": "uTubeRadius", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.005, "MAX": 0.04 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.4, "MAX": 1.6 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float sdSeg2D(vec2 p, vec2 a, vec2 b) {
  vec2 pa = p - a;
  vec2 ba = b - a;
  float h = clamp(dot(pa, ba) / max(dot(ba, ba), 0.00001), 0.0, 1.0);
  return length(pa - ba * h);
}

vec3 rotXYZ(vec3 p, vec3 a) {
  float cx = cos(a.x); float sx = sin(a.x);
  p.yz = mat2(cx, -sx, sx, cx) * p.yz;
  float cy = cos(a.y); float sy = sin(a.y);
  p.xz = mat2(cy, -sy, sy, cy) * p.xz;
  float cz = cos(a.z); float sz = sin(a.z);
  p.xy = mat2(cz, -sz, sz, cz) * p.xy;
  return p;
}

float hexLatticeSpark(vec2 uv, float diagPhase) {
  vec2 r = vec2(1.0, 1.7320508);
  vec2 h = r * 0.5;
  vec2 p = uv * 7.5;
  vec2 a = mod(p, r) - h;
  vec2 b = mod(p - h, r) - h;
  vec2 gv = (dot(a, a) < dot(b, b)) ? a : b;
  vec2 id = p - gv;
  float cellHash = fract(sin(dot(id, vec2(127.1, 311.7))) * 43758.5453);
  float sparseMask = step(0.84, cellHash);
  float edgeDist = abs(max(abs(gv.x), dot(abs(gv), normalize(vec2(1.0, 1.7320508)))) - 0.48);
  float wave = pow(0.5 + 0.5 * sin((uv.x + uv.y) * 5.0 - diagPhase), 6.0);
  return exp(-edgeDist * 55.0) * sparseMask * wave;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopPhase = 6.2831853 * fract(TIME / 8.0) * max(floor(uSpeed * 2.0 + 0.5), 1.0);
  float midDrive = pow(clamp(max(uAudioMid, audioMed), 0.0, 1.0), 2.5);

  float kp = floor(uKnotP + 0.5);
  float kq = floor(uKnotQ + 0.5);
  vec3 rotAng = vec3(loopPhase, loopPhase * 0.5, loopPhase * 0.25);

  const int SEGMENTS = 40;
  float minDist = 1e4;
  float nearestZ = 0.0;
  float nearestT = 0.0;

  vec2 prev2D = vec2(0.0);
  float prevZ = 0.0;
  for (int i = 0; i <= SEGMENTS; i++) {
    float t = float(i) / float(SEGMENTS);
    float theta = t * 6.2831853;
    float rTorus = 0.55 + 0.24 * cos(kq * theta);
    vec3 knotPt = vec3(rTorus * cos(kp * theta), rTorus * sin(kp * theta), 0.26 * sin(kq * theta)) * uScale;
    vec3 rp = rotXYZ(knotPt, rotAng);
    float persp = 2.4 / max(2.4 - rp.z, 0.4);
    vec2 proj = rp.xy * persp * 0.55;
    if (i > 0) {
      float d = sdSeg2D(uv, prev2D, proj);
      if (d < minDist) {
        minDist = d;
        nearestZ = mix(prevZ, rp.z, 0.5);
        nearestT = t;
      }
    }
    prev2D = proj;
    prevZ = rp.z;
  }

  float diagWave = 0.5 + 0.5 * sin((uv.x + uv.y) * 4.5 - loopPhase * 2.0);
  float depthAtten = clamp(0.65 + 0.35 * nearestZ, 0.2, 1.25);
  float tubeCore = exp(-max(minDist - uTubeRadius * 0.45, 0.0) / max(uTubeRadius * 0.55, 0.002));
  float tubeHalo = exp(-minDist / max(uTubeRadius * 3.2, 0.01));
  float specBoost = pow(tubeCore, 3.0) * (0.8 + 1.8 * midDrive + 0.4 * diagWave);

  float hexAccent = hexLatticeSpark(uv, loopPhase * 2.0) * (0.45 + 0.9 * midDrive);

  vec3 cyanCol = vec3(0.06, 0.88, 1.0);
  vec3 violetCol = vec3(0.52, 0.18, 1.0);
  vec3 knotTone = mix(cyanCol, violetCol, 0.5 + 0.5 * sin(nearestT * 6.2831853 + loopPhase));

  vec3 col = knotTone * (tubeCore * 1.15 + tubeHalo * 0.42) * depthAtten;
  col += vec3(0.95, 0.98, 1.0) * specBoost * depthAtten;
  col += mix(cyanCol, vec3(0.85, 0.45, 1.0), diagWave) * hexAccent;
  col = (1.0 - exp(-col * 1.3));

  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);
  float rawAlpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  float alpha = uAlphaMode ? rawAlpha : 1.0;
  gl_FragColor = vec4(col, alpha);
}
