/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] An intricate three-dimensional torus knot tube hovers off-center in pitch blackness, pulsing with bright chaser arcs that race along its glossy braided coils as it slowly precesses.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uKnotP", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 7.0 },
    { "NAME": "uKnotQ", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 9.0 },
    { "NAME": "uTubeRadius", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.005, "MAX": 0.04 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.4, "MAX": 1.6 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
mat3 rotX(float a) { float c = cos(a), s = sin(a); return mat3(1,0,0, 0,c,-s, 0,s,c); }
mat3 rotY(float a) { float c = cos(a), s = sin(a); return mat3(c,0,s, 0,1,0, -s,0,c); }
mat3 rotZ(float a) { float c = cos(a), s = sin(a); return mat3(c,-s,0, s,c,0, 0,0,1); }

vec3 knotSample(float t, float p, float q) {
  float r = 0.55 + 0.25 * cos(q * t);
  return vec3(r * cos(p * t), r * sin(p * t), -0.35 * sin(q * t));
}

float sdSeg(vec2 p, vec2 a, vec2 b) {
  vec2 pa = p - a, ba = b - a;
  float h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-5), 0.0, 1.0);
  return length(pa - ba * h);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv -= vec2(0.08, -0.04);
  float midAudio = pow(clamp(max(uAudioMid, audioMed), 0.0, 1.0), 2.5);

  float tLoop = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  mat3 R = rotZ(tLoop * 0.4) * rotY(tLoop * 0.7) * rotX(tLoop * 0.5);

  vec3 col = vec3(0.0);
  float minD = 999.0;
  float bestZ = 0.0;
  float bestU = 0.0;

  const int SEGS = 40;
  float prevT = 0.0;
  vec3 prevP3 = R * knotSample(prevT, uKnotP, uKnotQ) * uScale;
  vec2 prevP2 = prevP3.xy / (1.5 - prevP3.z * 0.4);

  for (int i = 1; i <= SEGS; i++) {
    float currT = float(i) * 6.2831853 / float(SEGS);
    vec3 currP3 = R * knotSample(currT, uKnotP, uKnotQ) * uScale;
    vec2 currP2 = currP3.xy / (1.5 - currP3.z * 0.4);

    float d = sdSeg(uv, prevP2, currP2);
    if (d < minD) {
      minD = d;
      bestZ = (prevP3.z + currP3.z) * 0.5;
      bestU = currT / 6.2831853;
    }
    prevP2 = currP2;
  }

  float tube = smoothstep(uTubeRadius, 0.0, minD);
  float glow = exp(-minD * 45.0);
  float chaser = pow(sin((bestU - tLoop * 0.3) * 6.28318) * 0.5 + 0.5, 8.0);

  vec3 baseCol = 0.5 + 0.5 * cos(vec3(0.0, 0.33, 0.67) * 6.283 + bestU * 2.0 + hueShift * 6.283);
  vec3 specCol = vec3(0.9, 0.95, 1.0) * (1.0 + midAudio * 2.5);

  float zAtten = clamp((bestZ + 0.6) / 1.2, 0.2, 1.0);
  col = (baseCol * glow * 1.5 + specCol * tube * 2.0 + specCol * chaser * glow * 3.0) * zAtten;

  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
