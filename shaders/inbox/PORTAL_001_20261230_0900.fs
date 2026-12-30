/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Concentric regular polygons rotate in staggered counter-phase down an endless geometric corridor, throwing razor-sharp internal mirror reflections toward a distant vanishing abyss.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uSides", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 10.0 },
    { "NAME": "uTwist", "TYPE": "float", "DEFAULT": 0.35, "MIN": -1.5, "MAX": 1.5 },
    { "NAME": "uFrameWidth", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.005, "MAX": 0.04 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float polySdf(vec2 p, float n) {
  float a = atan(p.x, p.y);
  float r = 6.2831853 / n;
  return cos(floor(0.5 + a / r) * r - a) * length(p);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  
  float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  
  vec3 col = vec3(0.0);
  float audioLow = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  
  for (int i = 0; i < 12; i++) {
    float fi = float(i) / 12.0;
    float scale = exp(-fract(fi - t * 0.2) * 3.0);
    
    float ang = fi * uTwist * 6.2831853;
    mat2 rot = mat2(cos(ang), -sin(ang), sin(ang), cos(ang));
    vec2 p = rot * uv * scale;
    
    float d = polySdf(p, uSides);
    float ring = smoothstep(uFrameWidth, 0.0, abs(d - 0.4));
    
    col += vec3(0.1, 0.7, 1.0) * ring * (1.0 + audioLow * 1.5);
  }
  
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  
  col = col / (1.0 + col);
  
  float alpha = 1.0;
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  }
  
  gl_FragColor = vec4(col, alpha);
}
