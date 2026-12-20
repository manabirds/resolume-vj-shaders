/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Mecha reactor core with interlocking gears and plasma rings",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gearComplexity", "TYPE": "float", "DEFAULT": 12.0, "MIN": 6.0, "MAX": 24.0 },
    { "NAME": "plasmaIntensity", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "coreRadius", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.2, "MAX": 0.8 },
    { "NAME": "specularPower", "TYPE": "float", "DEFAULT": 32.0, "MIN": 8.0, "MAX": 64.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
vec3 rgb2hsv(vec3 c) {
  vec4 K = vec4(0.0, -1.0 / 3.0, 2.0 / 3.0, -1.0);
  vec4 p = mix(vec4(c.bg, K.wz), vec4(c.gb, K.xy), step(c.b, c.g));
  vec4 q = mix(vec4(p.xyw, c.r), vec4(c.r, p.yzx), step(p.x, c.r));
  float d = q.x - min(q.w, q.y);
  float e = 1.0e-10;
  return vec3(abs(q.z + (q.w - q.y) / (6.0 * d + e)), d / (q.x + e), q.x);
}

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float sdGear(vec2 p, float r, float teeth, float toothH, float tRot) {
  float a = atan(p.y, p.x) + tRot;
  float d = length(p) - r;
  float wave = cos(a * teeth) * toothH;
  return d - wave;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * speed, 8.0) / 8.0;
  float loopAngle = loopProgress * 6.2831853;
  float audioKick = pow(clamp(audioBass, 0.0, 1.0), 2.5);

  float r = length(uv);
  float phi = atan(uv.y, uv.x);

  float g1 = abs(sdGear(uv, coreRadius, gearComplexity, 0.025, loopAngle)) - 0.012;
  float g2 = abs(sdGear(uv, coreRadius * 0.65, gearComplexity * 0.75, 0.02, -loopAngle * 1.5)) - 0.01;
  float gearDist = min(g1, g2);

  vec2 eps = vec2(0.003, 0.0);
  float dgx = sdGear(uv + eps.xy, coreRadius, gearComplexity, 0.025, loopAngle) - sdGear(uv - eps.xy, coreRadius, gearComplexity, 0.025, loopAngle);
  float dgy = sdGear(uv + eps.yx, coreRadius, gearComplexity, 0.025, loopAngle) - sdGear(uv - eps.yx, coreRadius, gearComplexity, 0.025, loopAngle);
  vec3 n = normalize(vec3(dgx, dgy, 0.15));

  vec3 lightPos = vec3(cos(loopAngle * 2.0) * 0.6, sin(loopAngle * 2.0) * 0.6, 0.45);
  vec3 lDir = normalize(lightPos - vec3(uv, 0.0));
  vec3 vDir = vec3(0.0, 0.0, 1.0);
  vec3 hDir = normalize(lDir + vDir);
  float diff = max(dot(n, lDir), 0.0);
  float spec = pow(max(dot(n, hDir), 0.0), specularPower);

  float gearMask = smoothstep(0.015, 0.003, gearDist);
  vec3 gearCol = (vec3(0.12, 0.18, 0.25) + vec3(0.3, 0.4, 0.5) * diff + vec3(0.9, 0.95, 1.0) * spec) * gearMask;

  float plasmaRing1 = 0.006 / (abs(r - (coreRadius * 0.85 + audioKick * 0.05)) + 0.005);
  float plasmaRing2 = 0.004 / (abs(r - (coreRadius * 0.4 + audioKick * 0.03)) + 0.004);
  float blades = pow(max(cos(phi * 6.0 + loopAngle * 3.0), 0.0), 12.0) * smoothstep(coreRadius * 0.9, 0.1, r);
  float coreSpike = 0.003 / (abs(r - 0.08) + 0.003) * (1.0 + audioKick * 1.5);

  vec3 plasmaCol = vec3(0.1, 0.7, 1.0) * plasmaRing1 + vec3(0.0, 0.9, 0.8) * plasmaRing2;
  plasmaCol += vec3(0.3, 0.8, 1.0) * blades * 2.0 + vec3(0.8, 0.95, 1.0) * coreSpike;
  plasmaCol *= plasmaIntensity;

  float reticle = smoothstep(0.004, 0.001, abs(abs(uv.x) - 0.001)) * step(abs(uv.y), coreRadius * 1.15);
  reticle += smoothstep(0.004, 0.001, abs(abs(uv.y) - 0.001)) * step(abs(uv.x), coreRadius * 1.15);
  vec3 reticleCol = vec3(0.9, 0.2, 0.2) * reticle * (0.6 + 0.4 * sin(loopAngle * 4.0));

  vec3 col = gearCol + plasmaCol + reticleCol;
  col = col / (col + vec3(1.0));
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);

  if (hueShift > 0.0) {
    vec3 hsv = rgb2hsv(col);
    hsv.x = fract(hsv.x + hueShift);
    col = hsv2rgb(hsv);
  }

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
