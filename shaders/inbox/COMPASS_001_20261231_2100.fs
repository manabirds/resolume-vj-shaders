/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Tilted orbital rings and graduated degree ticks form an intricate celestial astrolabe compass around a clear center.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uTicks", "TYPE": "float", "DEFAULT": 72.0, "MIN": 24.0, "MAX": 144.0 },
    { "NAME": "uTilt", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
#ifdef GL_ES
precision highp float;
#endif

float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= uScale;
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  float t = TIME * uSpeed * 0.5;
  float midPulse = shapeAudio(audioMid + uAudioMid);
  
  vec3 col = vec3(0.0);
  
  // Center Safe Zone (Radius 0.35 pure black)
  if (r > 0.32) {
    // Outer Degree Tick Ring
    float tickAngle = mod(a * uTicks / 6.2831853, 1.0);
    float tickRing = smoothstep(0.48, 0.52, abs(r - 0.75)) * step(0.7, abs(tickAngle - 0.5) * 2.0);
    col += vec3(0.85, 0.7, 0.3) * tickRing * 0.8;
    
    // Concentric Ring
    float ring1 = smoothstep(0.012, 0.002, abs(r - 0.55));
    col += vec3(0.0, 0.8, 1.0) * ring1 * (1.0 + midPulse);
    
    // Tilted Orbital Ellipses (4 layers)
    for (int i = 0; i < 4; i++) {
      float fi = float(i);
      float rot = t * (0.5 + fi * 0.25) + fi * 1.5707963;
      float ca = cos(rot), sa = sin(rot);
      mat2 rotMat = mat2(ca, -sa, sa, ca);
      vec2 tuv = rotMat * uv;
      tuv.y /= max(0.2, uTilt + fi * 0.1);
      float tr = length(tuv);
      float orbit = smoothstep(0.008, 0.001, abs(tr - 0.45));
      vec3 oCol = mix(vec3(0.1, 0.9, 1.0), vec3(1.0, 0.8, 0.2), fi * 0.33);
      col += oCol * orbit * (0.9 + midPulse * 1.2);
    }
    
    // 4-Way Star Pointer
    float star = max(abs(uv.x) * step(abs(uv.y), 0.03), abs(uv.y) * step(abs(uv.x), 0.03));
    float starGlow = smoothstep(0.05, 0.0, star) * smoothstep(0.6, 0.1, r);
    col += vec3(1.0, 0.95, 0.85) * starGlow * 1.5;
  }
  
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
