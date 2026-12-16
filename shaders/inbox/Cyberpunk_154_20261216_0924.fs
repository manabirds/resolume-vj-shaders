/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gateDensity", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 16.0 },
    { "NAME": "glowWidth", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "laserSpread", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.1, "MAX": 1.2 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "electricCyan", "TYPE": "color", "DEFAULT": [0.0, 0.95, 1.0, 1.0] },
    { "NAME": "hotMagenta", "TYPE": "color", "DEFAULT": [1.0, 0.05, 0.6, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float hexDist(vec2 p) {
  p = abs(p);
  return max(abs(p.y), p.x * 0.8660254 + p.y * 0.5);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * speed, 8.0) / 8.0;
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (1.0 + audioBass * 1.5);

  vec3 col = vec3(0.0);
  vec2 symP = vec2(abs(uv.x), uv.y);

  // 1. High-Speed Hexagon Tunnel Gates
  float fov = 0.7;
  for (float i = 0.0; i < 8.0; i += 1.0) {
    float zProgress = fract(i / 8.0 + loopProgress);
    float z = zProgress * 4.0 + 0.15;
    float scale = fov / z;
    vec2 pGate = uv * scale;
    float d = hexDist(pGate);
    float beam = 0.012 / (abs(d - 0.8) + 0.008 * z);
    vec3 cGate = mix(electricCyan.rgb, hotMagenta.rgb, fract(i * 0.25 + hueShift));
    col += cGate * beam * smoothstep(4.0, 0.5, z) * glowWidth;
  }

  // 2. Mirror-Symmetric V-Shaped Stage Lasers
  for (float k = 0.0; k < 5.0; k += 1.0) {
    float sweep = sin(loopProgress * 6.2831853 + k * 0.6) * laserSpread;
    vec2 lOrigin = vec2(0.8 - k * 0.15, -0.6);
    vec2 dir = normalize(vec2(-0.4 - sweep, 0.9));
    vec2 pa = symP - lOrigin;
    float h = clamp(dot(pa, dir), 0.0, 2.0);
    float dLine = length(pa - dir * h);
    float laserBeam = (0.003 / (dLine + 0.002)) * (0.6 + beatPulse * 0.4);
    vec3 cLaser = mix(hotMagenta.rgb, electricCyan.rgb, k * 0.25);
    col += cLaser * laserBeam * glowWidth * (1.0 + audioHigh * 0.6);
  }

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
