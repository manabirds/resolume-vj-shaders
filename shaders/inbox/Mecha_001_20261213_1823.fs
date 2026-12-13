/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gearTeeth", "TYPE": "float", "DEFAULT": 16.0, "MIN": 6.0, "MAX": 32.0 },
    { "NAME": "ringRadius", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.3, "MAX": 1.0 },
    { "NAME": "pulsePower", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "specularGain", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.85, 1.0, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float a = atan(uv.y, uv.x);

  float t = fract(TIME * speed * 0.125) * 6.2831853;
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * pulsePower + audioBass * 0.4;

  // Gear 1 (inner rotating gear)
  float a1 = a + t * 0.5;
  float gear1SDF = abs(r - (0.28 + beatPulse * 0.03)) - 0.04 - 0.02 * sin(a1 * gearTeeth);
  
  // Gear 2 (counter-rotating outer gear)
  float a2 = a - t * 0.3;
  float gear2SDF = abs(r - ringRadius) - 0.05 - 0.03 * sin(a2 * (gearTeeth * 1.5));

  // Sweeping radar / reticle beam
  float sweep = clamp(cos(a - t * 2.0), 0.0, 1.0);
  sweep = pow(sweep, 16.0) * smoothstep(0.75, 0.0, r);

  // Central Plasma Core
  float core = smoothstep(0.18 + beatPulse * 0.08, 0.01, r);

  // 2.5D Surface Normal Lighting for Metallic Depth
  vec2 grad = vec2(dFdx(gear2SDF), dFdy(gear2SDF));
  vec3 N = normalize(vec3(-grad * 8.0, 0.35));
  vec3 lightDir = normalize(vec3(cos(t), sin(t), 0.8));
  float diff = max(dot(N, lightDir), 0.0);
  vec3 viewDir = vec3(0.0, 0.0, 1.0);
  vec3 halfVec = normalize(lightDir + viewDir);
  float spec = pow(max(dot(N, halfVec), 0.0), 24.0) * specularGain;

  // Color Composite
  vec3 baseCol = hsv2rgb(vec3(fract(primaryColor.r + hueShift), 0.85, 1.0));
  vec3 neonOrange = hsv2rgb(vec3(fract(hueShift + 0.08), 0.95, 1.0));

  float g1Edge = smoothstep(0.018, 0.0, gear1SDF);
  float g2Edge = smoothstep(0.02, 0.0, gear2SDF);

  vec3 col = vec3(0.0);
  col += g2Edge * (baseCol * (diff * 0.8 + 0.2) + vec3(spec));
  col += g1Edge * neonOrange * (1.2 + beatPulse);
  col += core * mix(vec3(1.0), baseCol, 0.3) * (1.5 + beatPulse * 1.5);
  col += sweep * neonOrange * 1.2;
  col += (smoothstep(0.05, 0.0, abs(gear2SDF)) + smoothstep(0.04, 0.0, abs(gear1SDF))) * baseCol * 0.8;

  col = col / (1.0 + col * 0.5);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
