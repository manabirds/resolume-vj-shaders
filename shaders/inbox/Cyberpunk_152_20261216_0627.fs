/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "Mainstage EDM Neon Laser Gates",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "gateDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "electricCyan", "TYPE": "color", "DEFAULT": [0.0, 0.95, 1.0, 1.0] },
    { "NAME": "hotMagenta", "TYPE": "color", "DEFAULT": [1.0, 0.05, 0.65, 1.0] },
    { "NAME": "laserFanCount", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 13.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0/3.0, 1.0/3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float hexSDF(vec2 p, float r) {
  const vec3 k = vec3(-0.866025404, 0.5, 0.577350269);
  p = abs(p);
  p -= 2.0 * min(dot(k.xy, p), 0.0) * k.xy;
  p -= vec2(clamp(p.x, -k.z * r, k.z * r), r);
  return length(p) * sign(p.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float cycle = mod(TIME * speed, 8.0) / 8.0;
  float loopTheta = cycle * 6.2831853;
  float bass = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.5 * audioBass);

  vec3 col = vec3(0.015, 0.01, 0.025);
  float count = 8.0 * gateDensity;
  for(float i = 1.0; i <= 8.0; i += 1.0) {
    float progress = fract(cycle + i / count);
    float z = progress * 4.0;
    float scale = 1.0 / (z * 0.8 + 0.1);
    vec2 gateUv = uv * scale;

    float d = abs(hexSDF(gateUv, 1.2 + bass * 0.2));
    float beam = 0.012 / (d + 0.008);
    vec3 gateColor = mix(electricCyan.rgb, hotMagenta.rgb, fract(i * 0.25 + loopTheta * 0.15));
    float fog = smoothstep(4.0, 0.4, z) * smoothstep(0.0, 0.2, z);
    col += gateColor * beam * fog * 0.18 * glowIntensity;
  }

  vec2 mirrorUv = vec2(abs(uv.x), uv.y);
  float angle = atan(mirrorUv.y, mirrorUv.x);
  float fan = abs(sin(angle * laserFanCount - loopTheta));
  float fanRay = smoothstep(0.92, 0.99, fan) * smoothstep(0.05, 0.8, length(uv));
  col += electricCyan.rgb * fanRay * 0.5 * glowIntensity;

  float floorY = -uv.y - 0.45;
  if (floorY > 0.0) {
    float fZ = 1.0 / floorY;
    vec2 grid = vec2(uv.x * fZ, fZ - cycle * 8.0);
    float line = smoothstep(0.08, 0.02, abs(fract(grid.x) - 0.5)) + smoothstep(0.08, 0.02, abs(fract(grid.y) - 0.5));
    col += hotMagenta.rgb * line * exp(-fZ * 0.25) * 0.25;
  }

  col = hsv2rgb(vec3(fract(hueShift + 0.5), 0.85, 1.0)) * col.r * 0.2 + col * 0.85;
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
