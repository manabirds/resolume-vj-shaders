/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A sleek 3D parametric torus knot weaves smoothly over pure black darkness, glowing with crisp depth-sorted Fresnel rim shading as vivid pulse packets race continuously around its intertwined neon loops.",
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
#define TWO_PI 6.28318530718

mat3 rotX(float a) { float c = cos(a), s = sin(a); return mat3(1.0, 0.0, 0.0, 0.0, c, -s, 0.0, s, c); }
mat3 rotY(float a) { float c = cos(a), s = sin(a); return mat3(c, 0.0, s, 0.0, 1.0, 0.0, -s, 0.0, c); }
mat3 rotZ(float a) { float c = cos(a), s = sin(a); return mat3(c, -s, 0.0, s, c, 0.0, 0.0, 0.0, 1.0); }

vec3 getKnotPoint(float t, float p, float q, float sc) {
  float r = 0.55 + 0.22 * cos(q * t);
  return vec3(r * cos(p * t), r * sin(p * t), -0.28 * sin(q * t)) * sc;
}

float sdSeg(vec2 p, vec2 a, vec2 b, out float h) {
  vec2 pa = p - a, ba = b - a;
  h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-5), 0.0, 1.0);
  return length(pa - ba * h);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopT = mod(TIME * uSpeed, 8.0) * (TWO_PI / 8.0);
  mat3 rot = rotY(loopT * 0.7) * rotX(loopT * 0.5) * rotZ(loopT * 0.3);

  float kick = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
  vec3 col = vec3(0.0);
  float minD = 999.0;
  float bestZ = -999.0;
  float bestProgress = 0.0;

  const int SEGS = 40;
  float dt = TWO_PI / float(SEGS);

  vec3 p0 = rot * getKnotPoint(0.0, uKnotP, uKnotQ, uScale);
  vec2 proj0 = (p0.xy / (p0.z + 2.4)) * 1.8;

  for (int i = 0; i < SEGS; i++) {
    float t = float(i + 1) * dt;
    vec3 p1 = rot * getKnotPoint(t, uKnotP, uKnotQ, uScale);
    vec2 proj1 = (p1.xy / (p1.z + 2.4)) * 1.8;
    
    float h;
    float d = sdSeg(uv, proj0, proj1, h);
    float curZ = mix(p0.z, p1.z, h);

    if (d < minD || (abs(d - minD) < 0.005 && curZ > bestZ)) {
      minD = d;
      bestZ = curZ;
      bestProgress = (float(i) + h) / float(SEGS);
    }
    proj0 = proj1;
    p0 = p1;
  }

  float zWeight = clamp((bestZ + 1.0) * 0.6 + 0.4, 0.2, 1.2);
  float core = smoothstep(uTubeRadius, 0.0, minD);
  float glow = 0.006 / (minD * minD + 0.0003);

  float pulse = fract(bestProgress * 3.0 - loopT * 1.2);
  float pulseLight = pow(pulse, 8.0) * (1.5 + 4.0 * kick);

  vec3 neonCyan = vec3(0.0, 0.9, 1.0);
  vec3 royalViolet = vec3(0.65, 0.15, 1.0);
  vec3 baseTone = mix(royalViolet, neonCyan, sin(bestProgress * TWO_PI + loopT) * 0.5 + 0.5);

  col = (core * vec3(1.0) + glow * baseTone + pulseLight * vec3(0.9, 0.95, 1.0)) * zWeight;
  col = col / (1.0 + col);

  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = 1.0;
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  }
  gl_FragColor = vec4(col, alpha);
}
