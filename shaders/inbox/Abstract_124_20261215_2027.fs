/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-Saturation Psychedelic Neon Plasma Vortex Background",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "vortexTwist", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "plasmaScale", "TYPE": "float", "DEFAULT": 2.8, "MIN": 1.0, "MAX": 6.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "colorCycleSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * speed, 8.0) / 8.0;
  float loopAngle = loopProgress * 6.2831853;
  vec2 tCircle = vec2(cos(loopAngle), sin(loopAngle));
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.6 + 0.5 * audioBass);

  // Polar coordinate transformation with circular time vortex rotation
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  float twistedA = a + r * vortexTwist + tCircle.x * 1.5;

  vec2 p = vec2(cos(twistedA), sin(twistedA)) * r * plasmaScale;

  // Domain warped mathematical plasma
  float v1 = sin(p.x * 2.2 + tCircle.y * 2.0);
  float v2 = sin(p.y * 2.4 - tCircle.x * 2.0);
  float v3 = sin((p.x + p.y) * 1.8 + tCircle.x * 3.0);
  float v4 = sin(sqrt(p.x * p.x + p.y * p.y) * 4.0 - tCircle.y * 2.5);

  float plasma = (v1 + v2 + v3 + v4) * 0.25;

  // High-saturation psychedelic palette
  float colorIndex = fract(plasma * 0.6 + r * 0.5 + loopProgress * colorCycleSpeed + hueShift);
  vec3 col = hsv2rgb(vec3(colorIndex, 0.9, 0.95));

  // Soft center vignette so logos on Layer 2/3 pop cleanly
  float centerDim = smoothstep(0.0, 0.35, r);
  col *= mix(0.5, 1.0, centerDim);
  col *= (1.0 + beatPulse * 0.35) * glowIntensity;

  col = col / (1.0 + col * 0.25);
  gl_FragColor = vec4(col, 1.0);
}
