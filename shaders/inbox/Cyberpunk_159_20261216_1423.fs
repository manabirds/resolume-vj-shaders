/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "EDM Mainstage Volumetric Neon Gates",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gateCount", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "laserSpread", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.95, 1.0, 1.0] },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [1.0, 0.05, 0.65, 1.0] }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv.x = abs(uv.x); // Perfect concert mirror symmetry

  float tLoop = mod(TIME * speed, 8.0) / 8.0;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (1.0 + audioBass * 0.9);

  vec3 col = vec3(0.0);
  vec3 cCyan = primaryColor.rgb;
  vec3 cPink = accentColor.rgb;

  // Moving 3D Hexagonal / Diamond gates flying forward
  float numGates = floor(gateCount);
  for (float i = 0.0; i < 16.0; i += 1.0) {
    if (i >= numGates) break;
    float z = mod(i / numGates - tLoop, 1.0);
    float pz = z * 2.8 + 0.12;
    vec2 guv = uv / pz;

    // Diamond / Hexagon shape SDF
    float d = max(abs(guv.x) * 0.866 + abs(guv.y) * 0.5, abs(guv.y)) - (0.55 + beat * 0.08);
    float edge = abs(d);
    float glow = (0.0035 / (edge * edge + 0.0006)) * smoothstep(2.5, 0.2, pz) * glowIntensity;

    vec3 gCol = mix(cCyan, cPink, fract(i * 0.25 + hueShift));
    col += gCol * glow * 0.45;
  }

  // Sweeping V-fan concert lasers
  float sweep = sin(tLoop * 6.2831853) * 0.35;
  for (float l = 0.0; l < 4.0; l += 1.0) {
    float angle = 0.3 + l * 0.22 * laserSpread + sweep;
    vec2 laserDir = vec2(sin(angle), cos(angle));
    float dLaser = abs(dot(uv - vec2(0.0, -0.45), vec2(-laserDir.y, laserDir.x)));
    float lGlow = (0.002 / (dLaser * dLaser + 0.0005)) * smoothstep(1.5, 0.0, abs(uv.y + 0.3));
    col += mix(cPink, cCyan, l * 0.3) * lGlow * glowIntensity * (1.0 + beat * 0.5);
  }

  col = (1.0 - exp(-col * 1.3));
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.35, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
