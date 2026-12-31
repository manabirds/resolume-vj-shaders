/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Hollow floating wireframe cubes drift in a tilted projection matrix while oscillating in synchronized wave frequencies.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.1, "MAX": 2.0 },
    { "NAME": "uCellDensity", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "uWaveWidth", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.1, "MAX": 1.5 },
    { "NAME": "uFillDropout", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 0.8 },
    { "NAME": "uDirection", "TYPE": "float", "DEFAULT": 1.0, "MIN": -1.0, "MAX": 1.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
  float bass = shapeAudio(uAudioLow);
  
  vec2 p = uv * uScale;
  vec2 ip = p * uCellDensity;
  vec2 fp = fract(ip) - 0.5;
  vec2 id = floor(ip);
  
  float cellHash = fract(sin(dot(id, vec2(12.9898, 78.233))) * 43758.5453);
  float dropout = step(uFillDropout, cellHash);
  
  float box = max(abs(fp.x), abs(fp.y));
  float wire = smoothstep(0.42, 0.46, box) - smoothstep(0.46, 0.5, box);
  
  float wave = sin((p.x + p.y) * 2.0 + t * uDirection * 3.0 + bass * 3.0);
  float waveMask = smoothstep(1.0 - uWaveWidth, 1.0, 0.5 + 0.5 * wave);
  
  float intensity = wire * dropout * waveMask * uGlow;
  
  vec3 col = vec3(0.1, 0.6, 1.0) * intensity;
  col += vec3(0.9, 0.9, 1.0) * wire * dropout * waveMask * bass;
  
  col = col / (1.0 + col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
