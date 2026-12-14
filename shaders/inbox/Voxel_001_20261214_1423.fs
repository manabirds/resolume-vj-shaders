/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "cubeScale", "TYPE": "float", "DEFAULT": 18.0, "MIN": 8.0, "MAX": 36.0 },
    { "NAME": "waveHeight", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.3, "MAX": 3.0 },
    { "NAME": "edgeGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "neonColor", "TYPE": "color", "DEFAULT": [0.0, 0.95, 1.0, 1.0] }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float bass = (0.2 + 0.8 * audioBass) * pow(0.5 + 0.5 * cos(phase * 6.2831853), 2.0);
  
  mat2 isoMat = mat2(1.7320508, 1.0, -1.7320508, 1.0);
  vec2 isoP = isoMat * uv * (cubeScale * 0.5);
  vec2 cellId = floor(isoP);
  vec2 cellF = fract(isoP);
  
  float distOrigin = length(cellId / (cubeScale * 0.5));
  float elevation = sin(distOrigin * 3.5 - t + bass * 1.5) * waveHeight;
  
  float faceTop = step(cellF.x + cellF.y, 1.0);
  float faceLeft = step(cellF.y, cellF.x) * (1.0 - faceTop);
  float faceRight = 1.0 - faceTop - faceLeft;
  
  vec3 baseMatte = vec3(0.08, 0.10, 0.14) * faceTop * 1.4 +
                   vec3(0.04, 0.05, 0.07) * faceLeft * 0.8 +
                   vec3(0.02, 0.03, 0.04) * faceRight * 0.5;
                   
  float edgeD = min(min(cellF.x, 1.0 - cellF.x), min(cellF.y, 1.0 - cellF.y));
  float diagD = abs(cellF.x + cellF.y - 1.0) * 0.7071;
  float border = min(edgeD, diagD);
  
  float edgeBeam = 0.05 / (border + 0.05);
  
  vec3 edgeCol = mix(neonColor.rgb, vec3(1.0, 0.1, 0.8), sin(distOrigin * 2.0 + t) * 0.5 + 0.5);
  vec3 col = baseMatte * (0.8 + 0.2 * sin(elevation));
  col += edgeCol * pow(edgeBeam, 2.2) * edgeGlow * (0.7 + 0.3 * sin(elevation * 2.0));
  
  col = col / (1.0 + col * 0.3);
  gl_FragColor = vec4(col, 1.0);
}
