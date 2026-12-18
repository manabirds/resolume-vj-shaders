/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-contrast Laser Scan Beams and Volumetric Streaks for Layer 3 Overlay",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uBeamCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 1.0, "MAX": 16.0 },
    { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uSharpness", "TYPE": "float", "DEFAULT": 18.0, "MIN": 4.0, "MAX": 40.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
vec3 aces(vec3 x) {
  float a = 2.51;
  float b = 0.03;
  float c = 2.43;
  float d = 0.59;
  float e = 0.14;
  return clamp((x * (a * x + b)) / (x * (c * x + d) + e), 0.0, 1.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5) * 1.5 + (audioBass * 0.8);
  
  vec3 accumColor = vec3(0.0);
  float count = min(uBeamCount, 16.0);
  
  for (int i = 0; i < 16; i++) {
    if (float(i) >= count) break;
    float fi = float(i);
    float angle = (fi / count) * 3.14159265 + sin(t + fi) * 0.3;
    vec2 dir = vec2(cos(angle), sin(angle));
    
    // Line distance function with horizontal spread
    float offset = sin(t * 1.5 + fi * 1.2) * uSpread;
    float d = abs(dot(uv, vec2(-dir.y, dir.x)) - offset);
    
    // Exponential razor-sharp core + volumetric light streak
    float beam = exp(-d * uSharpness) * (1.0 + audioBoost);
    float streak = exp(-d * 3.5) * 0.15;
    
    vec3 beamCol = mix(vec3(0.0, 0.95, 1.0), vec3(1.0, 0.15, 0.4), fi / count);
    accumColor += (beam + streak) * beamCol;
  }
  
  // Center focal lens flare
  float centerGlow = 0.03 / (length(uv) + 0.08) * (1.0 + audioBoost);
  accumColor += vec3(0.3, 0.7, 1.0) * centerGlow;
  
  vec3 col = aces(accumColor);
  
  // Smoothstep black-floor clipping for pure black negative space
  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
