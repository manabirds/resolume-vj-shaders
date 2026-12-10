/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-detail Sci-Fi Mecha Reactor Core with rotating toothed gears and neon lock-on elements",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "gearScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "lightAngle", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 6.2831853 },
    { "NAME": "laserGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "coreColor", "TYPE": "color", "DEFAULT": [0.0, 0.85, 1.0, 1.0] },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [1.0, 0.25, 0.1, 1.0] }
  ]
}*/
float sdGear(vec2 p, float r, float teeth, float t) {
  float a = atan(p.y, p.x) + t;
  float d = length(p);
  float tooth = 0.035 * sin(teeth * a);
  return abs(d - r + tooth) - 0.015;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= gearScale;
  float r = length(uv);
  float tLoop = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.25 + audioBass * 0.3;

  float g1 = sdGear(uv, 0.42, 16.0, tLoop * 0.5);
  float g2 = sdGear(uv, 0.30, 12.0, -tLoop * 0.7);
  float g3 = sdGear(uv, 0.18, 8.0, tLoop * 1.0);

  float ring1 = abs(r - 0.48) - 0.005;
  float ring2 = abs(r - 0.10) - 0.008;

  float aNorm = atan(uv.y, uv.x);
  float blades = abs(sin(6.0 * aNorm + tLoop * 1.5)) * step(0.12, r) * step(r, 0.28);
  float crosshairs = min(abs(uv.x), abs(uv.y)) * step(r, 0.46);

  vec2 lightPos = 0.45 * vec2(cos(tLoop + lightAngle), sin(tLoop + lightAngle));
  float lightDist = length(uv - lightPos);
  float spec = pow(max(1.0 - lightDist * 1.8, 0.0), 3.0) * 1.2;

  vec3 col = vec3(0.0);
  float glowGears = 0.006 / (min(min(g1, g2), g3) + 0.007);
  float glowRings = 0.004 / (min(ring1, ring2) + 0.005);
  float glowCross = 0.003 / (crosshairs + 0.008);

  col += coreColor.rgb * (glowGears * 0.9 + glowRings * 0.8);
  col += accentColor.rgb * (blades * 0.7 + glowCross * 0.6);
  col += vec3(spec) * (glowGears * 0.5 + 0.2);

  float centerCore = smoothstep(0.08 + beatPulse * 0.08, 0.0, r);
  col += (coreColor.rgb + vec3(0.3, 0.4, 0.5)) * centerCore * 2.5;

  col *= laserGlow;
  float h = fract(hueShift);
  vec3 rainbow = 0.5 + 0.5 * cos(6.2831853 * (h + vec3(0.0, 0.33, 0.67)));
  col = mix(col, col * rainbow, 0.2);

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
