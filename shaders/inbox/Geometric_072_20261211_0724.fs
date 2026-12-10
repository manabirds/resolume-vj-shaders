/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Sacred geometry kaleidoscopic mandala with layered folding and glowing wireframes",
  "CREDIT": "VJ Shader Expert",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "symmetryFold", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "lineWidth", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.005, "MAX": 0.05 },
    { "NAME": "wireGlow", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "colorCore", "TYPE": "color", "DEFAULT": [1.0, 0.8, 0.2, 1.0] },
    { "NAME": "colorEdge", "TYPE": "color", "DEFAULT": [0.0, 0.7, 1.0, 1.0] },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float cycle = mod(TIME * speed, 8.0) / 8.0;
  float t = cycle * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.1 + 0.3 * audioBass);
  
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  
  float foldSector = 6.2831853 / symmetryFold;
  a = mod(a + t * 0.2, foldSector) - foldSector * 0.5;
  a = abs(a);
  
  vec2 p = vec2(cos(a), sin(a)) * r;
  
  vec3 col = vec3(0.0);
  for (float i = 1.0; i <= 5.0; i++) {
    float rad = i * 0.14 + beat * 0.03;
    float dCirc = abs(r - rad) - lineWidth;
    float glowC = 0.004 / (abs(dCirc) + 0.005);
    
    vec2 pRot = mat2(cos(t * 0.3 * i), -sin(t * 0.3 * i), sin(t * 0.3 * i), cos(t * 0.3 * i)) * p;
    float dHex = abs(max(abs(pRot.x) * 0.866025 + abs(pRot.y) * 0.5, abs(pRot.y)) - rad) - lineWidth;
    float glowH = 0.004 / (abs(dHex) + 0.005);
    
    vec3 ringCol = mix(colorCore.rgb, colorEdge.rgb, i / 5.0);
    col += ringCol * (glowC + glowH) * wireGlow;
  }
  
  float centerSpark = 0.02 / (r + 0.02) * (1.0 + beat);
  col += colorCore.rgb * centerSpark;
  
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
