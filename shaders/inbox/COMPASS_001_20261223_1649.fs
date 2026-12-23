/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Celestial Astrolabe Tilted Orbit Compass",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uTicks", "TYPE": "float", "DEFAULT": 72.0, "MIN": 24.0, "MAX": 144.0 },
    { "NAME": "uTilt", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  vec2 p = uv / max(uScale, 0.01);
  float tLoop = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  float midBoost = shapeAudio(uAudioMid);
  
  float r = length(p);
  float theta = atan(p.y, p.x);
  
  vec3 col = vec3(0.0);
  
  // Base concentric astrolabe rings
  float dR1 = abs(r - 0.45);
  float dR2 = abs(r - 0.38);
  col += (smoothstep(0.003, 0.0, dR1) + 0.004 / (dR1 + 0.008)) * vec3(0.9, 0.75, 0.3);
  col += (smoothstep(0.002, 0.0, dR2) + 0.003 / (dR2 + 0.008)) * vec3(0.2, 0.8, 1.0);
  
  // Degree ticks
  float tickAngle = 6.2831853 / uTicks;
  float tickF = abs(mod(theta, tickAngle) - 0.5 * tickAngle);
  if (r > 0.38 && r < 0.45) {
    float tickLine = smoothstep(0.003, 0.0, tickF * r);
    col += tickLine * vec3(1.0, 0.85, 0.5) * 0.8;
  }
  
  // 4 Tilted Elliptical Orbit Rings
  for (int i = 0; i < 4; i++) {
    float fi = float(i);
    float angle = tLoop * (fi * 0.4 - 0.8) + fi * 0.785;
    mat2 rotM = mat2(cos(angle), -sin(angle), sin(angle), cos(angle));
    vec2 q = rotM * p;
    q.y /= max(1.0 - uTilt * 0.6, 0.1);
    float dEllip = abs(length(q) - (0.28 + fi * 0.04));
    float glow = (0.005 + midBoost * 0.008) / (dEllip + 0.008);
    col += (smoothstep(0.0025, 0.0, dEllip) + glow) * vec3(0.2, 0.9, 0.8);
  }
  
  // Central 8-ray star pointer
  float starDist = abs(sin(theta * 4.0)) * 0.15;
  float dStar = abs(r - starDist);
  col += (smoothstep(0.004, 0.0, dStar) + 0.003 / (dStar + 0.01)) * vec3(1.0, 0.9, 0.6);
  
  col = col / (col + vec3(1.0));
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
