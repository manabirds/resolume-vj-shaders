/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Sweeping Laser Scan Beams & Volumetric Streaks",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uBeamCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 1.0, "MAX": 16.0 },
    { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uSharpness", "TYPE": "float", "DEFAULT": 18.0, "MIN": 4.0, "MAX": 40.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = (mod(TIME * uSpeed, 8.0) / 8.0) * 6.2831853;
  
  vec2 origin = vec2(0.0, -0.6);
  vec2 p = uv - origin;
  
  vec3 col = vec3(0.0);
  float audioEnv = pow(clamp(uAudioLow + audioBass, 0.0, 1.0), 2.5) * 1.5;
  
  for (int i = 0; i < 16; i++) {
    if (float(i) >= uBeamCount) break;
    float fi = float(i);
    float offsetPhase = (fi / max(uBeamCount - 1.0, 1.0) - 0.5) * uSpread;
    
    float sweepAngle = sin(t + fi * 0.45) * 0.75 + offsetPhase;
    vec2 beamDir = vec2(sin(sweepAngle), cos(sweepAngle));
    
    float proj = dot(p, beamDir);
    if (proj < 0.0) continue;
    
    float distToLine = length(p - beamDir * proj);
    float beamCore = exp(-distToLine * uSharpness * 18.0);
    float beamGlow = exp(-distToLine * (uSharpness * 2.2)) * 0.4;
    
    vec3 beamCol = 0.5 + 0.5 * cos(vec3(0.0, 0.33, 0.67) * 6.28318 + fi * 0.2 + hueShift * 6.28318);
    beamCol = mix(beamCol, vec3(1.0), beamCore);
    
    col += beamCol * (beamCore * 2.2 + beamGlow) * (1.0 / (proj * 0.6 + 0.4)) * (1.0 + audioEnv);
  }
  
  col = col / (col + vec3(0.85));
  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
