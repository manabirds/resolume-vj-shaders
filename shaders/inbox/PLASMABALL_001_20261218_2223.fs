/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uArcCount", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 10.0 },
    { "NAME": "uTurbulence", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "uRadius", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.3, "MAX": 1.2 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float hash(float n) { return fract(sin(n) * 43758.5453123); }

float noise(vec2 p) {
  vec2 i = floor(p);
  vec2 f = fract(p);
  f = f * f * (3.0 - 2.0 * f);
  float n = i.x + i.y * 57.0;
  return mix(mix(hash(n + 0.0), hash(n + 1.0), f.x),
             mix(hash(n + 57.0), hash(n + 58.0), f.x), f.y);
}

float ridgedNoise(vec2 p) {
  return abs(noise(p) * 2.0 - 1.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float audioHighBoost = pow(clamp(uAudioHigh + audioHigh, 0.0, 1.0), 2.5);
  float t = (mod(TIME * uSpeed, 8.0) / 8.0 + phase) * 6.2831853;
  vec2 tCircle = vec2(cos(t), sin(t));
  
  float r = length(uv);
  float theta = atan(uv.y, uv.x);
  
  vec3 col = vec3(0.0);
  float maxArcs = 10.0;
  float activeArcs = clamp(uArcCount, 1.0, maxArcs);
  
  for(int i = 0; i < 10; i++) {
    if (float(i) < activeArcs) {
      float fi = float(i);
      float baseAngle = (fi / activeArcs) * 6.2831853;
      
      vec2 nPos = vec2(r * 4.0 + tCircle.x, theta * 2.0 + fi + tCircle.y);
      float n = ridgedNoise(nPos * uTurbulence) * (0.15 + audioHighBoost * 0.2);
      
      float angleDiff = abs(mod(theta - baseAngle + n + 3.14159265, 6.2831853) - 3.14159265);
      float arcDist = angleDiff * r;
      
      float beam = 0.0025 / (arcDist + 0.003);
      beam = pow(beam, 1.2);
      
      vec3 arcColor = mix(vec3(0.0, 0.8, 1.0), vec3(0.6, 0.1, 1.0), fract(fi * 0.3 + hueShift));
      if (mod(fi, 2.0) == 0.0) arcColor = mix(arcColor, vec3(1.0), 0.5);
      
      col += beam * arcColor;
    }
  }
  
  // Core sphere glowing center & edge falloff
  float core = 0.015 / (r + 0.02);
  col += vec3(0.8, 0.9, 1.0) * core;
  col *= smoothstep(uRadius, uRadius * 0.4, r);
  
  // Black floor clipping
  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = 1.0;
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  }
  
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), alpha);
}
