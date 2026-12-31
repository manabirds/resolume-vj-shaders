/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A triply periodic gyroid minimal-surface thin shell glows along its porous edges with translucent volumetric depth.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.2, "MIN": 1.0, "MAX": 4.5 },
    { "NAME": "uThickness", "TYPE": "float", "DEFAULT": 0.12, "MIN": 0.04, "MAX": 0.32 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.0, "MAX": 0.65 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
#ifdef GL_ES
precision highp float;
#endif

float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }
float gyroidField(vec3 p, float scale) { vec3 q = p * scale; return dot(sin(q), cos(q.zxy)) / max(scale, 0.5); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  vec3 col = vec3(0.0);
  
  if (r > uCenterGap) {
    float t = TIME * uSpeed * 0.4;
    float bass = shapeAudio(audioBass) * uAudioGain;
    vec3 ro = vec3(sin(t), cos(t * 0.7), t * 0.5);
    vec3 rd = normalize(vec3(uv, 1.2));
    
    float d = 0.0;
    float th = uThickness + bass * 0.05;
    for (int i = 0; i < 48; i++) {
      vec3 p = ro + rd * d;
      float g = abs(gyroidField(p, uScale)) - th;
      if (g < 0.002 || d > 6.0) break;
      d += max(g, 0.015);
    }
    
    if (d < 6.0) {
      vec3 p = ro + rd * d;
      float rim = 1.0 - clamp(d / 5.0, 0.0, 1.0);
      vec3 rimColor = mix(vec3(0.0, 0.85, 1.0), vec3(0.8, 0.2, 0.9), sin(p.x * 2.0 + t) * 0.5 + 0.5);
      col += rimColor * rim * uGlow * (1.0 + bass * 2.0);
    }
  }
  
  col = col / (1.0 + col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
