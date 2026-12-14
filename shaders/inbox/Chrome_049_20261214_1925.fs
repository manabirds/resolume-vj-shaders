/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "warpScale", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "chromaSpread", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "glossTightness", "TYPE": "float", "DEFAULT": 64.0, "MIN": 16.0, "MAX": 128.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "reflectionTint", "TYPE": "color", "DEFAULT": [0.85, 0.92, 1.0, 1.0] }
  ]
}*/
float fbmHeight(vec2 p, vec2 loopVec) {
  float h = 0.0;
  float a = 0.5;
  for (int i = 0; i < 3; i++) {
    h += a * sin(p.x + loopVec.x + sin(p.y * 1.4 + loopVec.y));
    p = p * 2.05 + vec2(loopVec.y, -loopVec.x) * 0.4;
    a *= 0.5;
  }
  return h;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * speed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  vec2 loopVec = vec2(cos(t), sin(t)) * 1.5;
  
  float bass = (audioBass * 0.5) + pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.4;
  
  // Domain warp coordinates for mercury ribbons
  vec2 p = uv * warpScale;
  vec2 q = vec2(fbmHeight(p, loopVec), fbmHeight(p + vec2(5.2, 1.3), loopVec * 0.8));
  vec2 r = vec2(fbmHeight(p + 3.0 * q + vec2(1.7, 9.2), loopVec), fbmHeight(p + 3.0 * q + vec2(8.3, 2.8), -loopVec));
  
  float h = fbmHeight(p + 2.5 * r, loopVec);
  
  // Analytical normal calculation
  vec2 eps = vec2(0.015, 0.0);
  float hR = fbmHeight(p + eps.xy + 2.5 * r, loopVec);
  float hL = fbmHeight(p - eps.xy + 2.5 * r, loopVec);
  float hU = fbmHeight(p + eps.yx + 2.5 * r, loopVec);
  float hD = fbmHeight(p - eps.yx + 2.5 * r, loopVec);
  
  vec3 N = normalize(vec3((hL - hR) * 8.0, (hD - hU) * 8.0, 0.15));
  vec3 V = vec3(0.0, 0.0, 1.0);
  vec3 R = reflect(-V, N);
  
  // Spherical environment chrome reflections
  float fresnel = pow(1.0 - max(dot(N, V), 0.0), 3.5);
  vec3 envL1 = max(dot(R, normalize(vec3(loopVec.x, loopVec.y, 0.6))), 0.0) * vec3(1.0);
  vec3 envL2 = max(dot(R, normalize(vec3(-loopVec.y, -loopVec.x, 0.8))), 0.0) * vec3(0.8, 0.9, 1.0);
  
  float spec = pow(max(envL1.r, 0.0), glossTightness) * 2.2 + pow(max(envL2.b, 0.0), glossTightness * 0.5) * 1.5;
  
  // Y2K Iridescent thin-film rainbow sheen
  float iridPhase = fract(dot(N.xy, vec2(1.3, 2.7)) * 0.5 + t * 0.15 + hueShift);
  vec3 rainbow = 0.5 + 0.5 * cos(6.2831853 * (iridPhase + vec3(0.0, 0.33, 0.67)));
  rainbow = mix(vec3(1.0), rainbow, chromaSpread);
  
  // Ribbon isolation
  float ribbonMask = smoothstep(0.1, 0.45, abs(h));
  vec3 chrome = (reflectionTint.rgb * (envL1 + envL2 * 0.6) + spec + rainbow * fresnel * 1.8);
  chrome *= (0.8 + bass * 0.4);
  
  vec3 col = mix(vec3(0.02, 0.02, 0.03), chrome, ribbonMask);
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
