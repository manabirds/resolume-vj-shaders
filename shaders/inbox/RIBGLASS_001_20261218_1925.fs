/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uRibs", "TYPE": "float", "DEFAULT": 24.0, "MIN": 4.0, "MAX": 64.0 },
    { "NAME": "uRefraction", "TYPE": "float", "DEFAULT": 0.18, "MIN": 0.0, "MAX": 0.5 },
    { "NAME": "uIridescence", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
#define PI 3.14159265359

vec3 cosPalette(float t, vec3 a, vec3 b, vec3 c, vec3 d) {
  return a + b * cos(6.28318 * (c * t + d));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * uSpeed, 8.0) * (2.0 * PI / 8.0);
  
  // Cylindrical lens normal across periodic ribs
  float ribCoord = fract(uv.x * uRibs) - 0.5;
  float lensNormalX = ribCoord * 2.0;
  float lensNormalZ = sqrt(max(0.0, 1.0 - lensNormalX * lensNormalX));
  
  // Refraction displacement with chromatic split
  float midKick = pow(clamp(uAudioMid + audioMed, 0.0, 1.0), 2.5);
  float refr = uRefraction * (1.0 + midKick * 0.8);
  
  vec2 uvR = uv + vec2(lensNormalX * refr * 1.05, 0.0);
  vec2 uvG = uv + vec2(lensNormalX * refr * 1.00, 0.0);
  vec2 uvB = uv + vec2(lensNormalX * refr * 0.95, 0.0);
  
  // Liquid light field behind glass
  float flowR = sin(uvR.y * 3.0 + tLoop) + cos(uvR.x * 2.5 - tLoop * 0.8);
  float flowG = sin(uvG.y * 3.0 + tLoop) + cos(uvG.x * 2.5 - tLoop * 0.8);
  float flowB = sin(uvB.y * 3.0 + tLoop) + cos(uvB.x * 2.5 - tLoop * 0.8);
  
  vec3 a = vec3(0.5, 0.5, 0.5);
  vec3 b = vec3(0.5, 0.5, 0.5);
  vec3 c = vec3(1.0, 1.0, 1.0) * uIridescence;
  vec3 d = vec3(0.1, 0.45, 0.75) + hueShift;
  
  float valR = flowR * 0.35 + uvR.y * 0.5;
  float valG = flowG * 0.35 + uvG.y * 0.5;
  float valB = flowB * 0.35 + uvB.y * 0.5;
  
  vec3 col = vec3(
    cosPalette(valR, a, b, c, d).r,
    cosPalette(valG, a, b, c, d).g,
    cosPalette(valB, a, b, c, d).b
  );
  
  // Specular reflection of ribbed cylindrical edges
  float ribSpecular = pow(lensNormalZ, 32.0) * 0.75;
  float edgeGleam = smoothstep(0.42, 0.49, abs(ribCoord)) * 0.5;
  col += vec3(1.0, 1.0, 1.0) * (ribSpecular + edgeGleam);
  
  gl_FragColor = vec4(col, 1.0);
}
