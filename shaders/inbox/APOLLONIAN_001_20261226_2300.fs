/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] An Apollonian gasket fractal renders infinite nested tangent-circle rings glowing with cyan luminescence around a vast void.",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    {"NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.5},
    {"NAME": "uScale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0},
    {"NAME": "uFoldOffset", "TYPE": "float", "DEFAULT": 0.0, "MIN": -0.5, "MAX": 0.5},
    {"NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.004, "MAX": 0.04},
    {"NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0},
    {"NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true}
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= uScale;
  float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
  float kick = shapeAudio(uAudioLow);
  
  vec2 p = uv;
  float s = 1.0;
  
  for (int i = 0; i < 7; i++) {
    p = abs(p - floor(p + 0.5 + uFoldOffset)) - 0.5;
    float dotp = max(dot(p, p), 0.0001);
    float scaleFactor = 1.8 / dotp;
    p *= scaleFactor;
    s *= scaleFactor;
  }
  
  float d = abs(length(p) - (0.5 + 0.2 * kick)) / s;
  float fw = max(fwidth(d), 1e-4);
  float intensity = smoothstep(uGlow, 0.0, d);
  
  vec3 col = vec3(0.0, 0.8, 1.0) * intensity * (1.0 + kick * 2.5);
  col += vec3(0.8, 0.3, 1.0) * smoothstep(uGlow * 2.0, 0.0, d) * 0.5;
  
  col = (1.0 - exp(-col * 1.3));
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
