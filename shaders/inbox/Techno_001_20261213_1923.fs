/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gateOpening", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.1, "MAX": 1.2 },
    { "NAME": "beamIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "monolithCount", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "laserColor", "TYPE": "color", "DEFAULT": [1.0, 0.08, 0.15, 1.0] }
  ]
}*/
float sdBox(vec2 p, vec2 b) {
  vec2 d = abs(p) - b;
  return length(max(d, 0.0)) + min(max(d.x, d.y), 0.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = fract(TIME * speed / 8.0) * 6.2831853;
  float bPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.2 + audioBass * 0.3;

  vec2 p = abs(uv);
  float gateSlide = (sin(tLoop) * 0.18 + 0.2) * gateOpening + bPulse * 0.1;

  // Interlocking Brutalist blast pillars
  float pillarDist = 1e5;
  for (float i = 0.0; i < 4.0; i += 1.0) {
    if (i >= monolithCount * 0.5) break;
    float yOff = i * 0.22 - 0.33;
    float slide = (mod(i, 2.0) == 0.0 ? 1.0 : -1.0) * gateSlide;
    vec2 bPos = vec2(p.x - 0.55 - slide, uv.y - yOff);
    pillarDist = min(pillarDist, sdBox(bPos, vec2(0.22, 0.08)));
  }

  // 2.5D Metallic Lighting
  vec3 lightPos = vec3(0.0, sin(tLoop * 2.0) * 0.4, 0.4);
  vec2 eps = vec2(0.002, 0.0);
  float dC = pillarDist;
  float dX = sdBox(vec2(p.x + eps.x - 0.55, uv.y), vec2(0.22, 0.08)) - dC;
  float dY = sdBox(vec2(p.x - 0.55, uv.y + eps.x), vec2(0.22, 0.08)) - dC;
  vec3 norm = normalize(vec3(dX, dY, 0.08));
  vec3 lDir = normalize(lightPos - vec3(uv, 0.0));
  float diff = max(dot(norm, lDir), 0.0);
  float spec = pow(max(dot(reflect(-lDir, norm), vec3(0.0, 0.0, 1.0)), 0.0), 16.0);
  float metalMask = smoothstep(0.005, 0.0, pillarDist);
  vec3 monolithCol = (vec3(0.12, 0.14, 0.16) * diff + vec3(0.7) * spec) * metalMask;

  // High-contrast vertical & horizontal central lasers
  float vLaser = 0.004 / (abs(uv.x) + 0.006) * smoothstep(0.7, 0.2, abs(uv.y));
  float hGate = 0.003 / (abs(uv.y - sin(tLoop) * 0.35) + 0.008);
  float truss = smoothstep(0.02, 0.0, abs(fract(p.x * 8.0) - 0.5) * 0.04) * smoothstep(0.3, 0.0, pillarDist);

  vec3 laser = laserColor.rgb * (vLaser + hGate + truss * 0.5) * beamIntensity * (1.0 + bPulse);
  vec3 finalRgb = monolithCol + laser;

  // Layer 3 strict alpha rule: maximum channel clamping for additive overlays
  float alpha = clamp(max(finalRgb.r, max(finalRgb.g, finalRgb.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(clamp(finalRgb, 0.0, 1.0), alpha);
}
