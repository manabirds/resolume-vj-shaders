/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Chladni 2D Standing Wave Resonance Filaments for Layer 3 Overlay",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uModeN", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 12.0 },
    { "NAME": "uModeM", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 12.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.005, "MAX": 0.1 },
    { "NAME": "uAudioSub", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
#define PI 3.14159265359

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  vec2 p = uv * uScale;
  
  float kick = pow(clamp(uAudioSub, 0.0, 1.0), 2.5) * 2.0 + (audioBass * 0.8);
  
  float n = uModeN + sin(t) * 0.5;
  float m = uModeM + cos(t) * 0.5;
  
  float a = cos(t * 0.5);
  float b = sin(t * 0.5);
  
  // Chladni 2D standing-wave function
  float f = a * sin(n * PI * p.x) * sin(m * PI * p.y) + b * sin(m * PI * p.x) * sin(n * PI * p.y);
  
  // Analytical spatial gradient for exact uniform thickness
  float dfdx = a * n * PI * cos(n * PI * p.x) * sin(m * PI * p.y) + b * m * PI * cos(m * PI * p.x) * sin(n * PI * p.y);
  float dfdy = a * m * PI * sin(n * PI * p.x) * cos(m * PI * p.y) + b * n * PI * sin(m * PI * p.x) * cos(n * PI * p.y);
  vec2 grad = vec2(dfdx, dfdy);
  
  float dist = abs(f) / max(length(grad), 0.0001);
  float line = smoothstep(uLineWidth, 0.0, dist);
  float glow = (0.015 / (dist + 0.01)) * (0.8 + kick * 0.5);
  
  vec3 col = mix(vec3(0.0, 0.85, 1.0), vec3(1.0, 0.7, 0.2), sin(dist * 20.0 + t) * 0.5 + 0.5);
  col = col * (line + glow);
  
  // Square plate mask with soft boundary
  float box = max(abs(p.x), abs(p.y));
  col *= smoothstep(0.95, 0.85, box);
  
  // Black floor clipping
  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
