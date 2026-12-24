/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Nested Platonic Solids Laser [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "uRotSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uVertexFlare", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
mat3 rotX(float a) { float c = cos(a), s = sin(a); return mat3(1,0,0, 0,c,-s, 0,s,c); }
mat3 rotY(float a) { float c = cos(a), s = sin(a); return mat3(c,0,s, 0,1,0, -s,0,c); }
mat3 rotZ(float a) { float c = cos(a), s = sin(a); return mat3(c,-s,0, s,c,0, 0,0,1); }

float sdSegment(vec2 p, vec2 a, vec2 b) {
  vec2 pa = p - a, ba = b - a;
  float h = clamp(dot(pa, ba) / dot(ba, ba), 0.0, 1.0);
  return length(pa - ba * h);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float kick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  float mid = pow(clamp(uAudioMid, 0.0, 1.0), 2.0);
  float loopT = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  
  mat3 rot1 = rotY(loopT * uRotSpeed + kick * 0.4) * rotX(loopT * 0.7 * uRotSpeed);
  mat3 rot2 = rotZ(-loopT * 1.2 * uRotSpeed) * rotX(-loopT * 0.8 * uRotSpeed);

  vec3 col = vec3(0.0);
  float camDist = 3.2;
  float sc = uScale * (1.0 + kick * 0.15);

  // Octahedron 6 vertices
  vec3 octV[6];
  octV[0] = vec3( 1, 0, 0); octV[1] = vec3(-1, 0, 0);
  octV[2] = vec3( 0, 1, 0); octV[3] = vec3( 0,-1, 0);
  octV[4] = vec3( 0, 0, 1); octV[5] = vec3( 0, 0,-1);
  vec2 octP[6]; float octZ[6];
  for(int i=0; i<6; i++){
    vec3 p = rot2 * (octV[i] * 0.55 * sc);
    octZ[i] = p.z + camDist;
    octP[i] = p.xy * (camDist / octZ[i]);
  }
  // Octahedron edges (12)
  int octE[24];
  octE[0]=0;octE[1]=2; octE[2]=2;octE[3]=1; octE[4]=1;octE[5]=3; octE[6]=3;octE[7]=0;
  octE[8]=0;octE[9]=4; octE[10]=2;octE[11]=4; octE[12]=1;octE[13]=4; octE[14]=3;octE[15]=4;
  octE[16]=0;octE[17]=5; octE[18]=2;octE[19]=5; octE[20]=1;octE[21]=5; octE[22]=3;octE[23]=5;

  for(int i=0; i<12; i++){
    int ia = octE[i*2], ib = octE[i*2+1];
    float d = sdSegment(uv, octP[ia], octP[ib]);
    float w = (octZ[ia] + octZ[ib]) * 0.5;
    float atten = 2.0 / w;
    float edge = 1.0 - smoothstep(0.0, max(fwidth(d) * uLineWidth, 0.002), d);
    float glow = 0.0025 / (d + 0.003) * uGlow;
    col += vec3(1.0, 0.25, 0.6) * (edge * 1.5 + glow) * atten;
  }

  // Icosahedron 12 vertices
  float phi = 1.61803398875;
  vec3 icoV[12];
  icoV[0] = normalize(vec3(-1, phi, 0)); icoV[1] = normalize(vec3( 1, phi, 0));
  icoV[2] = normalize(vec3(-1,-phi, 0)); icoV[3] = normalize(vec3( 1,-phi, 0));
  icoV[4] = normalize(vec3( 0,-1, phi)); icoV[5] = normalize(vec3( 0, 1, phi));
  icoV[6] = normalize(vec3( 0,-1,-phi)); icoV[7] = normalize(vec3( 0, 1,-phi));
  icoV[8] = normalize(vec3( phi, 0,-1)); icoV[9] = normalize(vec3( phi, 0, 1));
  icoV[10]= normalize(vec3(-phi, 0,-1)); icoV[11]= normalize(vec3(-phi, 0, 1));
  vec2 icoP[12]; float icoZ[12];
  for(int i=0; i<12; i++){
    vec3 p = rot1 * (icoV[i] * 1.05 * sc);
    icoZ[i] = p.z + camDist;
    icoP[i] = p.xy * (camDist / icoZ[i]);
  }
  // Render icosahedron edges by distance check
  for(int i=0; i<12; i++){
    for(int j=i+1; j<12; j++){
      if(length(icoV[i] - icoV[j]) < 1.1) {
        float d = sdSegment(uv, icoP[i], icoP[j]);
        float w = (icoZ[i] + icoZ[j]) * 0.5;
        float atten = 2.2 / w;
        float edge = 1.0 - smoothstep(0.0, max(fwidth(d) * uLineWidth, 0.002), d);
        float glow = 0.003 / (d + 0.0035) * uGlow;
        col += vec3(0.05, 0.85, 1.0) * (edge * 1.4 + glow) * atten;
      }
    }
    // Diamond flares at vertices
    vec2 dv = abs(uv - icoP[i]);
    float flareD = dv.x + dv.y;
    float flare = (0.0018 / (flareD + 0.002)) * uVertexFlare * (1.0 + kick * 2.0);
    col += vec3(0.7, 0.95, 1.0) * flare * (1.5 / icoZ[i]);
  }

  // Thin outer orbital ring
  float ringD = abs(length(uv) - 1.25 * sc);
  float ring = 1.0 - smoothstep(0.0, max(fwidth(ringD)*1.5, 0.002), ringD);
  col += vec3(0.2, 0.6, 1.0) * (ring * 0.8 + 0.001 / (ringD + 0.005));

  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.4, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
