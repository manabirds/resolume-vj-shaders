/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Nested 3D Laser Polyhedra Overlay [Layer3 / Blend: Add or Screen]",
  "TYPE": "SOURCE",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 2.0 },
    { "NAME": "uRotSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.003, "MIN": 0.001, "MAX": 0.015 },
    { "NAME": "uVertexFlare", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

mat3 getRot(vec3 ang) {
  vec3 c = cos(ang), s = sin(ang);
  return mat3(
    c.y*c.z, -c.y*s.z, s.y,
    c.x*s.z + s.x*s.y*c.z, c.x*c.z - s.x*s.y*s.z, -s.x*c.y,
    s.x*s.z - c.x*s.y*c.z, s.x*c.z + c.x*s.y*s.z, c.x*c.y
  );
}

float sdSeg(vec2 p, vec2 a, vec2 b) {
  vec2 pa = p - a, ba = b - a;
  float h = clamp(dot(pa, ba) / dot(ba, ba), 0.0, 1.0);
  return length(pa - ba * h);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.785398163;
  float kick = shapeAudio(uAudioLow);

  mat3 r1 = getRot(vec3(t * uRotSpeed * 0.6, t * uRotSpeed * 0.85, t * 0.3));
  mat3 r2 = getRot(vec3(-t * uRotSpeed * 0.9, -t * uRotSpeed * 0.5, t * 0.4 + kick * 0.8));

  vec3 col = vec3(0.0);
  vec3 octV[6];
  octV[0] = vec3( 1.0,  0.0,  0.0);
  octV[1] = vec3(-1.0,  0.0,  0.0);
  octV[2] = vec3( 0.0,  1.0,  0.0);
  octV[3] = vec3( 0.0, -1.0,  0.0);
  octV[4] = vec3( 0.0,  0.0,  1.0);
  octV[5] = vec3( 0.0,  0.0, -1.0);

  vec2 pProj[6];
  for (int i = 0; i < 6; ++i) {
    vec3 v = r2 * (octV[i] * 0.55 * uScale);
    pProj[i] = v.xy / (v.z + 3.2);
    float dPt = length(uv - pProj[i]);
    float flare = (uLineWidth * 3.0) / max(dPt, 0.001) * (uVertexFlare + kick * 2.0);
    col += vec3(1.0, 0.3, 0.8) * flare * 0.15;
  }

  ivec2 edges[12];
  edges[0] = ivec2(0,2); edges[1] = ivec2(0,3); edges[2] = ivec2(0,4); edges[3] = ivec2(0,5);
  edges[4] = ivec2(1,2); edges[5] = ivec2(1,3); edges[6] = ivec2(1,4); edges[7] = ivec2(1,5);
  edges[8] = ivec2(2,4); edges[9] = ivec2(2,5); edges[10] = ivec2(3,4); edges[11] = ivec2(3,5);

  for (int i = 0; i < 12; ++i) {
    float d = sdSeg(uv, pProj[edges[i].x], pProj[edges[i].y]);
    float fw = max(fwidth(d), 1e-4);
    float lineAlpha = smoothstep(fw + uLineWidth, 0.0, d);
    float glow = uLineWidth / max(d, 0.002) * uGlow;
    col += vec3(0.0, 0.9, 1.0) * (lineAlpha + glow * 0.3);
  }

  float ringD = abs(length(uv) - 0.65 * uScale);
  col += vec3(0.2, 0.6, 1.0) * (uLineWidth * 0.8 / max(ringD, 0.002));

  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);
  float a = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, a);
}
