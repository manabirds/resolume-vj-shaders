/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] An analytical wireframe icosahedron and counter-rotating inner octahedron spin cleanly around each other in pitch-black space, sketching razor-sharp laser edges ignited by bright vertex flares at every projection pass.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.4, "MAX": 2.2 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 2.0 },
    { "NAME": "uRotSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.002, "MIN": 0.0005, "MAX": 0.01 },
    { "NAME": "uVertexFlare", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
mat3 rot3D(vec3 a) {
  vec3 c = cos(a), s = sin(a);
  return mat3(
    c.y*c.z, -c.y*s.z, s.y,
    c.x*s.z + s.x*s.y*c.z, c.x*c.z - s.x*s.y*s.z, -s.x*c.y,
    s.x*s.z - c.x*s.y*c.z, s.x*c.z + c.x*s.y*s.z, c.x*c.y
  );
}

float sdSegLine(vec2 p, vec2 a, vec2 b) {
  vec2 pa = p - a, ba = b - a;
  float h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-5), 0.0, 1.0);
  return length(pa - ba * h);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  float kick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);

  mat3 rotOuter = rot3D(vec3(t * 0.45 * uRotSpeed, t * 0.65 * uRotSpeed, t * 0.25));
  mat3 rotInner = rot3D(vec3(-t * 0.85 * uRotSpeed, -t * 0.55 * uRotSpeed, t * 0.4));

  // Golden ratio vertices for Icosahedron
  float phi = 1.61803398875;
  vec3 vIco[12];
  vIco[0]=vec3(-1.0, phi, 0.0); vIco[1]=vec3( 1.0, phi, 0.0); vIco[2]=vec3(-1.0,-phi, 0.0); vIco[3]=vec3( 1.0,-phi, 0.0);
  vIco[4]=vec3(0.0,-1.0, phi); vIco[5]=vec3(0.0, 1.0, phi); vIco[6]=vec3(0.0,-1.0,-phi); vIco[7]=vec3(0.0, 1.0,-phi);
  vIco[8]=vec3( phi, 0.0,-1.0); vIco[9]=vec3( phi, 0.0, 1.0); vIco[10]=vec3(-phi, 0.0,-1.0); vIco[11]=vec3(-phi, 0.0, 1.0);

  vec2 pIco[12];
  float zIco[12];
  for (int i = 0; i < 12; i++) {
    vec3 v = rotOuter * normalize(vIco[i]) * (uScale * 0.8);
    zIco[i] = v.z;
    pIco[i] = (v.xy / (v.z + 2.5)) * 1.8;
  }

  vec3 vOct[6];
  vOct[0]=vec3(1.0,0.0,0.0); vOct[1]=vec3(-1.0,0.0,0.0);
  vOct[2]=vec3(0.0,1.0,0.0); vOct[3]=vec3(0.0,-1.0,0.0);
  vOct[4]=vec3(0.0,0.0,1.0); vOct[5]=vec3(0.0,0.0,-1.0);

  vec2 pOct[6];
  for (int j = 0; j < 6; j++) {
    vec3 v = rotInner * vOct[j] * (uScale * 0.42 * (1.0 + 0.2 * kick));
    pOct[j] = (v.xy / (v.z + 2.5)) * 1.8;
  }

  vec3 col = vec3(0.0);

  // Draw Icosahedron subset edges analytically
  for (int i = 0; i < 12; i++) {
    for (int j = i + 1; j < 12; j++) {
      if (length(vIco[i] - vIco[j]) < 2.05) {
        float d = sdSegLine(uv, pIco[i], pIco[j]);
        float beam = smoothstep(uLineWidth * 3.0, 0.0, d) + (0.001 * uGlow) / (d + 0.002);
        float edgeZ = (zIco[i] + zIco[j]) * 0.5;
        float depthFade = clamp((edgeZ + 1.2) * 0.5, 0.25, 1.0);
        col += vec3(0.05, 0.7, 1.0) * beam * depthFade;
      }
    }
    // Vertex diamond flare
    float dv = length(uv - pIco[i]);
    float flare = (0.002 * (uVertexFlare + kick * 2.0)) / (dv + 0.001);
    col += vec3(0.85, 0.95, 1.0) * flare;
  }

  // Draw Octahedron inner core
  for (int a = 0; a < 6; a++) {
    for (int b = a + 1; b < 6; b++) {
      if (length(vOct[a] - vOct[b]) < 1.45) {
        float d = sdSegLine(uv, pOct[a], pOct[b]);
        float beam = smoothstep(uLineWidth * 2.5, 0.0, d) + (0.0008 * uGlow) / (d + 0.002);
        col += vec3(1.0, 0.2, 0.8) * beam;
      }
    }
  }

  // Thin outer alignment circle
  float dRing = abs(length(uv) - uScale * 0.65);
  col += vec3(0.2, 0.5, 0.8) * smoothstep(0.003, 0.0, dRing) * 0.4;

  col = col / (1.0 + col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
