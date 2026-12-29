/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "A kinetic stage lighting rig of symmetric glowing bars articulates through synchronized spatial sweeps against a pitch-black void.",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    {"NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.0, "MAX": 4.0},
    {"NAME": "uBarCount", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 12.0},
    {"NAME": "uSpread", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.3, "MAX": 1.4},
    {"NAME": "uStrobe", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0},
    {"NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0},
    {"NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true}
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
  float high = shapeAudio(uAudioHigh);
  
  vec2 p = vec2(abs(uv.x), uv.y);
  vec3 col = vec3(0.0);
  
  for (int i = 0; i < 12; i++) {
    if (float(i) >= uBarCount) break;
    float fi = float(i);
    float barY = (fi - 6.0) * 0.1 * uSpread + 0.1 * sin(t + fi);
    float barX = 0.3 + 0.2 * cos(t * 0.5 + fi);
    
    float d = length(p - vec2(barX, barY)) - 0.02;
    float fw = max(fwidth(d), 1e-4);
    float strobeGate = step(1.0 - uStrobe * 0.5, sin(t * 10.0 + fi * 2.0));
    float intensity = smoothstep(0.02, 0.0, d) * (0.5 + 0.5 * strobeGate);
    
    vec3 barCol = 0.5 + 0.5 * cos(6.2831853 * (vec3(0.1, 0.6, 0.9) + fi * 0.1 + t * 0.1));
    col += barCol * intensity * (1.0 + high * 3.0);
  }
  
  col = (1.0 - exp(-col * 1.3));
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
