/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Chladni 2D standing-wave resonance filaments.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uModeN", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 12.0 },
    { "NAME": "uModeM", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 12.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.005, "MAX": 0.1 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioSub", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
#define PI 3.14159265359

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= uScale;
  
  float subHit = pow(clamp(uAudioSub + audioBass * 0.9, 0.0, 1.0), 2.5);
  float tLoop = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  
  float a = cos(tLoop);
  float b = sin(tLoop);
  float n = floor(uModeN + 0.5);
  float m = floor(uModeM + 0.5);
  
  float val = a * sin(n * PI * uv.x) * sin(m * PI * uv.y) + b * sin(m * PI * uv.x) * sin(n * PI * uv.y);
  
  vec2 grad = vec2(
    a * n * PI * cos(n * PI * uv.x) * sin(m * PI * uv.y) + b * m * PI * cos(m * PI * uv.x) * sin(n * PI * uv.y),
    a * m * PI * sin(n * PI * uv.x) * cos(m * PI * uv.y) + b * n * PI * sin(m * PI * uv.x) * cos(n * PI * uv.y)
  );
  
  float d = abs(val) / max(length(grad), 0.0001);
  float filament = exp(-d / max(uLineWidth * (1.0 + subHit * 0.5), 1e-4));
  
  vec3 colBase = mix(vec3(0.0, 0.9, 1.0), vec3(0.9, 0.2, 0.8), sin(uv.x * 2.0 + hueShift * 6.28318) * 0.5 + 0.5);
  vec3 col = colBase * filament * 1.5;
  
  col = col / (col + vec3(1.0));
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
