/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uRingScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 2.0 },
    { "NAME": "uSpecularPow", "TYPE": "float", "DEFAULT": 32.0, "MIN": 8.0, "MAX": 64.0 },
    { "NAME": "uLaserGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uPulseGain", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
mat2 rot(float a) { float c = cos(a), s = sin(a); return mat2(c, -s, s, c); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv /= max(0.2, uRingScale);
  float loopProg = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = loopProg * 6.2831853;

  float r = length(uv);
  float theta = atan(uv.y, uv.x);

  vec3 col = vec3(0.0);
  vec3 lightDir = normalize(vec3(cos(t), sin(t), 0.7));

  // Inner Core Plasma
  float coreMask = smoothstep(0.18, 0.02, r);
  float coreEnergy = (0.015 / (r + 0.02)) * (0.8 + 0.2 * sin(r * 30.0 - t * 3.0));
  vec3 coreColor = mix(vec3(0.0, 0.8, 1.0), vec3(1.0, 0.3, 0.0), fract(theta / 6.2831853 + hueShift));
  col += coreColor * coreEnergy * coreMask * 1.5;

  // Counter-rotating gear 1
  vec2 p1 = rot(t * 0.8) * uv;
  float th1 = atan(p1.y, p1.x);
  float gear1SDF = abs(r - 0.32) - 0.04 - 0.02 * sin(th1 * 14.0);
  if (gear1SDF < 0.01) {
    vec3 n = normalize(vec3(p1, 0.15));
    float spec = pow(max(dot(reflect(-lightDir, n), vec3(0,0,1)), 0.0), uSpecularPow);
    col += (vec3(0.3, 0.4, 0.5) * max(dot(n, lightDir), 0.1) + spec * vec3(0.8, 0.9, 1.0));
  }

  // Outer heavy gear 2
  vec2 p2 = rot(-t * 0.5) * uv;
  float th2 = atan(p2.y, p2.x);
  float gear2SDF = abs(r - 0.45) - 0.035 - 0.018 * cos(th2 * 20.0);
  if (gear2SDF < 0.01) {
    vec3 n = normalize(vec3(p2, 0.2));
    float spec = pow(max(dot(reflect(-lightDir, n), vec3(0,0,1)), 0.0), uSpecularPow);
    col += (vec3(0.5, 0.4, 0.35) * max(dot(n, lightDir), 0.1) + spec * vec3(1.0, 0.8, 0.6));
  }

  // Sweeping Laser Crosshair
  vec2 pScan = rot(t) * uv;
  float reticle = exp(-abs(pScan.x) * 45.0) * step(abs(pScan.y), 0.55);
  reticle += exp(-abs(pScan.y) * 45.0) * step(abs(pScan.x), 0.55);
  col += vec3(0.0, 1.0, 0.8) * reticle * uLaserGlow * 1.2;

  // Audio Energy Surge
  float audioBoost = (pow(clamp(audioBass, 0.0, 1.0), 2.5) + pow(clamp(audioVolume, 0.0, 1.0), 2.0)) * uPulseGain;
  float pulseRing = exp(-abs(r - fract(loopProg * 2.0) * 0.55) * 60.0);
  col += vec3(1.0, 0.2, 0.4) * pulseRing * (1.0 + audioBoost * 2.0);

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
