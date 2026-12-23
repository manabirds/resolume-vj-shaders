/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Geometric Optical Iris Shutter [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 2.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "uBlades", "TYPE": "float", "DEFAULT": 8.0, "MIN": 5.0, "MAX": 16.0 },
    { "NAME": "uOpenAmount", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.35, "MAX": 0.9 },
    { "NAME": "uTickDensity", "TYPE": "float", "DEFAULT": 48.0, "MIN": 16.0, "MAX": 96.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
mat2 rot(float a) { return mat2(cos(a), -sin(a), sin(a), cos(a)); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float kick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  float loopT = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;

  // Guaranteed center safe zone: clamp >= 0.35
  float openRad = max(uOpenAmount, 0.35) * uScale + kick * 0.08;
  float r = length(uv);
  float theta = atan(uv.y, uv.x);

  vec3 col = vec3(0.0);
  float numBlades = floor(uBlades);
  float stepA = 6.2831853 / numBlades;

  // Interlocking laser iris blades
  for(int i = 0; i < 16; i++) {
    if(float(i) >= numBlades) continue;
    float a0 = float(i) * stepA + loopT * 0.2;
    vec2 pBlade = rot(-a0) * uv;
    
    // Tangent shutter edge
    float bladeLine = pBlade.y - openRad;
    float segX = step(0.0, pBlade.x) * (1.0 - smoothstep(0.8, 1.3, pBlade.x));
    
    float d = abs(bladeLine);
    float edge = (1.0 - smoothstep(0.0, max(fwidth(d)*1.5, 0.002), d)) * segX;
    float glow = (0.002 / (d + 0.0035)) * uGlow * segX;
    
    col += vec3(0.1, 0.8, 1.0) * (edge * 1.5 + glow);
  }

  // Outer technical tick ring
  float ringD = abs(r - (openRad + 0.35));
  float ring = 1.0 - smoothstep(0.0, max(fwidth(ringD)*1.5, 0.002), ringD);
  
  float tickA = mod(theta + loopT * 0.1, 6.2831853 / floor(uTickDensity));
  float tick = smoothstep(0.008, 0.0, abs(tickA)) * step(openRad + 0.32, r) * step(r, openRad + 0.38);
  
  col += vec3(0.4, 0.85, 1.0) * (ring * 0.7 + tick * 1.2);
  // Safe zone clear cut
  col *= smoothstep(openRad - 0.02, openRad + 0.05, r);

  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
