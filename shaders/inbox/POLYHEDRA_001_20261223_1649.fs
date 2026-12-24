/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Nested Polyhedra Laser Wireframe Overlay",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 2.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.003, "MAX": 0.05 },
    { "NAME": "uRotSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.004, "MIN": 0.001, "MAX": 0.015 },
    { "NAME": "uVertexFlare", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

float sdSegment(vec2 p, vec2 a, vec2 b) {
  vec2 pa = p - a, ba = b - a;
  float h = clamp(dot(pa, ba) / dot(ba, ba), 0.0, 1.0);
  return length(pa - ba * h);
}

mat3 rotateXYZ(vec3 r) {
  vec3 c = cos(r), s = sin(r);
  mat3 rx = mat3(1, 0, 0, 0, c.x, -s.x, 0, s.x, c.x);
  mat3 ry = mat3(c.y, 0, s.y, 0, 1, 0, -s.y, 0, c.y);
  mat3 rz = mat3(c.z, -s.z, 0, s.z, c.z, 0, 0, 0, 1);
  return rz * ry * rx;
}

vec2 projectVertex(vec3 v, mat3 m, float sc, out float z) {
  vec3 p = m * v * sc;
  p.z += 2.8;
  z = p.z;
  return (p.xy / p.z);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  float kick = shapeAudio(uAudioLow);
  float hiEdge = shapeAudio(uAudioHigh);
  
  mat3 rotOuter = rotateXYZ(vec3(tLoop * 1.0 * uRotSpeed, tLoop * 0.7 * uRotSpeed, tLoop * 0.5 * uRotSpeed));
  mat3 rotInner = rotateXYZ(vec3(-tLoop * 1.4 * uRotSpeed, -tLoop * 0.9 * uRotSpeed, tLoop * 1.1 * uRotSpeed));
  
  vec3 col = vec3(0.0);
  
  // Inner Octahedron (6 vertices, 12 edges)
  vec3 octVerts[6];
  octVerts[0] = vec3(1, 0, 0); octVerts[1] = vec3(-1, 0, 0);
  octVerts[2] = vec3(0, 1, 0); octVerts[3] = vec3(0, -1, 0);
  octVerts[4] = vec3(0, 0, 1); octVerts[5] = vec3(0, 0, -1);
  
  vec2 octP[6];
  float octZ[6];
  for (int i = 0; i < 6; i++) {
    octP[i] = projectVertex(octVerts[i], rotInner, 0.55 * uScale * (1.0 + kick * 0.1), octZ[i]);
    float flareDist = length(uv - octP[i]);
    col += (uVertexFlare * 0.002 / (flareDist + 0.003)) * vec3(1.0, 0.4, 0.9);
  }
  
  // Render Octahedron Edges (12 edges)
  for (int i = 0; i < 6; i++) {
    for (int j = i + 1; j < 6; j++) {
      if ((i == 0 && j == 1) || (i == 2 && j == 3) || (i == 4 && j == 5)) continue;
      float d = sdSegment(uv, octP[i], octP[j]);
      float dAa = abs(d) / max(fwidth(d), 1e-4);
      float lineC = smoothstep(1.5, 0.0, dAa);
      float glow = uGlow / (d + 0.008);
      col += (lineC * 1.5 + glow) * vec3(1.0, 0.25, 0.7);
    }
  }
  
  // Outer Orbital Ring
  float dRing = abs(length(uv) - 0.42 * uScale);
  col += (smoothstep(0.003, 0.0, dRing) + (uGlow * 0.6) / (dRing + 0.01)) * vec3(0.2, 0.8, 1.0);
  
  col = col / (col + vec3(1.0));
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
