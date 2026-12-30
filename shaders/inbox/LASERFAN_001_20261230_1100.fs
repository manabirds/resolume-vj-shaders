/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Tightly collimated fan arrays erupt upward from twin floor-anchored emitter pods, scissoring cleanly through pitch-black airspace as razor-edged shutter gates carve sharp shafts of light.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uEmitterCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 8.0 },
    { "NAME": "uFanSpread", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "uBeamDensity", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 14.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.78539816339;
  float aHigh = shapeAudio(uAudioHigh);
  
  vec3 col = vec3(0.0);
  float symX = abs(uv.x);
  vec2 p = vec2(symX, uv.y);
  
  const int MAX_EMITTERS = 4;
  for (int i = 0; i < MAX_EMITTERS; i++) {
    if (float(i) * 2.0 >= uEmitterCount) break;
    
    float eOffset = float(i) * 0.16;
    vec2 emitter = vec2(0.15 + eOffset, -0.55);
    vec2 dir = p - emitter;
    float dist = length(dir);
    
    if (p.y > emitter.y) {
      float ang = atan(dir.x, dir.y);
      float swing = sin(t * 1.5 + float(i) * 0.7) * 0.35 * uFanSpread;
      float fan = sin((ang + swing) * uBeamDensity * 3.14159265);
      float beam = exp(-abs(fan) * 12.0);
      
      float decay = 1.0 / (dist * 2.2 + 0.3);
      float strobe = smoothstep(0.2, 0.8, sin(t * 4.0 + float(i) * 2.1) + aHigh * 1.5);
      
      vec3 beamCol = mix(vec3(0.0, 0.95, 0.8), vec3(0.05, 1.0, 0.4), float(i) * 0.3);
      beamCol = mix(beamCol, vec3(1.0), 0.4 + aHigh * 0.5);
      
      col += beamCol * beam * decay * strobe * 1.8;
    }
  }
  
  col = col / (1.0 + col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
