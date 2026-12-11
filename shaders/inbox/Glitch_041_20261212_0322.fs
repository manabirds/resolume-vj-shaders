/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "sliceDensity", "TYPE": "float", "DEFAULT": 15.0, "MIN": 5.0, "MAX": 40.0 },
    { "NAME": "rgbSplit", "TYPE": "float", "DEFAULT": 0.05, "MIN": 0.0, "MAX": 0.2 },
    { "NAME": "glitchAmount", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.1, "MAX": 2.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 }
  ]
}*/
float hash12(vec2 p) {
  vec3 p3  = fract(vec3(p.xyx) * 0.1031);
  p3 += dot(p3, p3.yzx + 33.33);
  return fract((p3.x + p3.y) * p3.z);
}

float pattern(vec2 uv, float t) {
  float line = floor(uv.y * sliceDensity);
  float rnd = hash12(vec2(line, floor(t * 10.0)));
  float shift = step(0.6, rnd) * sin(rnd * 6.28 + t * 5.0) * glitchAmount;
  uv.x += shift;
  float grid = sin(uv.x * 30.0 + t * 10.0) * cos(uv.y * 20.0);
  return step(0.2, grid);
}

void main() {
  vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
  float tau = 6.2831853;
  float loopProgress = mod(TIME * speed, 8.0) / 8.0;
  float t = loopProgress * tau;
  
  float split = rgbSplit * (1.0 + audioHigh * 1.5);
  
  vec2 uvR = uv + vec2(split * sin(t), 0.0);
  vec2 uvG = uv;
  vec2 uvB = uv - vec2(split * cos(t), 0.0);
  
  float r = pattern(uvR, t);
  float g = pattern(uvG, t + 0.1);
  float b = pattern(uvB, t + 0.2);
  
  vec3 col = vec3(r, g, b);
  
  // Add horizontal neon bar streaks
  float bar = step(0.92, sin(uv.y * sliceDensity * 0.5 + t * 4.0));
  col += vec3(bar * 0.2, bar * 0.8, bar * 1.0) * glitchAmount;
  
  // Hue rotation
  float h = hueShift * tau;
  mat3 hueMat = mat3(
    0.299 + 0.701*cos(h) + 0.168*sin(h), 0.587 - 0.587*cos(h) + 0.330*sin(h), 0.114 - 0.114*cos(h) - 0.497*sin(h),
    0.299 - 0.299*cos(h) - 0.328*sin(h), 0.587 + 0.413*cos(h) + 0.035*sin(h), 0.114 - 0.114*cos(h) + 0.292*sin(h),
    0.299 - 0.300*cos(h) + 1.250*sin(h), 0.587 - 0.588*cos(h) - 1.050*sin(h), 0.114 + 0.886*cos(h) - 0.203*sin(h)
  );
  col = clamp(col * hueMat * glowIntensity, 0.0, 1.0);
  
  gl_FragColor = vec4(col, 1.0);
}
