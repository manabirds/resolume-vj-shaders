/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer4 / Main Visual] An endless 3D Mandelbox fractal cave folds recursive metallic geometry inward past the camera lens.",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    {"NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 2.0},
    {"NAME": "uScale", "TYPE": "float", "DEFAULT": 2.35, "MIN": 1.6, "MAX": 3.1},
    {"NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 1.5},
    {"NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.0},
    {"NAME": "uOrbitTint", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0}
  ]
}*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  
  vec3 ro = vec3(sin(t)*0.2, cos(t*0.5)*0.2, t);
  vec3 rd = normalize(vec3(uv, 1.0));
  
  float dist = 0.0;
  float minR = 10.0;
  for(int i = 0; i < 42; i++) {
    vec3 p = ro + rd * dist;
    p = mod(p + 2.0, 4.0) - 2.0;
    
    // Mandelbox folding approximation
    float r = length(p);
    minR = min(minR, r);
    if (r < 1.0) p *= uScale;
    else if (r < 2.0) p *= uScale / (r * r);
    
    dist += 0.05;
  }
  
  vec3 col = vec3(0.1, 0.4, 0.8) * (1.0 / (minR + 0.2)) * uGlow;
  col += vec3(0.8, 0.1, 0.5) * (minR * uOrbitTint);
  col = acesApprox(col);
  
  gl_FragColor = vec4(col, 1.0);
}
