/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Crisscrossing stage laser beams fire from symmetrical corner emitters creating intense additive white intersection nodes.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uSweepAmp", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.1, "MAX": 1.5 },
    { "NAME": "uBeamWidth", "TYPE": "float", "DEFAULT": 0.012, "MIN": 0.002, "MAX": 0.04 },
    { "NAME": "uEmitterSpread", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
#ifdef GL_ES
precision highp float;
#endif

float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= uScale;
  float t = TIME * uSpeed * 0.6;
  float bass = shapeAudio(audioBass + uAudioLow);
  
  vec3 col = vec3(0.0);
  
  // 6 Constant Beams Loop
  for (int i = 0; i < 6; i++) {
    float fi = float(i);
    float angle = t + fi * 1.04719755;
    vec2 dir = vec2(cos(angle), sin(angle));
    vec2 origin = vec2(sin(t * 0.5 + fi) * uEmitterSpread, cos(t * 0.7 - fi) * uEmitterSpread);
    
    vec2 pa = uv - origin;
    float h = dot(pa, dir);
    vec2 perp = pa - dir * clamp(h, -1.0, 1.0);
    float d = length(perp);
    
    float beam = smoothstep(uBeamWidth, 0.0, d) * smoothstep(1.5, 0.0, abs(h));
    vec3 beamCol = mix(vec3(0.0, 0.9, 1.0), vec3(0.9, 0.1, 0.9), mod(fi * 0.33, 1.0));
    col += beamCol * beam * (1.2 + bass * 1.5);
  }
  
  col = col / (1.0 + col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
