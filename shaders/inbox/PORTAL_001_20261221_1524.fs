/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Infinite mirror polygon neon portal with seamless loop.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uSides", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 10.0 },
    { "NAME": "uTwist", "TYPE": "float", "DEFAULT": 0.35, "MIN": -1.5, "MAX": 1.5 },
    { "NAME": "uFrameWidth", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.005, "MAX": 0.04 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
#define PI 3.14159265359

float sdPoly(vec2 p, float r, float n) {
  float a = atan(p.x, p.y) + PI;
  float rPoly = 2.0 * PI / n;
  return cos(floor(0.5 + a / rPoly) * rPoly - a) * length(p) - r;
}

vec3 palette(float t) {
  vec3 a = vec3(0.5, 0.5, 0.5);
  vec3 b = vec3(0.5, 0.5, 0.5);
  vec3 c = vec3(1.0, 1.0, 1.0);
  vec3 d = vec3(0.5, 0.8, 0.9) + hueShift;
  return a + b * cos(6.28318 * (c * t + d));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float kick = pow(clamp(uAudioLow + audioBass * 0.8, 0.0, 1.0), 2.5);
  float tCycle = mod(TIME * uSpeed, 8.0) / 8.0;
  float tLoop = tCycle * 6.2831853;
  
  vec3 col = vec3(0.0);
  float sides = floor(uSides + 0.5);
  
  for (int i = 0; i < 12; i++) {
    float fi = float(i) / 12.0;
    float phaseShift = fract(fi - tCycle);
    float scale = exp(-phaseShift * 3.5) * (1.0 + kick * 0.25);
    float rot = phaseShift * uTwist * 6.2831853 + sin(tLoop) * 0.2;
    
    mat2 m = mat2(cos(rot), -sin(rot), sin(rot), cos(rot));
    vec2 p = m * uv;
    
    float d = abs(sdPoly(p, scale * 0.7, sides));
    float w = uFrameWidth * (scale + 0.1);
    float beam = exp(-d / max(w, 1e-4));
    float core = smoothstep(w * 0.5, 0.0, d);
    
    vec3 cCol = palette(fi + phaseShift * 0.4);
    vec3 frameCol = mix(cCol, vec3(1.0), core * 0.8);
    col += frameCol * beam * (1.0 - phaseShift * 0.7);
  }
  
  col = col / (col + vec3(1.0));
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
