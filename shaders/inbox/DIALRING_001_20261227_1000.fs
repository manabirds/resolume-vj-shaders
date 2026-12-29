/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Precision-cut concentric chronograph rings tick sharply around an untouched pitch-black center circle, combining split radial telemetry arcs with razor-thin sweeping vernier indicators.",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.35, "MAX": 0.7 },
    { "NAME": "uRingCount", "TYPE": "float", "DEFAULT": 3.0, "MIN": 2.0, "MAX": 5.0 },
    { "NAME": "uTickDensity", "TYPE": "float", "DEFAULT": 60.0, "MIN": 24.0, "MAX": 120.0 },
    { "NAME": "uDirection", "TYPE": "float", "DEFAULT": 1.0, "MIN": -1.0, "MAX": 1.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
mat2 rot2D(float a) {
  float c = cos(a), s = sin(a);
  return mat2(c, -s, s, c);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv /= uScale;
  float r = length(uv);
  float ang = atan(uv.y, uv.x);
  
  float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  float dir = sign(uDirection);
  if (dir == 0.0) dir = 1.0;
  
  float kick = pow(clamp(uAudioLow + 0.3 * audioBass, 0.0, 1.0), 2.5);
  float hiPulse = pow(clamp(uAudioHigh + 0.3 * audioHigh, 0.0, 1.0), 2.5);
  
  vec3 col = vec3(0.0);
  float baseR = max(uCenterGap, 0.35);
  
  // Concentric segmented Chrono dial rings
  for (int i = 0; i < 4; i++) {
    if (float(i) >= uRingCount) continue;
    float fi = float(i);
    float curR = baseR + 0.05 + fi * 0.09;
    float dRing = abs(r - curR);
    
    // Sector split mask
    float ringSpeed = (fi * 0.3 + 0.4) * dir;
    float rotA = ang + t * ringSpeed;
    float sectorMask = step(0.2, fract(rotA * 0.477465));
    
    // Escapement-style stepped ticking ticks
    float stepT = floor(t * 8.0) / 8.0;
    float tickWave = cos((ang - stepT * ringSpeed) * (uTickDensity + fi * 16.0));
    float ticks = smoothstep(0.85, 0.98, tickWave) * smoothstep(0.015, 0.0, dRing);
    
    float ringLine = smoothstep(2.5 * fwidth(dRing), 0.0, dRing) * sectorMask;
    
    vec3 arcColor = mix(vec3(0.0, 0.8, 1.0), vec3(0.85, 0.95, 1.0), fi * 0.3);
    col += (ringLine * (1.0 + 2.0 * kick) + ticks * 1.4) * arcColor;
  }
  
  // Sweeping Vernier indicator needles
  vec2 needleP1 = rot2D(t * 1.2 * dir) * uv;
  float needle1 = smoothstep(2.0 * fwidth(needleP1.y), 0.0, abs(needleP1.y)) * smoothstep(baseR, baseR + 0.4, needleP1.x) * step(0.0, needleP1.x);
  
  vec2 needleP2 = rot2D(-t * 0.8 * dir) * uv;
  float needle2 = smoothstep(2.0 * fwidth(needleP2.y), 0.0, abs(needleP2.y)) * smoothstep(baseR, baseR + 0.3, needleP2.x) * step(0.0, needleP2.x);
  
  col += (needle1 * vec3(1.0, 0.3, 0.4) + needle2 * vec3(0.0, 1.0, 0.7)) * (1.2 + hiPulse * 1.5);
  
  // Strict center logo safe mask
  col *= smoothstep(baseR, baseR + 0.02, r);
  
  col = (1.0 - exp(-col * 1.3));
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
