/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] An intertwined three-dimensional torus knot tube orbits smoothly in oblique perspective as high-intensity plasma beads race continuously along its coiled spine.",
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
vec3 knotPos(float s, float p, float q) {
  float r = 0.65 + 0.28 * cos(q * s);
  return vec3(r * cos(p * s), r * sin(p * s), -0.32 * sin(q * s));
}

float sdSegment(vec2 p, vec2 a, vec2 b) {
  vec2 pa = p - a, ba = b - a;
  float h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-5), 0.0, 1.0);
  return length(pa - ba * h);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  float midPulse = pow(clamp(uAudioMid + audioMed, 0.0, 1.0), 2.5);
  mat3 rot = mat3(cos(t * 0.7), 0.0, sin(t * 0.7), 0.0, 1.0, 0.0, -sin(t * 0.7), 0.0, cos(t * 0.7));
  float ax = 0.55;
  mat3 rotX = mat3(1.0, 0.0, 0.0, 0.0, cos(ax), -sin(ax), 0.0, sin(ax), cos(ax));
  mat3 fullRot = rotX * rot;
  vec3 col = vec3(0.0);
  vec2 prevScreen;
  float prevZ;
  for (int i = 0; i <= 40; i++) {
    float s = float(i) * (6.2831853 / 40.0);
    vec3 p3d = knotPos(s, uKnotP, uKnotQ) * uScale;
    p3d = fullRot * p3d;
    p3d.z += 2.2;
    vec2 screenP = p3d.xy / p3d.z;
    if (i > 0) {
      float d = sdSegment(uv, prevScreen, screenP);
      float zAvg = (p3d.z + prevZ) * 0.5;
      float depthShade = 1.0 / (zAvg * zAvg * 0.45);
      float aa = max(fwidth(d), 0.001);
      float tube = smoothstep(uTubeRadius + aa, uTubeRadius * 0.2, d);
      float bead = exp(-fract(s * 0.5 - t * 1.5) * 6.0) * (2.0 + midPulse * 3.0);
      vec3 neon = mix(vec3(0.0, 0.8, 1.0), vec3(0.7, 0.1, 1.0), sin(s * 2.0) * 0.5 + 0.5);
      neon += vec3(1.0) * (tube * bead * 0.4);
      col += neon * (tube * 1.5 + exp(-d * 24.0) * 0.3) * depthShade;
    }
    prevScreen = screenP;
    prevZ = p3d.z;
  }
  col = col / (col + vec3(1.0));
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
