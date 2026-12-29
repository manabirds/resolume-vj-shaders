/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] An outer icosahedral wireframe rotates asymmetrically around an inner counter-spinning octahedron, projecting pure analytical beam edges that ignite bright flares strictly at vertex intersections.",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uRotSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.1, "MAX": 3.0 },
    { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.0035, "MIN": 0.001, "MAX": 0.015 },
    { "NAME": "uVertexFlare", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 2.5 },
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

mat3 getRot(vec3 ang) {
  vec3 c = cos(ang), s = sin(ang);
  return mat3(
    c.y * c.z, -c.y * s.z, s.y,
    c.x * s.z + s.x * s.y * c.z, c.x * c.z - s.x * s.y * s.z, -s.x * c.y,
    s.x * s.z - c.x * s.y * c.z, s.x * c.z + c.x * s.y * s.z, c.x * c.y
  );
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  float kick = pow(clamp(uAudioLow + 0.25 * audioBass, 0.0, 1.0), 2.5);
  
  mat3 rotOuter = getRot(vec3(t * 0.45 * uRotSpeed, t * 0.35 * uRotSpeed, t * 0.2 * uRotSpeed));
  mat3 rotInner = getRot(vec3(-t * 0.6 * uRotSpeed, -t * 0.4 * uRotSpeed, t * 0.5 * uRotSpeed));
  
  vec3 col = vec3(0.0);
  
  // Octahedron vertices (Inner Core)
  vec3 octV[6];
  octV[0] = vec3( 1.0,  0.0,  0.0);
  octV[1] = vec3(-1.0,  0.0,  0.0);
  octV[2] = vec3( 0.0,  1.0,  0.0);
  octV[3] = vec3( 0.0, -1.0,  0.0);
  octV[4] = vec3( 0.0,  0.0,  1.0);
  octV[5] = vec3( 0.0,  0.0, -1.0);
  
  vec2 projOct[6];
  for (int i = 0; i < 6; i++) {
    vec3 v = rotInner * (octV[i] * 0.65 * uScale);
    projOct[i] = v.xy / (3.0 - v.z);
    float flare = exp(-length(uv - projOct[i]) * 45.0) * (1.0 + 3.0 * kick) * uVertexFlare;
    col += vec3(0.0, 0.85, 1.0) * flare;
  }
  
  // Octahedron Edges (12 edges connecting pairs)
  for (int i = 0; i < 6; i++) {
    for (int j = i + 1; j < 6; j++) {
      if (i + j != 1 && i + j != 5 && i + j != 9) {
        float d = sdSegment(uv, projOct[i], projOct[j]);
        float line = smoothstep(uLineWidth + fwidth(d), uLineWidth - fwidth(d), d);
        col += vec3(0.0, 0.7, 1.0) * line * 0.85;
      }
    }
  }
  
  // Icosahedron Golden-ratio vertices (Outer Cage)
  float phi = 1.61803398875;
  vec3 icoV[12];
  icoV[0] = vec3(-1.0,  phi, 0.0); icoV[1] = vec3( 1.0,  phi, 0.0);
  icoV[2] = vec3(-1.0, -phi, 0.0); icoV[3] = vec3( 1.0, -phi, 0.0);
  icoV[4] = vec3(0.0, -1.0,  phi); icoV[5] = vec3(0.0,  1.0,  phi);
  icoV[6] = vec3(0.0, -1.0, -phi); icoV[7] = vec3(0.0,  1.0, -phi);
  icoV[8] = vec3( phi, 0.0, -1.0); icoV[9] = vec3( phi, 0.0,  1.0);
  icoV[10]= vec3(-phi, 0.0, -1.0); icoV[11]= vec3(-phi, 0.0,  1.0);
  
  vec2 projIco[12];
  for (int k = 0; k < 12; k++) {
    vec3 v = rotOuter * (normalize(icoV[k]) * 1.35 * uScale);
    projIco[k] = v.xy / (3.0 - v.z);
    float flare = exp(-length(uv - projIco[k]) * 32.0) * (1.0 + 2.0 * kick) * uVertexFlare;
    col += vec3(1.0, 0.3, 0.8) * flare;
  }
  
  for (int m = 0; m < 12; m++) {
    for (int n = m + 1; n < 12; n++) {
      if (distance(normalize(icoV[m]), normalize(icoV[n])) < 1.1) {
        float d = sdSegment(uv, projIco[m], projIco[n]);
        float line = smoothstep(uLineWidth + fwidth(d), uLineWidth - fwidth(d), d);
        col += vec3(1.0, 0.15, 0.6) * line * 0.75;
      }
    }
  }
  
  // Tonemapping & Black floor
  col = (1.0 - exp(-col * 1.3));
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
