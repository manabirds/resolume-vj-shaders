/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "symmetry", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 16.0 },
    { "NAME": "complexity", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "ringScale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "glowWidth", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.005, "MAX": 0.05 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.85, 1.0, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);
  
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  
  float symSector = 6.2831853 / symmetry;
  float modA = mod(a + sin(t) * 0.2, symSector) - 0.5 * symSector;
  vec2 p = vec2(cos(modA), sin(modA)) * r;
  
  vec3 col = vec3(0.0);
  float numRings = floor(complexity);
  for (float i = 1.0; i <= 8.0; i += 1.0) {
    if (i > numRings) break;
    float ringR = (i * 0.11 * ringScale) + beatPulse * 0.03 * sin(i * 1.5 + t);
    float dPoly = abs(max(abs(p.x) * 0.866025 + abs(p.y) * 0.5, abs(p.y)) - ringR);
    float dCircle = abs(r - ringR * 0.85);
    float dStar = abs(p.x * cos(t + i) + p.y * sin(t + i) - ringR * 0.5);
    float d = min(dPoly, min(dCircle, dStar));
    
    float beam = glowWidth / (d + glowWidth);
    vec3 cBase = hsv2rgb(vec3(fract(hueShift + i * 0.12 + sin(t) * 0.1), 0.85, 1.0));
    cBase = mix(cBase, primaryColor.rgb, 0.4);
    col += cBase * pow(beam, 1.6) * (0.8 + 0.4 * cos(t + i));
  }
  
  col *= glowIntensity;
  col = col / (1.0 + col * 0.4);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
