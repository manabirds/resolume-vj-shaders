/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "LABEL": "Laser Scan Beams",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Razor-sharp laser beams overlay",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uBeamCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 1.0, "MAX": 16.0 },
    { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uSharpness", "TYPE": "float", "DEFAULT": 18.0, "MIN": 4.0, "MAX": 40.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopT = mod(TIME * uSpeed, 8.0) * 0.785398;
  float lowHit = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);

  vec3 col = vec3(0.0);
  int n = int(clamp(uBeamCount, 1.0, 16.0));
  for (int i = 0; i < 16; i++) {
    if (i >= n) break;
    float fi = float(i);
    float angle = sin(loopT + fi * 1.047) * uSpread + (fi - float(n) * 0.5) * 0.15;
    vec2 dir = vec2(cos(angle), sin(angle));
    float dist = abs(dot(uv, vec2(-dir.y, dir.x)));
    
    float core = exp(-dist * uSharpness * (1.0 + lowHit * 0.5));
    float halo = 0.003 / (dist + 0.015);
    
    vec3 beamCol = 0.5 + 0.5 * cos(vec3(0.0, 1.5, 3.0) + fi * 0.7 + hueShift * 6.283);
    col += beamCol * (core * 2.0 + halo) * (1.0 + lowHit * 0.9);
  }

  // ACES Filmic tonemapping
  col *= 0.6;
  col = (col * (2.51 * col + 0.03)) / (col * (2.43 * col + 0.59) + 0.14);
  col = clamp(col, 0.0, 1.0);
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = 1.0;
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  }
  gl_FragColor = vec4(col, alpha);
}
