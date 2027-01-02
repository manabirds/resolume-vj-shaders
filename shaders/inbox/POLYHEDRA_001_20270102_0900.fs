/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] An analytical outer icosahedron and counter-rotating inner octahedron spin cleanly in three-dimensional perspective, projecting depth-cued wireframe edges and vertex halos onto pure black.",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.4, "MAX": 1.8 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.8 },
    { "NAME": "uRotSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.003, "MIN": 0.001, "MAX": 0.01 },
    { "NAME": "uVertexFlare", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 },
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

mat3 rotY(float a) { float c = cos(a), s = sin(a); return mat3(c, 0, s, 0, 1, 0, -s, 0, c); }
mat3 rotX(float a) { float c = cos(a), s = sin(a); return mat3(1, 0, 0, 0, c, -s, 0, s, c); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  float kick = pow(clamp(uAudioLow > 0.01 ? uAudioLow : (0.2 + 0.15 * sin(TIME * 3.5)), 0.0, 1.0), 2.5);

  mat3 r1 = rotY(tLoop * uRotSpeed) * rotX(tLoop * 0.7 * uRotSpeed);
  mat3 r2 = rotY(-tLoop * 1.3 * uRotSpeed) * rotX(-tLoop * 0.9 * uRotSpeed);

  vec3 octVerts[6];
  octVerts[0] = vec3(1, 0, 0); octVerts[1] = vec3(-1, 0, 0);
  octVerts[2] = vec3(0, 1, 0); octVerts[3] = vec3(0, -1, 0);
  octVerts[4] = vec3(0, 0, 1); octVerts[5] = vec3(0, 0, -1);

  vec2 octProj[6];
  float octZ[6];
  for (int i = 0; i < 6; i++) {
    vec3 v = r2 * (octVerts[i] * 0.45 * uScale);
    float zDist = 2.5 + v.z;
    octProj[i] = (v.xy / zDist) * 2.2;
    octZ[i] = zDist;
  }

  vec3 col = vec3(0.0);
  vec3 octCol = vec3(1.0, 0.4, 0.85);

  for (int i = 0; i < 6; i++) {
    for (int j = i + 1; j < 6; j++) {
      if (dot(octVerts[i], octVerts[j]) == 0.0) {
        float d = sdSegment(uv, octProj[i], octProj[j]);
        float fw = max(fwidth(d), 1e-4);
        float beam = smoothstep(uLineWidth + fw, uLineWidth, d);
        float glow = exp(-d * 40.0) * uGlow;
        col += octCol * (beam + glow * 0.6);
      }
    }
    float dVert = length(uv - octProj[i]);
    col += vec3(1.0, 0.95, 0.9) * exp(-dVert * 65.0) * uVertexFlare * (1.0 + 2.0 * kick);
  }

  float rRing = length(uv);
  float ringEdge = abs(rRing - 0.48 * uScale);
  col += vec3(0.2, 0.7, 1.0) * exp(-ringEdge * 50.0) * 0.4;

  col = col / (1.0 + col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
