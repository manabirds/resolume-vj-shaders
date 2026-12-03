/*{
  "ISFVSN": "2.0",
  "CREDIT": "Antigravity VJ",
  "DESCRIPTION": "3D Lit Sci-Fi Mecha Reactor Core with counter-rotating gears, turbine blades, and metallic specular lighting",
  "CATEGORIES": ["Mecha", "Sci-Fi", "3D Lighting"],
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "gearScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "bladeCount", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "coreEnergy", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "metalGloss", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.1, "MAX": 2.0 },
    { "NAME": "lightAngle", "TYPE": "float", "DEFAULT": 0.25, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "pulse", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.5 }
  ]
}*/

#define PI 3.14159265359
#define TAU 6.28318530718

mat2 rot(float a) {
  float c = cos(a);
  float s = sin(a);
  return mat2(c, -s, s, c);
}

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float sdRing(vec2 p, float r, float w) {
  return abs(length(p) - r) - w;
}

float mechaHeight(vec2 p, float t, float blades, float pBeat) {
  float r = length(p);
  float a = atan(p.y, p.x);

  // Outer toothed gear ring
  float teeth1 = 0.035 * smoothstep(-0.3, 0.3, sin(a * floor(blades + 0.5) * 2.0 + t * 1.4));
  float outerGear = sdRing(p, 0.62 + teeth1, 0.075);

  // Mid counter-rotating turbine blades
  float a2 = a - t * 1.8;
  float bladeWave = abs(sin(a2 * floor(blades + 0.5))) * 0.05;
  float midRing = sdRing(p, 0.39 + bladeWave, 0.065);

  // Inner reactor housing
  float teeth3 = 0.02 * sin(a * 6.0 + t * 2.6);
  float innerGear = sdRing(p, 0.22 + teeth3 + pBeat * 0.02, 0.04);

  // Radial struts
  vec2 rp = rot(t * 0.6) * p;
  float ra = mod(atan(rp.y, rp.x), TAU / 4.0) - TAU / 8.0;
  float strut = max(abs(sin(ra)) * r - 0.022, abs(r - 0.42) - 0.24);

  float d = min(min(outerGear, midRing), min(innerGear, strut));
  return smoothstep(0.02, -0.02, d);
}

void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  uv /= max(gearScale, 0.3);

  float t = TIME * speed;
  float pBeat = 0.5 + 0.5 * sin(t * 4.0);
  float r = length(uv);
  float a = atan(uv.y, uv.x);

  // 2.5D SDF normal from finite differences for 3D metallic lighting
  float eps = 0.004;
  float hC = mechaHeight(uv, t, bladeCount, pBeat);
  float hX = mechaHeight(uv + vec2(eps, 0.0), t, bladeCount, pBeat);
  float hY = mechaHeight(uv + vec2(0.0, eps), t, bladeCount, pBeat);
  vec3 normal = normalize(vec3((hC - hX) * 18.0, (hC - hY) * 18.0, 1.0));

  // Orbiting 3D point light
  float la = lightAngle * TAU + t * 0.9;
  vec3 lightPos = vec3(cos(la) * 0.85, sin(la) * 0.85, 0.75);
  vec3 surfPos = vec3(uv, hC * 0.08);
  vec3 L = normalize(lightPos - surfPos);
  vec3 V = normalize(vec3(0.0, 0.0, 1.0) - surfPos);
  vec3 H = normalize(L + V);

  float diff = max(dot(normal, L), 0.0);
  float spec = pow(max(dot(normal, H), 0.0), 28.0) * metalGloss;
  float rim = pow(1.0 - max(dot(normal, V), 0.0), 2.5);

  vec3 metalBase = hsv2rgb(vec3(fract(hueShift + 0.58), 0.55, 0.25));
  vec3 neonRim   = hsv2rgb(vec3(fract(hueShift + 0.52), 0.9, 1.0));
  vec3 warmCore  = hsv2rgb(vec3(fract(hueShift + 0.05), 0.9, 1.0));

  vec3 col = vec3(0.0);
  if (hC > 0.01) {
    col += metalBase * (0.25 + diff * 0.9) * hC;
    col += vec3(0.92, 0.97, 1.0) * spec * 1.1 * hC;
    col += neonRim * rim * 0.85 * hC;
  }

  // Glowing reactor plasma core & energy rings
  float coreGlow = (0.045 / (abs(r - (0.11 + 0.025 * pBeat * pulse)) + 0.025)) * coreEnergy;
  float outerNeon = (0.014 / (abs(sdRing(uv, 0.76, 0.0)) + 0.012)) * coreEnergy;
  float sweep = pow(max(0.0, cos(a * 2.0 - t * 2.5)), 16.0) * smoothstep(0.85, 0.15, r);

  col += warmCore * coreGlow * 0.75;
  col += neonRim * outerNeon * 0.7;
  col += mix(neonRim, warmCore, 0.5) * sweep * (0.5 + 0.5 * pulse) * coreEnergy;

  // Soft highlight compression
  col = col / (1.0 + col * 0.35);
  col = clamp(col, 0.0, 1.0);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);

  gl_FragColor = vec4(col, alpha);
}
