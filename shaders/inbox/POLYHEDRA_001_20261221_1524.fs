/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Nested 3D Platonic solids laser projection overlay.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 2.0 },
    { "NAME": "uRotSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.003, "MIN": 0.001, "MAX": 0.015 },
    { "NAME": "uVertexFlare", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float lineSeg(vec2 p, vec2 a, vec2 b) {
  vec2 pa = p - a, ba = b - a;
  float h = clamp(dot(pa, ba) / dot(ba, ba), 0.0, 1.0);
  return length(pa - ba * h);
}

mat3 rotY(float a) { float c = cos(a), s = sin(a); return mat3(c,0,s, 0,1,0, -s,0,c); }
mat3 rotX(float a) { float c = cos(a), s = sin(a); return mat3(1,0,0, 0,c,-s, 0,s,c); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float kick = pow(clamp(uAudioLow + audioBass * 0.8, 0.0, 1.0), 2.5);
  float tLoop = mod(TIME * uSpeed * uRotSpeed, 8.0) / 8.0 * 6.2831853;
  
  mat3 rM1 = rotY(tLoop) * rotX(tLoop * 0.7);
  mat3 rM2 = rotY(-tLoop * 1.2) * rotX(-tLoop * 0.5);
  
  vec3 col = vec3(0.0);
  vec3 octV[6];
  octV[0] = vec3( 1, 0, 0); octV[1] = vec3(-1, 0, 0);
  octV[2] = vec3( 0, 1, 0); octV[3] = vec3( 0,-1, 0);
  octV[4] = vec3( 0, 0, 1); octV[5] = vec3( 0, 0,-1);
  
  vec2 p2D[6];
  for (int i = 0; i < 6; i++) {
    vec3 v = rM1 * (octV[i] * 0.42 * uScale * (1.0 + kick * 0.15));
    p2D[i] = v.xy / (v.z + 2.5);
    float dV = length(uv - p2D[i]);
    col += vec3(0.0, 0.9, 1.0) * (0.003 * uVertexFlare / (dV * dV + 0.0001));
  }
  
  int pairs[24];
  pairs[0]=0;pairs[1]=2; pairs[2]=2;pairs[3]=1; pairs[4]=1;pairs[5]=3; pairs[6]=3;pairs[7]=0;
  pairs[8]=0;pairs[9]=4; pairs[10]=2;pairs[11]=4; pairs[12]=1;pairs[13]=4; pairs[14]=3;pairs[15]=4;
  pairs[16]=0;pairs[17]=5; pairs[18]=2;pairs[19]=5; pairs[20]=1;pairs[21]=5; pairs[22]=3;pairs[23]=5;
  
  for (int j = 0; j < 12; j++) {
    float d = lineSeg(uv, p2D[pairs[j*2]], p2D[pairs[j*2+1]]);
    float beam = exp(-d / max(uLineWidth, 1e-4));
    col += vec3(0.1, 0.7, 1.0) * beam * uGlow;
  }
  
  float ring = abs(length(uv) - 0.48 * uScale);
  col += vec3(0.8, 0.4, 1.0) * exp(-ring / (uLineWidth * 1.5)) * 0.7;
  
  col = col / (col + vec3(1.0));
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
