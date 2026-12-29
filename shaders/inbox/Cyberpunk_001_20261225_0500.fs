/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "High-speed 3D perspective neon tunnel of glowing hexagonal gates for EDM festival mainstage.",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.1, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "tunnelScale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= tunnelScale;

  float loopProg = mod(TIME * speed, 8.0) / 8.0;
  float zDepth = fract(loopProg + length(uv) * 0.1);

  float angle = atan(uv.y, uv.x);
  float radius = length(uv);

  float d = abs(sin(angle * 3.0 + zDepth * 12.831853));
  float pattern = smoothstep(0.1, 0.0, abs(radius - (zDepth * 1.5)));

  vec3 baseColor = hsv2rgb(vec3(hueShift + zDepth * 0.3 + audioBass * 0.2, 0.8, 1.0));
  vec3 col = baseColor * pattern * glowIntensity * (1.0 + audioVolume * 1.5);

  col += vec3(0.1, 0.5, 1.0) * (0.05 / radius);
  col = (1.0 - exp(-col * 1.3));

  gl_FragColor = vec4(col, 1.0);
}
