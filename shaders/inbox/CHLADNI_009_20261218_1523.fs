/*{
  "ISFVSN": "2.0",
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
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y) * uScale;
  float pi = 3.14159265;
  
  float progress = (mod(TIME * uSpeed, 8.0) / 8.0) * 6.2831853;
  float a = cos(progress);
  float b = sin(progress);
  
  float n = uModeN;
  float m = uModeM;
  
  float f = a * sin(n * pi * uv.x) * sin(m * pi * uv.y) + b * sin(m * pi * uv.x) * sin(n * pi * uv.y);
  
  vec2 grad = vec2(
    a * n * pi * cos(n * pi * uv.x) * sin(m * pi * uv.y) + b * m * pi * cos(m * pi * uv.x) * sin(n * pi * uv.y),
    a * m * pi * sin(n * pi * uv.x) * cos(m * pi * uv.y) + b * n * pi * sin(m * pi * uv.x) * cos(n * pi * uv.y)
  );
  
  float dist = abs(f) / max(length(grad), 0.0001);
  float line = smoothstep(uLineWidth * (1.0 + pow(clamp(uAudioSub + audioBass, 0.0, 1.0), 2.5)), 0.0, dist);
  
  vec3 col = vec3(0.1, 0.9, 0.8) * line;
  float alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
