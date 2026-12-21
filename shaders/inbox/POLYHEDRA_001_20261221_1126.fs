/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Nested 3D laser polyhedra overlay [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 1.5 },
    { "NAME": "uRotSpeed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 4.0 },
    { "NAME": "uVertexFlare", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float sdSegment(vec2 p, vec2 a, vec2 b) {
  vec2 pa = p - a, ba = b - a;
  float h = clamp(dot(pa, ba) / dot(ba, ba), 0.0, 1.0);
  return length(pa - ba * h);
}

vec3 rot3D(vec3 p, vec3 a) {
  vec3 c = cos(a), s = sin(a);
  mat3 rx = mat3(1.0, 0.0, 0.0, 0.0, c.x, -s.x, 0.0, s.x, c.x);
  mat3 ry = mat3(c.y, 0.0, s.y, 0.0, 1.0, 0.0, -s.y, 0.0, c.y);
  mat3 rz = mat3(c.z, -s.z, 0.0, s.z, c.z, 0.0, 0.0, 0.0, 1.0);
  return rz * ry * rx * p;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv /= max(uScale, 0.1);
  float kick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  float t = mod(TIME * uSpeed, 8.0) * 0.785398;
  
  vec3 col = vec3(0.0);
  vec3 ang1 = vec3(t * 0.7 * uRotSpeed, t * uRotSpeed, t * 0.3);
  vec3 ang2 = vec3(-t * uRotSpeed * 1.3, -t * 0.5, t * 0.8);
  
  vec3 oct[6];
  oct[0] = vec3(1.0, 0.0, 0.0);  oct[1] = vec3(-1.0, 0.0, 0.0);
  oct[2] = vec3(0.0, 1.0, 0.0);  oct[3] = vec3(0.0, -1.0, 0.0);
  oct[4] = vec3(0.0, 0.0, 1.0);  oct[5] = vec3(0.0, 0.0, -1.0);
  
  vec2 pOct[6];
  for (int i = 0; i < 6; i++) {
    vec3 v = rot3D(oct[i] * (0.35 + kick * 0.05), ang2);
    float z = v.z + 2.0;
    pOct[i] = v.xy * (1.8 / z);
    float dDot = length(uv - pOct[i]);
    col += vec3(1.0, 0.4, 0.9) * exp(-dDot * 40.0) * uVertexFlare * (1.2 + kick * 2.0);
  }
  
  for (int i = 0; i < 4; i++) {
    int a = i, b = (i + 1) % 4;
    float d = sdSegment(uv, pOct[a], pOct[b]);
    col += vec3(1.0, 0.2, 0.7) * smoothstep(uLineWidth * 0.003, 0.0, d) * uGlow;
    d = sdSegment(uv, pOct[4], pOct[i]);
    col += vec3(0.8, 0.2, 1.0) * smoothstep(uLineWidth * 0.003, 0.0, d) * uGlow;
    d = sdSegment(uv, pOct[5], pOct[i]);
    col += vec3(0.8, 0.2, 1.0) * smoothstep(uLineWidth * 0.003, 0.0, d) * uGlow;
  }
  
  float ring = abs(length(uv) - 0.48) / max(fwidth(length(uv)), 1e-4);
  col += vec3(0.2, 0.8, 1.0) * smoothstep(1.5, 0.0, ring) * 0.5;
  
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
