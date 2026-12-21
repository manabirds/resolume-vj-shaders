/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Kinetic stage lighting rig with symmetric moving glowing bars.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uBarCount", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 12.0 },
    { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.3, "MAX": 1.4 },
    { "NAME": "uStrobe", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float sdCapsule(vec2 p, vec2 a, vec2 b, float r) {
  vec2 pa = p - a, ba = b - a;
  float h = clamp(dot(pa, ba) / dot(ba, ba), 0.0, 1.0);
  return length(pa - ba * h) - r;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  vec2 p = vec2(abs(uv.x), uv.y);
  
  float audioHit = pow(clamp(uAudioHigh + audioHigh * 0.9, 0.0, 1.0), 2.5);
  float tLoop = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  
  vec3 col = vec3(0.0);
  float activeBars = floor(clamp(uBarCount, 4.0, 12.0));
  
  for (int i = 0; i < 12; i++) {
    if (float(i) >= activeBars) break;
    float idx = float(i) / (activeBars - 1.0);
    float posX = 0.08 + idx * uSpread * 0.7;
    
    float tilt = sin(tLoop + idx * 3.14159) * 0.35;
    float slide = cos(tLoop * 2.0 + idx * 2.0) * 0.15;
    
    vec2 a = vec2(posX - sin(tilt) * 0.22, slide - cos(tilt) * 0.22);
    vec2 b = vec2(posX + sin(tilt) * 0.22, slide + cos(tilt) * 0.22);
    
    float d = sdCapsule(p, a, b, 0.003);
    
    float st = step(uStrobe * 0.5, fract(sin(idx * 78.233 + floor(TIME * 12.0)) * 43758.5453));
    if (uStrobe < 0.05) st = 1.0;
    
    float core = smoothstep(0.006, 0.001, d);
    float glow = 0.008 / (max(d, 0.001) + 0.008);
    
    vec3 baseColor = mix(vec3(0.0, 0.85, 1.0), vec3(1.0, 0.65, 0.1), idx + hueShift);
    vec3 barCol = mix(baseColor, vec3(1.0, 1.0, 1.0), core * 0.85);
    
    col += barCol * (glow * 0.7 + core * 1.5 + audioHit * 2.0) * st;
  }
  
  col = col / (col + vec3(1.0));
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
