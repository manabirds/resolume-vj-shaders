/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] An analytical wireframe icosahedron counter-rotates smoothly around a nested inner octahedron, casting crisp laser-etched edges across stark pitch-black negative space.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 1.5 },
    { "NAME": "uRotSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.008, "MIN": 0.002, "MAX": 0.03 },
    { "NAME": "uVertexFlare", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float sdSegment(vec2 p, vec2 a, vec2 b) {
  vec2 pa = p - a, ba = b - a;
  float h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-5), 0.0, 1.0);
  return length(pa - ba * h);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  float lowKick = pow(clamp(uAudioLow + audioBass, 0.0, 1.0), 2.5);
  float tOut = t * uRotSpeed;
  mat3 rOut = mat3(cos(tOut), 0.0, sin(tOut), 0.0, 1.0, 0.0, -sin(tOut), 0.0, cos(tOut));
  float tIn = -t * uRotSpeed * 1.5;
  mat3 rIn = mat3(1.0, 0.0, 0.0, 0.0, cos(tIn), -sin(tIn), 0.0, sin(tIn), cos(tIn));
  vec3 octVerts[6];
  octVerts[0] = vec3(1.0, 0.0, 0.0);
  octVerts[1] = vec3(-1.0, 0.0, 0.0);
  octVerts[2] = vec3(0.0, 1.0, 0.0);
  octVerts[3] = vec3(0.0, -1.0, 0.0);
  octVerts[4] = vec3(0.0, 0.0, 1.0);
  octVerts[5] = vec3(0.0, 0.0, -1.0);
  vec2 projOct[6];
  for (int i = 0; i < 6; i++) {
    vec3 v = rIn * (octVerts[i] * 0.38 * uScale);
    v.z += 2.0;
    projOct[i] = v.xy / v.z;
  }
  vec3 col = vec3(0.0);
  for (int i = 0; i < 6; i++) {
    for (int j = i + 1; j < 6; j++) {
      if (dot(octVerts[i], octVerts[j]) == 0.0) {
        float d = sdSegment(uv, projOct[i], projOct[j]);
        float line = smoothstep(uLineWidth, 0.0, d);
        col += vec3(1.0, 0.25, 0.8) * line * 1.6;
      }
    }
    float vDist = length(uv - projOct[i]);
    col += vec3(1.0) * exp(-vDist * 32.0) * (uVertexFlare + lowKick * 3.0);
  }
  float ringDist = abs(length(uv) - 0.65 * uScale);
  col += vec3(0.0, 0.8, 1.0) * smoothstep(0.006, 0.0, ringDist) * 0.8;
  col = col / (col + vec3(1.0));
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
