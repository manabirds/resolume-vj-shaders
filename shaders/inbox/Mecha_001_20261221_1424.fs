/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] High-detail Sci-Fi Mecha reactor with counter-rotating gears and core.",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "scale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 2.0 },
    { "NAME": "gearTeeth", "TYPE": "float", "DEFAULT": 16.0, "MIN": 8.0, "MAX": 32.0 },
    { "NAME": "specularGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.85, 1.0, 1.0] }
  ]
}*/
float sdGear(vec2 p, float r, float teeth, float rot) {
  float an = atan(p.y, p.x) + rot;
  float rad = length(p);
  float tooth = 0.03 * sin(an * teeth);
  return rad - (r + tooth);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv /= max(scale, 0.1);
  float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;

  float g1 = abs(sdGear(uv, 0.38, gearTeeth, t * 0.4));
  float g2 = abs(sdGear(uv, 0.26, gearTeeth * 0.75, -t * 0.6));
  float g3 = abs(sdGear(uv, 0.15, gearTeeth * 0.5, t * 0.8));

  float w1 = g1 / max(fwidth(g1), 1e-4);
  float w2 = g2 / max(fwidth(g2), 1e-4);
  float w3 = g3 / max(fwidth(g3), 1e-4);

  float stroke = clamp(1.0 - w1 * 0.4, 0.0, 1.0) + clamp(1.0 - w2 * 0.4, 0.0, 1.0) + clamp(1.0 - w3 * 0.4, 0.0, 1.0);
  float glow = 0.002 * specularGlow / (g1 * g1 + 0.0004) + 0.0015 * specularGlow / (g2 * g2 + 0.0004);

  float reticle = smoothstep(0.005, 0.0, abs(uv.x)) * smoothstep(0.48, 0.35, length(uv)) +
                  smoothstep(0.005, 0.0, abs(uv.y)) * smoothstep(0.48, 0.35, length(uv));

  float core = 0.005 / max(dot(uv, uv) * 8.0 + 0.001, 1e-5);

  vec3 baseCol = primaryColor.rgb;
  vec3 col = baseCol * (stroke + glow * 0.8 + reticle * 0.6) + vec3(1.0, 0.9, 0.6) * core;

  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
