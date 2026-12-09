/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "scale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "gearTeeth", "TYPE": "float", "DEFAULT": 12.0, "MIN": 6.0, "MAX": 24.0 },
    { "NAME": "coreEnergy", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "metallicGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "coreColor", "TYPE": "color", "DEFAULT": [0.0, 0.85, 1.0, 1.0] },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [1.0, 0.35, 0.05, 1.0] }
  ]
}*/

vec3 rgbHue(vec3 c, float shift) {
  const vec3 k = vec3(0.57735, 0.57735, 0.57735);
  float cosA = cos(shift * 6.2831853);
  return c * cosA + cross(k, c) * sin(shift * 6.2831853) + k * dot(k, c) * (1.0 - cosA);
}

float mapHeight(vec2 p, float t, float beat) {
  float r = length(p);
  float a = atan(p.y, p.x);
  float h = 0.0;

  // Outer Gear Ring
  float g1Rot = a + t * 0.5;
  float teeth1 = sin(g1Rot * gearTeeth) * 0.04;
  float ring1 = smoothstep(0.02, 0.0, abs(r - (0.85 + teeth1)));
  h = max(h, ring1 * 0.8);

  // Counter-Rotating Inner Turbine
  float g2Rot = a - t * 0.8;
  float blades = sin(g2Rot * (gearTeeth * 0.75) + r * 6.0) * 0.5 + 0.5;
  float ring2 = smoothstep(0.12, 0.0, abs(r - 0.6)) * blades;
  h = max(h, ring2 * 0.9);

  // Central Housing Ring
  float ring3 = smoothstep(0.015, 0.0, abs(r - 0.35));
  h = max(h, ring3 * 1.0);

  return h;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv /= max(scale, 0.001);

  float t = TIME * speed;
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.4 + 0.6 * audioBass);
  float audioBoost = 1.0 + audioVolume * 0.5;

  float r = length(uv);
  float a = atan(uv.y, uv.x);

  // 2.5D SDF Normal for metallic lighting
  vec2 eps = vec2(0.004, 0.0);
  float hC = mapHeight(uv, t, beatPulse);
  float hR = mapHeight(uv + eps.xy, t, beatPulse);
  float hU = mapHeight(uv + eps.yx, t, beatPulse);
  vec3 n = normalize(vec3((hC - hR) * 25.0, (hC - hU) * 25.0, 1.0));

  // Dynamic Orbiting Point Light
  vec3 lightPos = vec3(cos(t * 1.5) * 0.7, sin(t * 1.5) * 0.7, 0.6 + beatPulse * 0.3);
  vec3 pos = vec3(uv, hC * 0.2);
  vec3 lDir = normalize(lightPos - pos);
  vec3 vDir = vec3(0.0, 0.0, 1.0);
  vec3 hDir = normalize(lDir + vDir);

  float diff = max(dot(n, lDir), 0.0);
  float spec = pow(max(dot(n, hDir), 0.0), 24.0) * metallicGlow;
  float rim = pow(1.0 - max(dot(n, vDir), 0.0), 3.0) * 1.5;

  // Base Metallic & Mechanical Coloring
  vec3 metalCol = vec3(0.12, 0.14, 0.18) * (diff + 0.2) + vec3(0.9, 0.95, 1.0) * spec;
  metalCol += rgbHue(accentColor.rgb, hueShift) * rim * hC;

  // Core Plasma Glow & Reticle Beams
  float coreGlow = (0.04 / (max(r, 0.02) + 0.01)) * coreEnergy * (0.8 + beatPulse * 1.2);
  float plasmaRing = smoothstep(0.03, 0.0, abs(r - (0.2 + 0.05 * sin(t * 4.0))));
  
  // Crosshair / Targeting Reticle
  float reticle = smoothstep(0.003, 0.0, min(abs(uv.x), abs(uv.y))) * smoothstep(0.9, 0.3, r) * 0.6;
  float sweep = pow(max(0.0, sin(a - t * 2.0)), 12.0) * smoothstep(0.8, 0.1, r);

  vec3 cCol = rgbHue(coreColor.rgb, hueShift);
  vec3 aCol = rgbHue(accentColor.rgb, hueShift);

  vec3 color = metalCol * step(0.01, hC);
  color += cCol * (coreGlow + plasmaRing * 2.0 + sweep * 1.5) * audioBoost;
  color += aCol * reticle;
  
  // Center Core Burst
  float centerSpark = smoothstep(0.08, 0.0, r) * (1.5 + beatPulse * 2.5);
  color += vec3(1.0) * centerSpark;

  // Anti-whiteout tone mapping
  color = color / (1.0 + color * 0.35);

  // Layer 3 Alpha convention (max channel)
  float alpha = clamp(max(color.r, max(color.g, color.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(color, alpha);
}