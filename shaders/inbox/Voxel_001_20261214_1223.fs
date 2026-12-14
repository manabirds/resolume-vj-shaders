/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "voxelScale", "TYPE": "float", "DEFAULT": 16.0, "MIN": 8.0, "MAX": 32.0 },
    { "NAME": "waveHeight", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "neonGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "wireColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopT = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 3.0) * (0.5 + 0.5 * audioBass);

  mat2 iso = mat2(1.0, -1.0, 0.57735, 0.57735);
  vec2 gv = iso * uv * voxelScale;
  vec2 id = floor(gv);
  vec2 f = fract(gv) - 0.5;

  vec2 centerWorld = (inverse(iso) * (id + 0.5)) / voxelScale;
  float dist = length(centerWorld);
  float wave = sin(dist * 7.0 - loopT + beat * 1.5) * waveHeight;

  vec2 p = f;
  float dTop = max(abs(p.x) * 0.866025 + abs(p.y) * 0.5, abs(p.y)) - 0.45;
  float dLeft = max(p.x, -p.y) - 0.35;
  float dRight = max(-p.x, -p.y) - 0.35;

  vec3 faceCol = vec3(0.0);
  if (p.y > 0.0 && abs(p.x) < 0.45) {
    faceCol = vec3(0.35 + 0.1 * wave);
  } else if (p.x < 0.0) {
    faceCol = vec3(0.18 + 0.08 * wave);
  } else {
    faceCol = vec3(0.24 + 0.09 * wave);
  }

  float edge = smoothstep(0.08, 0.01, abs(abs(p.x) * 0.866025 + abs(p.y) * 0.5 - 0.43));
  edge += smoothstep(0.06, 0.01, abs(p.x)) * step(p.y, 0.0);

  vec3 neonBase = hsv2rgb(vec3(fract(dist * 0.4 + hueShift + loopT * 0.1), 0.85, 1.0));
  vec3 glowRGB = mix(neonBase, wireColor.rgb, 0.4);

  vec3 finalColor = faceCol * 0.5 + glowRGB * edge * neonGlow * (1.1 + beat * 0.6);
  finalColor += glowRGB * exp(-abs(dTop) * 18.0) * 0.25 * neonGlow;

  finalColor *= smoothstep(1.4, 0.3, dist);
  gl_FragColor = vec4(finalColor, 1.0);
}
