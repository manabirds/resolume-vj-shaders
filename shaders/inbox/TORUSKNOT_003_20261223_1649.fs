/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] 3D Parametric Torus Knot Neon Tube",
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
float segDist(vec2 p, vec2 a, vec2 b) {
  vec2 pa = p - a, ba = b - a;
  float h = clamp(dot(pa, ba) / dot(ba, ba), 0.0, 1.0);
  return length(pa - ba * h);
}

vec3 knotPoint(float phi, float p, float q, float scale) {
  float r = (0.55 + 0.3 * cos(q * phi)) * scale;
  return vec3(r * cos(p * phi), r * sin(p * phi), -0.35 * sin(q * phi) * scale);
}

vec2 project3D(vec3 pt, mat3 rot) {
  vec3 rPt = rot * pt;
  float distCam = 2.4;
  return (rPt.xy * distCam) / (distCam - rPt.z);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = (mod(TIME * uSpeed, 8.0) / 8.0) * 6.2831853;
  float midReact = pow(clamp(uAudioMid, 0.0, 1.0), 2.5) + pow(clamp(audioMed, 0.0, 1.0), 2.5) * 0.7;

  // 3-axis rotation matrix
  float cx = cos(t * 0.7), sx = sin(t * 0.7);
  float cy = cos(t * 0.5), sy = sin(t * 0.5);
  mat3 rot = mat3(cy, 0.0, sy, 0.0, 1.0, 0.0, -sy, 0.0, cy) * mat3(1.0, 0.0, 0.0, 0.0, cx, -sx, 0.0, sx, cx);

  float minDist = 1e5;
  float minZ = 0.0;
  const int SAMPLES = 40;
  float stepPhi = 6.2831853 / float(SAMPLES);

  vec3 prevP3 = knotPoint(0.0, uKnotP, uKnotQ, uScale);
  vec2 prevP2 = project3D(prevP3, rot);

  for (int i = 1; i <= SAMPLES; i++) {
    float phi = float(i) * stepPhi;
    vec3 curP3 = knotPoint(phi, uKnotP, uKnotQ, uScale);
    vec2 curP2 = project3D(curP3, rot);
    float d = segDist(uv, prevP2, curP2);
    if (d < minDist) {
      minDist = d;
      minZ = (rot * curP3).z;
    }
    prevP2 = curP2;
  }

  float depthLuma = clamp((minZ + 0.8) / 1.6, 0.25, 1.0);
  float glow = (uTubeRadius * (1.0 + midReact * 0.8)) / (minDist + 0.002);
  vec3 tubeCol = mix(vec3(0.0, 0.9, 1.0), vec3(0.85, 0.2, 1.0), sin(minZ * 4.0 + t) * 0.5 + 0.5);
  tubeCol += vec3(1.0) * pow(clamp(1.0 - minDist / uTubeRadius, 0.0, 1.0), 4.0) * (1.0 + midReact * 1.5);

  vec3 col = tubeCol * glow * depthLuma;
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = 1.0;
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  }
  gl_FragColor = vec4(col, alpha);
}
