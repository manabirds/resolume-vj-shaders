/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Sacred Geometry & Kaleidoscopic Mandala Loop",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "symmetry", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "fractalDepth", "TYPE": "float", "DEFAULT": 4.0, "MIN": 2.0, "MAX": 6.0 },
    { "NAME": "wireGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.1, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.95, 0.75, 0.25, 1.0] }
  ]
}*/
vec3 hsv(float h, float s, float v) {
  return v * mix(vec3(1.0), clamp(abs(fract(h + vec3(0.0, 2.0/3.0, 1.0/3.0)) * 6.0 - 3.0) - 1.0, 0.0, 1.0), s);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loop = mod(TIME * speed, 8.0) / 8.0;
  float t = loop * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.2 + audioBass * 0.5);
  
  // Kaleidoscopic polar folding
  float r = length(uv);
  float a = atan(uv.y, uv.x) + t * 0.2;
  float symSector = 6.2831853 / floor(symmetry);
  a = abs(mod(a, symSector) - 0.5 * symSector);
  vec2 p = vec2(cos(a), sin(a)) * r;
  
  vec3 col = vec3(0.01, 0.01, 0.02);
  int depth = int(fractalDepth);
  
  // Iterative Sacred Geometry folding
  for(int i = 0; i < 6; i++) {
    if (i >= depth) break;
    p = abs(p) - vec2(0.18 + beat * 0.04, 0.12);
    float rotAng = 0.5235987 + t * 0.1; // 30 deg + slow seamless drift
    p = mat2(cos(rotAng), -sin(rotAng), sin(rotAng), cos(rotAng)) * p;
    
    // Geometric lines (Circle & Hexagonal ring SDF)
    float dCirc = abs(length(p) - (0.25 + float(i) * 0.05)) - 0.005;
    float dPoly = abs(max(abs(p.x) * 0.866025 + abs(p.y) * 0.5, abs(p.y)) - (0.2 + float(i) * 0.03)) - 0.004;
    float shapeD = min(dCirc, dPoly);
    
    float glow = 0.004 / (abs(shapeD) + 0.008) * wireGlow;
    vec3 layerCol = hsv(fract(hueShift + float(i) * 0.12), 0.85, 1.0) * primaryColor.rgb;
    col += glow * layerCol;
  }
  
  // Central sacred star accent
  float star = abs(sin(atan(uv.y, uv.x) * floor(symmetry)) * length(uv) - 0.05);
  col += (0.003 / (star + 0.006)) * primaryColor.rgb * wireGlow * 1.5;
  
  // Soft highlight compression
  col = col / (1.0 + col * 0.4);
  gl_FragColor = vec4(col, 1.0);
}
