/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gearTeeth", "TYPE": "float", "DEFAULT": 12.0, "MIN": 6.0, "MAX": 24.0 },
    { "NAME": "coreRadius", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.2, "MAX": 0.8 },
    { "NAME": "specularPower", "TYPE": "float", "DEFAULT": 32.0, "MIN": 8.0, "MAX": 64.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "pulseAmount", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float sdGear(vec2 p, float r, float teeth, float rot) {
  float a = atan(p.y, p.x) + rot;
  float d = length(p);
  float tooth = sin(a * teeth) * 0.04;
  return abs(d - r - tooth) - 0.025;
}

float map(vec2 p, float t, float bass) {
  float g1 = sdGear(p, coreRadius * 0.9, gearTeeth, t);
  float g2 = sdGear(p, coreRadius * 1.3, gearTeeth * 1.5, -t * 0.7);
  float ring = abs(length(p) - (coreRadius * 0.45 + bass * 0.05)) - 0.015;
  return min(ring, min(g1, g2));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float cycle = mod(TIME * speed, 8.0) / 8.0;
  float t = cycle * 6.2831853;
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * pulseAmount;
  float bass = audioBass * 0.4 + beatPulse * 0.3;

  float d = map(uv, t, bass);
  vec2 eps = vec2(0.003, 0.0);
  vec3 n = normalize(vec3(
    map(uv + eps.xy, t, bass) - map(uv - eps.xy, t, bass),
    map(uv + eps.yx, t, bass) - map(uv - eps.yx, t, bass),
    0.02
  ));

  vec3 lightPos = vec3(cos(t) * 0.6, sin(t) * 0.6, 0.5);
  vec3 l = normalize(lightPos - vec3(uv, 0.0));
  vec3 v = vec3(0.0, 0.0, 1.0);
  vec3 h = normalize(l + v);

  float diff = max(dot(n, l), 0.0);
  float spec = pow(max(dot(n, h), 0.0), specularPower);
  float rim = pow(1.0 - max(dot(n, v), 0.0), 3.0);

  float edge = smoothstep(0.02, 0.0, d);
  vec3 baseCol = hsv2rgb(vec3(fract(0.55 + hueShift), 0.8, 0.9));
  vec3 metalCol = vec3(0.3, 0.35, 0.4) * diff + vec3(1.0) * spec * 1.2;
  vec3 neonCol = baseCol * rim * 1.8;

  float glow = (0.015 / (abs(d) + 0.015)) * glowIntensity;
  float core = smoothstep(0.18 + bass * 0.08, 0.0, length(uv));
  vec3 coreCol = hsv2rgb(vec3(fract(0.08 + hueShift), 0.9, 1.0)) * core * (1.5 + bass);

  vec3 col = (metalCol + neonCol) * edge + baseCol * glow + coreCol;
  col = col / (1.0 + col * 0.25);

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
