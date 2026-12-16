/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "swirlFactor", "TYPE": "float", "DEFAULT": 2.2, "MIN": 0.5, "MAX": 5.0 },
    { "NAME": "colorSaturation", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "glowPower", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "audioWarp", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * audioWarp * (0.3 + 0.7 * audioBass);
  float tLoop = mod(TIME * speed, 8.0) * 0.78539816;
  vec2 tCircle = vec2(cos(tLoop), sin(tLoop));

  // Vortex warp
  float r = length(uv);
  float theta = atan(uv.y, uv.x) + swirlFactor / (r + 0.25) + tLoop * 0.5;
  vec2 p = vec2(cos(theta), sin(theta)) * r * 2.5;

  // 4-layer harmonic plasma domain warp
  for(float i = 1.0; i <= 4.0; i++) {
    p += vec2(
      sin(p.y * 1.8 + tCircle.x * 2.0 + i) + beat * 0.2,
      cos(p.x * 1.8 + tCircle.y * 2.0 + i * 1.5)
    );
  }

  // Multi-frequency wave interference
  float v1 = sin(p.x + p.y + tLoop);
  float v2 = sin(length(p) * 2.0 - tLoop * 2.0);
  float v = 0.5 + 0.5 * sin(v1 + v2 + tLoop);

  // High-saturation neon grading
  vec3 colA = hsv2rgb(vec3(fract(hueShift + 0.5 + v * 0.4), colorSaturation, 1.0));
  vec3 colB = hsv2rgb(vec3(fract(hueShift + 0.85 - v * 0.3), colorSaturation, 0.95));
  vec3 col = mix(colA, colB, 0.5 + 0.5 * cos(v * 3.14159));

  col *= (0.75 + 0.5 * pow(v, 3.0)) * glowPower;
  col *= smoothstep(1.4, 0.3, r);
  col = col / (1.0 + col * 0.35);

  gl_FragColor = vec4(col, 1.0);
}
