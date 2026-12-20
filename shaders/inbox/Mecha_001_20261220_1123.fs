/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gearTeeth", "TYPE": "float", "DEFAULT": 12.0, "MIN": 6.0, "MAX": 24.0 },
    { "NAME": "coreRadius", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.2, "MAX": 0.8 },
    { "NAME": "lightAngle", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 6.283 },
    { "NAME": "coreColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float a = atan(uv.y, uv.x);

  float loopProgress = mod(TIME * speed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  float kick = pow(clamp(audioBass, 0.0, 1.0), 2.5);

  float gear1 = abs(r - (coreRadius + 0.18)) - 0.04;
  gear1 -= 0.03 * sin(a * gearTeeth + t * 2.0);
  float gRing1 = smoothstep(0.015, 0.002, gear1);

  float gear2 = abs(r - (coreRadius + 0.05)) - 0.03;
  gear2 -= 0.025 * sin(a * (gearTeeth - 4.0) - t * 3.0);
  float gRing2 = smoothstep(0.012, 0.002, gear2);

  float turbine = sin(a * 8.0 - t * 4.0) * step(coreRadius * 0.4, r) * step(r, coreRadius * 0.95);
  turbine = pow(max(turbine, 0.0), 2.0);

  float reticle = abs(sin(a * 4.0 + t)) * step(coreRadius + 0.22, r) * step(r, coreRadius + 0.25);

  vec2 pCore = uv;
  vec3 N = normalize(vec3(pCore, sqrt(max(coreRadius * coreRadius - r * r, 0.001))));
  vec3 lightDir = normalize(vec3(cos(lightAngle + t), sin(lightAngle + t), 0.8));
  float diff = max(dot(N, lightDir), 0.0) * step(r, coreRadius);
  float spec = pow(max(dot(reflect(-lightDir, N), vec3(0.0, 0.0, 1.0)), 0.0), 16.0) * step(r, coreRadius);

  vec3 col = vec3(0.0);
  vec3 metal = vec3(0.35, 0.4, 0.45);
  col += (gRing1 + gRing2) * (metal * 0.8 + spec * 0.6);
  col += turbine * coreColor.rgb * 1.5;
  col += reticle * vec3(1.0, 0.3, 0.2) * 2.0;

  float coreGlow = (0.04 / (abs(r - coreRadius * 0.35) + 0.02)) * (1.0 + kick * 2.0);
  col += coreColor.rgb * coreGlow * glowIntensity;
  col += diff * metal * 0.5;

  if (hueShift > 0.001) {
    col = fract(col + hueShift);
  }
  col *= smoothstep(0.02, 0.08, max(col.r, max(col.g, col.b)));
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), alpha);
}
