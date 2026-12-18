/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uArcCount", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 10.0 },
    { "NAME": "uTurbulence", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "uRadius", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.3, "MAX": 1.2 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float noise1d(float p) {
  float fl = floor(p);
  float fc = fract(p);
  return mix(fract(sin(fl * 12.9898) * 43758.5453), fract(sin((fl + 1.0) * 12.9898) * 43758.5453), smoothstep(0.0, 1.0, fc));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float theta = atan(uv.y, uv.x);
  
  float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  
  float audioBoost = pow(clamp(uAudioHigh + audioHigh, 0.0, 1.0), 2.5) * 2.0;
  float turb = uTurbulence * (1.0 + audioBoost);
  
  vec3 col = vec3(0.0);
  vec3 baseCyan = hsv2rgb(vec3(hueShift + 0.5, 0.8, 1.0));
  vec3 baseViolet = hsv2rgb(vec3(hueShift + 0.8, 0.9, 1.0));
  
  // Compute plasma arcs
  for (int i = 0; i < 10; i++) {
    if (float(i) < uArcCount) {
      float fi = float(i);
      float baseAngle = (fi / uArcCount) * 6.2831853;
      
      // Ridged noise turbulence along radius
      float n = noise1d(r * 12.0 - t * 3.0 + fi * 7.1) * 2.0 - 1.0;
      float n2 = noise1d(r * 24.0 + t * 5.0 + fi * 3.3) * 2.0 - 1.0;
      float arcDisplacement = (abs(n) * 0.6 + abs(n2) * 0.4) * turb * 0.15 * (r / uRadius);
      
      float deltaAngle = abs(mod(theta - baseAngle + 3.14159265, 6.2831853) - 3.14159265);
      float distToArc = deltaAngle * r - arcDisplacement;
      
      // Reciprocal distance glow
      float arcGlow = 0.003 / (abs(distToArc) + 0.002);
      arcGlow = pow(arcGlow, 1.2) * glowIntensity;
      
      vec3 arcCol = mix(baseCyan, baseViolet, sin(fi + t) * 0.5 + 0.5);
      col += arcCol * arcGlow;
    }
  }
  
  // Center core glow
  float core = 0.02 / (r + 0.03);
  col += vec3(1.0) * pow(core, 1.5) * glowIntensity;
  
  // Outer boundary attenuation
  float falloff = smoothstep(uRadius, uRadius * 0.2, r);
  col *= falloff;
  
  // Luma clipping & soft floor
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = 1.0;
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  }
  
  gl_FragColor = vec4(col, alpha);
}
