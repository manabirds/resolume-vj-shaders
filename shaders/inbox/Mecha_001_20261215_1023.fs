/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "coreRadius", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.1, "MAX": 0.6 },
    { "NAME": "gearTeeth", "TYPE": "float", "DEFAULT": 16.0, "MIN": 8.0, "MAX": 32.0 },
    { "NAME": "plasmaGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "coreHue", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "reactorPulse", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 hsv(float h, float s, float v) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(vec3(h) + K.xyz) * 6.0 - K.www);
  return v * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), s);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed * 0.125, 1.0) * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * reactorPulse + audioBass * 0.4;

  float r = length(uv);
  float a = atan(uv.y, uv.x);

  vec3 col = vec3(0.0);

  // Outer Gear 1 (Clockwise)
  float a1 = a + t * 0.5;
  float gear1 = coreRadius + 0.18 + sin(a1 * gearTeeth) * 0.025;
  float dG1 = abs(r - gear1);
  float edge1 = 0.003 / (dG1 + 0.004);
  col += vec3(0.3, 0.8, 1.0) * edge1 * plasmaGlow;

  // Inner Gear 2 (Counter-Clockwise)
  float a2 = a - t * 0.7;
  float gear2 = coreRadius + 0.06 + sin(a2 * (gearTeeth * 0.75)) * 0.02;
  float dG2 = abs(r - gear2);
  float edge2 = 0.003 / (dG2 + 0.004);
  col += vec3(1.0, 0.35, 0.1) * edge2 * plasmaGlow;

  // Central Plasma Core & Turbine Blades
  float blade = abs(sin(a * 6.0 + t));
  float dCore = abs(r - coreRadius * (0.8 + beat * 0.2));
  float coreBeam = 0.004 / (dCore + 0.006) * (0.7 + blade * 0.5);
  vec3 cHsv = hsv(coreHue, 0.9, 1.0);
  col += cHsv * coreBeam * (1.2 + beat * 1.5);

  // Sweeping Laser Lock-On Crosshairs
  float crosshair = min(abs(uv.x), abs(uv.y));
  float chGlow = 0.0015 / (crosshair + 0.005) * smoothstep(0.45, 0.0, r);
  col += vec3(0.0, 1.0, 0.5) * chGlow * plasmaGlow;

  col = col / (1.0 + col * 0.55);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
