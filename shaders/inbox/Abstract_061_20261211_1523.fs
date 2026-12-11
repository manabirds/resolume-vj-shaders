/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Psychedelic Iridescent Plasma Vortex Visual",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "vortexTwist", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "colorSaturation", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.3, "MAX": 1.0 },
    { "NAME": "waveFrequency", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "glowPower", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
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
  float loopProg = mod(TIME * speed, 8.0) / 8.0;
  float loopAngle = loopProg * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.2 + 0.8 * audioBass);

  float r = length(uv);
  float theta = atan(uv.y, uv.x);

  vec2 p = uv;
  for (int i = 1; i <= 3; i++) {
    float fi = float(i);
    p += vec2(
      sin(p.y * waveFrequency + loopAngle * fi * 0.5 + beat * 0.4),
      cos(p.x * waveFrequency - loopAngle * fi * 0.5)
    ) * (0.35 / fi);
  }

  float spiral = theta * 2.0 + r * vortexTwist - loopAngle;
  float plasma = sin(p.x * waveFrequency + loopAngle) * cos(p.y * waveFrequency + spiral);
  plasma += sin(r * 10.0 - loopAngle * 2.0);
  plasma = plasma * 0.5 + 0.5;

  float hue = fract(plasma * 0.7 + r * 0.4 + hueShift + loopProg);
  vec3 baseCol = hsv2rgb(vec3(hue, colorSaturation, 0.95));

  float bands = pow(sin(spiral * 3.0) * 0.5 + 0.5, 3.0);
  vec3 highlight = vec3(1.0, 0.95, 0.85) * bands * glowPower;

  vec3 col = baseCol * 0.85 + highlight * 0.5;
  col *= smoothstep(1.5, 0.2, r);

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
