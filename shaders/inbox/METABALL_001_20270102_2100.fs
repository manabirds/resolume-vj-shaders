/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Glossy liquid chrome spheres merge and separate smoothly, catching bright neon rim lights on their surfaces.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uBlobCount", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 10.0 },
    { "NAME": "uSmoothness", "TYPE": "float", "DEFAULT": 0.14, "MIN": 0.05, "MAX": 0.35 },
    { "NAME": "uChromeContrast", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = TIME * uSpeed * 0.5;
  float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  
  float sum = 0.0;
  for (int i = 0; i < 10; i++) {
    float fi = float(i);
    if (fi >= uBlobCount) break;
    vec2 center = vec2(sin(t * (0.5 + fi * 0.2) + fi) * 0.4, cos(t * (0.4 + fi * 0.15) + fi * 1.5) * 0.3);
    sum += 0.05 / (dot(uv - center, uv - center) + uSmoothness - audioBoost * 0.05);
  }
  
  float m = smoothstep(0.9, 1.0, sum);
  vec3 col = mix(vec3(0.05, 0.05, 0.1), vec3(0.1, 0.8, 1.0), m);
  col += vec3(0.8, 0.2, 1.0) * pow(sum, uChromeContrast) * 0.5;
  
  gl_FragColor = vec4(col, 1.0);
}
