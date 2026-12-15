/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Brutalist Architectural Techno Gate Overlay",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "monolithScale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 2.0, "MAX": 8.0 },
    { "NAME": "gateOpening", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.05, "MAX": 0.8 },
    { "NAME": "rimSharpness", "TYPE": "float", "DEFAULT": 30.0, "MIN": 10.0, "MAX": 50.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "laserColor", "TYPE": "color", "DEFAULT": [0.0, 0.95, 1.0, 1.0] },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float boxSDF(vec2 p, vec2 b) {
  vec2 d = abs(p) - b;
  return length(max(d, 0.0)) + min(max(d.x, d.y), 0.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * speed, 8.0) / 8.0;
  float loopAngle = loopProgress * 6.2831853;
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.8 + 0.5 * audioBass);

  // Sliding heavy blast gate mechanism
  float slide = sin(loopAngle) * 0.15;
  vec2 leftGateUV = uv + vec2(gateOpening + slide, 0.0);
  vec2 rightGateUV = uv - vec2(gateOpening + slide, 0.0);

  // Monolith pillar structures with stepped bevels
  float dLeft = boxSDF(leftGateUV, vec2(0.4, 0.85));
  float dRight = boxSDF(rightGateUV, vec2(0.4, 0.85));
  float dGate = min(dLeft, dRight);

  // 2.5D SDF Normal computation for directional gunmetal reflection
  vec2 eps = vec2(0.004, 0.0);
  vec3 n = normalize(vec3(
    min(boxSDF(leftGateUV + eps.xy, vec2(0.4, 0.85)), boxSDF(rightGateUV + eps.xy, vec2(0.4, 0.85))) - dGate,
    min(boxSDF(leftGateUV + eps.yx, vec2(0.4, 0.85)), boxSDF(rightGateUV + eps.yx, vec2(0.4, 0.85))) - dGate,
    0.03
  ));

  vec3 lightDir = normalize(vec3(cos(loopAngle * 0.5) * 0.6, sin(loopAngle * 0.5) * 0.6, 0.8));
  vec3 viewDir = vec3(0.0, 0.0, 1.0);
  float diff = max(dot(n, lightDir), 0.0);
  float spec = pow(max(dot(reflect(-lightDir, n), viewDir), 0.0), 24.0);

  // Gunmetal Brutalist Material
  float insideMask = step(dGate, 0.0);
  vec3 gunmetal = (vec3(0.12, 0.14, 0.16) * diff + vec3(0.7, 0.75, 0.8) * spec) * insideMask;

  // Sharp neon rim edges
  float rim = exp(-abs(dGate) * rimSharpness) * 2.2;

  // Center laser vertical beam
  float laserBeam = 0.008 / (abs(uv.x) + 0.005) * step(abs(uv.y), 0.95);
  laserBeam *= (1.0 + beatPulse * 0.7);

  // Industrial horizontal circuit slit lines
  float slits = step(0.65, sin(uv.y * monolithScale * 12.0)) * insideMask * 0.35;

  vec3 lCol = laserColor.rgb;
  vec3 col = gunmetal + (rim + laserBeam) * lCol * glowIntensity + slits * lCol * 0.6;
  col = col / (1.0 + col * 0.4);

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
