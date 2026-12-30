/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Pairs of high-intensity laser beams shoot from perimeter turret mounts, slicing cleanly through the darkness to generate blinding additive flare junctions wherever beams intersect.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uSweepAmp", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uBeamWidth", "TYPE": "float", "DEFAULT": 0.008, "MIN": 0.002, "MAX": 0.03 },
    { "NAME": "uEmitterSpread", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float lineDist(vec2 p, vec2 a, vec2 b) {
  vec2 pa = p - a, ba = b - a;
  float h = clamp(dot(pa, ba) / max(dot(ba, ba), 0.0001), 0.0, 1.0);
  return length(pa - ba * h);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  
  float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  
  float audioKick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  
  vec2 p = uv * uScale;
  vec3 col = vec3(0.0);
  
  const int NUM_BEAMS = 6;
  for (int i = 0; i < NUM_BEAMS; i++) {
    float fi = float(i);
    float angle = t * (0.5 + fi * 0.1) + fi * 1.047;
    vec2 a = vec2(cos(angle), sin(angle)) * uEmitterSpread;
    vec2 b = vec2(cos(angle + 1.57), sin(angle + 1.57)) * uSweepAmp;
    
    float d = lineDist(p, a, b);
    float beam = smoothstep(uBeamWidth * (1.0 + audioKick), 0.0, d);
    beam = pow(beam, uGlow);
    
    vec3 beamCol = mix(vec3(0.0, 0.8, 1.0), vec3(1.0, 0.2, 0.8), fract(fi * 0.3));
    col += beamCol * beam;
  }
  
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  
  col = col / (1.0 + col);
  
  float alpha = 1.0;
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  }
  
  gl_FragColor = vec4(col, alpha);
}
