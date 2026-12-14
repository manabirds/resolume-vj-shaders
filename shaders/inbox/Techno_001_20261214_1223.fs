/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gateWidth", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.2, "MAX": 1.0 },
    { "NAME": "metalReflect", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 1.5 },
    { "NAME": "laserGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [0.0, 0.95, 1.0, 1.0] },
    { "NAME": "strobe", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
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
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.6 + 0.4 * audioBass);

  vec2 p = uv;
  p.x = abs(p.x);

  float slide = sin(loopT) * 0.12 + beatPulse * 0.05;
  float dPillar = p.x - (gateWidth + slide);
  float dBeam = abs(p.y) - 0.08;
  float dBrute = max(abs(p.x - 0.45) - 0.15, abs(p.y) - 0.65);

  float teeth = sin(p.y * 36.0 + loopT * 2.0) * 0.015;
  float dGate = dPillar + teeth;

  vec3 norm = normalize(vec3(dGate * 12.0, dBeam * 8.0, 1.0));
  vec3 lightDir = normalize(vec3(cos(loopT * 2.0), sin(loopT * 1.5), 0.8));
  vec3 viewDir = vec3(0.0, 0.0, 1.0);
  vec3 halfV = normalize(lightDir + viewDir);

  float diff = max(dot(norm, lightDir), 0.0) * 0.55;
  float spec = pow(max(dot(norm, halfV), 0.0), 32.0) * metalReflect;

  float edge = smoothstep(0.02, 0.002, abs(dGate));
  float edgeBeam = smoothstep(0.02, 0.002, abs(dBeam));
  float edgeBrute = smoothstep(0.015, 0.002, abs(dBrute));

  vec3 baseAccent = hsv2rgb(vec3(fract(hueShift + 0.55), 0.85, 1.0));
  vec3 neonCol = mix(accentColor.rgb, baseAccent, 0.35);

  vec3 col = vec3(0.0);
  if (dGate < 0.0 || dBrute < 0.0) {
    col = vec3(0.12, 0.13, 0.15) * (diff + 0.2) + vec3(spec);
    float rib = step(0.65, sin(p.y * 80.0));
    col *= (0.75 + 0.25 * rib);
  }

  float laserCore = edge + edgeBeam * 0.7 + edgeBrute * 0.5;
  col += neonCol * laserCore * laserGlow * (1.2 + beatPulse * 0.8);
  col += neonCol * (exp(-abs(dGate) * 45.0) + exp(-abs(dBeam) * 55.0)) * 0.45 * laserGlow;

  if (strobe > 0.01) {
    col += vec3(sin(TIME * 60.0) * 0.5 + 0.5) * strobe * 0.3;
  }

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
