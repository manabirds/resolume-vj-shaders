/*{
  "ISFVSN": "2.0",
  "TYPE": "IMAGE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "rgbSplit", "TYPE": "float", "DEFAULT": 0.045, "MIN": 0.0, "MAX": 0.12 },
    { "NAME": "streamDensity", "TYPE": "float", "DEFAULT": 24.0, "MIN": 8.0, "MAX": 64.0 },
    { "NAME": "sliceDisplace", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "glowGain", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float hash12(vec2 p) {
  vec3 p3 = fract(vec3(p.xyx) * 0.1031);
  p3 += dot(p3, p3.yzx + 33.33);
  return fract((p3.x + p3.y) * p3.z);
}

float cyberPattern(vec2 p, float t) {
  vec2 id = floor(p);
  float rnd = hash12(id + floor(t * 8.0));
  float f = fract(p.y - t * 4.0 * (0.5 + rnd));
  float bar = step(0.65, rnd) * smoothstep(0.9, 0.98, 1.0 - abs(fract(p.x) - 0.5) * 2.0);
  float stream = step(0.5, rnd) * smoothstep(0.1, 0.0, f) * exp(-f * 4.0);
  return bar + stream;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopT = fract(TIME * speed / 8.0) * 6.2831853;
  float tCycle = TIME * speed;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.4 + 0.6 * audioBass);
  
  // Horizontal slicing displacement
  float sliceY = floor(uv.y * 32.0);
  float sliceRnd = hash12(vec2(sliceY, floor(tCycle * 4.0)));
  float displace = (step(0.82, sliceRnd) * (sliceRnd - 0.5) * 0.25) * (sliceDisplace + beat * 0.4);
  
  vec2 p = uv;
  p.x += displace;
  
  // Scale for cyber data stream
  vec2 gridUV = vec2(p.x * streamDensity, p.y * streamDensity * 0.35);
  
  // Dynamic RGB Chromatic Separation
  float split = rgbSplit * (1.0 + audioHigh * 1.2 + beat * 0.5);
  float rVal = cyberPattern(gridUV + vec2(split * 30.0, 0.0), tCycle);
  float gVal = cyberPattern(gridUV, tCycle + 0.02);
  float bVal = cyberPattern(gridUV - vec2(split * 30.0, 0.0), tCycle + 0.04);
  
  vec3 col = vec3(rVal, gVal, bVal) * glowGain * 1.4;
  
  // Center negative space & edge protection
  col *= smoothstep(0.1, 0.35, length(uv));
  
  // Layer 3 Max-channel Alpha for pure black pass-through in Resolume Add/Screen
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), alpha);
}
