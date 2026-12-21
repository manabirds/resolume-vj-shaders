/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Glowing Apollonian Fractal",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uFoldOffset", "TYPE": "float", "DEFAULT": 0.0, "MIN": -0.5, "MAX": 0.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.004, "MAX": 0.04 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 6.2831853);
  float audioPulse = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  
  vec2 p = uv * (uScale + audioPulse * 0.3);
  vec2 cT = vec2(cos(t), sin(t));
  p += cT * 0.1;
  
  float s = 1.0;
  float d = 1000.0;
  
  for (int i = 0; i < 7; i++) {
    p = abs(p - floor(p + 0.5 + uFoldOffset)) - uFoldOffset;
    float r2 = dot(p, p);
    float k = max(1.15 / max(r2, 0.0001), 0.2);
    p *= k;
    s *= k;
    d = min(d, (length(p) - 0.3) / s);
  }
  
  float ring = abs(d);
  vec3 col = vec3(0.0);
  float intensity = uGlow / max(ring, 0.0005);
  
  vec3 cyan = vec3(0.0, 0.9, 1.0);
  vec3 gold = vec3(1.0, 0.7, 0.1);
  vec3 white = vec3(1.0, 1.0, 1.0);
  
  col = mix(cyan, gold, sin(s * 0.05 + t) * 0.5 + 0.5) * intensity;
  col += white * pow(intensity * 0.15, 2.0);
  
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
