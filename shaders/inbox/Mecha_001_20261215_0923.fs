/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "coreGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "gearTeeth", "TYPE": "float", "DEFAULT": 16.0, "MIN": 8.0, "MAX": 32.0 },
    { "NAME": "pulseSurge", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.1, 0.85, 1.0, 1.0] }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv) + 1e-4;
  float a = atan(uv.y, uv.x);

  float t = (mod(TIME * speed, 8.0) / 8.0) * 6.2831853;
  float surge = (pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.4 + audioBass * 0.4) * pulseSurge;

  // Inner toothed gear (CW rotation)
  float gear1 = 0.28 + 0.025 * sin(a * gearTeeth + t);
  float dGear1 = abs(r - gear1);
  float maskGear1 = smoothstep(0.015, 0.0, dGear1);

  // Outer counter-rotating toothed gear (CCW rotation)
  float gear2 = 0.45 + 0.03 * sin(a * (gearTeeth * 1.5) - t * 0.8);
  float dGear2 = abs(r - gear2);
  float maskGear2 = smoothstep(0.015, 0.0, dGear2);

  // High-energy central plasma core
  float core = smoothstep(0.12 + surge * 0.05, 0.0, r) * 2.2;

  // Sweeping reticle lock-on radar beams
  float sweep = pow(max(cos(a - t * 1.5), 0.0), 32.0) * smoothstep(0.5, 0.05, r);

  // Concentric turbine rings & ticks
  float ring1 = smoothstep(0.01, 0.0, abs(r - 0.36));
  float ticks = smoothstep(0.02, 0.0, abs(fract(a * 12.0 / 6.2831853) - 0.5) * 0.1) * ring1;

  // Metallic normal shading for gears
  vec3 N = normalize(vec3(cos(a), sin(a), 0.25));
  vec3 L = normalize(vec3(cos(t), sin(t), 0.8));
  float spec = pow(max(dot(N, L), 0.0), 16.0);

  vec3 baseColor = mix(primaryColor.rgb, vec3(1.0, 0.4, 0.1), hueShift);
  vec3 col = baseColor * (core + ring1 * 1.5 + sweep * 2.0);
  col += mix(vec3(0.5, 0.6, 0.7), baseColor, 0.5) * (maskGear1 + maskGear2) * (1.0 + spec * 1.2);
  col += vec3(0.9, 0.95, 1.0) * ticks * 1.4;

  col *= coreGlow * (1.0 + surge);
  col = col / (1.0 + col * 0.35);

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
