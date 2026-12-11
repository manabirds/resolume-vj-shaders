/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.1, "MAX": 2.0 },
    { "NAME": "turbulence", "TYPE": "float", "DEFAULT": 2.2, "MIN": 0.5, "MAX": 4.0 },
    { "NAME": "saturation", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.3, "MAX": 1.8 },
    { "NAME": "vortexTwist", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 palette(float t) {
  vec3 a = vec3(0.5, 0.5, 0.5);
  vec3 b = vec3(0.5, 0.5, 0.5);
  vec3 c = vec3(1.0, 1.0, 1.0);
  vec3 d = vec3(0.0, 0.33, 0.67) + hueShift;
  return a + b * cos(6.2831853 * (c * t + d));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * speed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  vec2 tCircle = vec2(cos(t), sin(t));
  
  float r = length(uv);
  float theta = atan(uv.y, uv.x) + r * vortexTwist;
  vec2 p = vec2(cos(theta), sin(theta)) * r * turbulence;
  
  // Seamless multi-layer domain warping
  for (int i = 1; i < 4; i++) {
    float fi = float(i);
    p += vec2(
      sin(p.y * fi + tCircle.x * 1.5 + float(i)) / fi,
      cos(p.x * fi + tCircle.y * 1.5 - float(i)) / fi
    );
  }
  
  float plasmaVal = sin(p.x + p.y) * 0.5 + 0.5;
  plasmaVal += 0.25 * sin(length(p) * 2.5 - t);
  
  // Audio FFT responsive swell
  plasmaVal += (audioMed * 0.2 + audioHigh * 0.1);
  
  vec3 col = palette(plasmaVal + r * 0.4);
  col = mix(vec3(dot(col, vec3(0.33))), col, saturation);
  
  // Atmospheric layer 2 full-frame background (alpha = 1.0)
  col = col / (1.0 + col * 0.2);
  gl_FragColor = vec4(col, 1.0);
}
