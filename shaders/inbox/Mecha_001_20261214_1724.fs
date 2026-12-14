/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Sci-Fi Mecha Gear Reactor Core",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gearTeeth", "TYPE": "float", "DEFAULT": 16.0, "MIN": 8.0, "MAX": 32.0 },
    { "NAME": "metallicShininess", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.1, "MAX": 1.0 },
    { "NAME": "plasmaEnergy", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [0.0, 0.85, 1.0, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0/3.0, 1.0/3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float sdGear(vec2 p, float rBase, float teeth, float speedMult, float t) {
  float a = atan(p.y, p.x) + t * speedMult;
  float r = length(p);
  float tooth = sin(a * teeth) * 0.025;
  return abs(r - rBase + tooth) - 0.02;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0);

  float g1 = sdGear(uv, 0.55, gearTeeth, 1.0, t);
  float g2 = sdGear(uv, 0.38, gearTeeth * 0.75, -1.33, t);
  float g3 = sdGear(uv, 0.22, gearTeeth * 0.5, 2.0, t);
  float gears = min(min(g1, g2), g3);

  float eps = 0.004;
  vec2 eX = vec2(eps, 0.0);
  vec2 eY = vec2(0.0, eps);
  vec3 n = normalize(vec3(
    sdGear(uv + eX, 0.38, gearTeeth * 0.75, -1.33, t) - sdGear(uv - eX, 0.38, gearTeeth * 0.75, -1.33, t),
    sdGear(uv + eY, 0.38, gearTeeth * 0.75, -1.33, t) - sdGear(uv - eY, 0.38, gearTeeth * 0.75, -1.33, t),
    0.05
  ));

  vec3 lp = vec3(0.5 * cos(t), 0.5 * sin(t), 0.6);
  vec3 ld = normalize(lp - vec3(uv, 0.0));
  float diff = max(dot(n, ld), 0.0);
  vec3 vd = vec3(0.0, 0.0, 1.0);
  vec3 hd = normalize(ld + vd);
  float spec = pow(max(dot(n, hd), 0.0), 30.0 / metallicShininess);

  vec3 col = vec3(0.02, 0.03, 0.04);
  if (gears < 0.015) {
    vec3 steel = vec3(0.25, 0.28, 0.32);
    col = steel * (0.3 + 0.7 * diff) + vec3(0.95) * spec * 0.7;
  }

  float rCore = length(uv);
  float plasmaRing = abs(rCore - (0.12 + 0.04 * beat + 0.03 * audioBass));
  float plasmaGlow = exp(-plasmaRing * 35.0) * plasmaEnergy;

  float reticle = abs(abs(uv.x) - abs(uv.y)) * 0.5 + abs(rCore - 0.72);
  float reticleBeam = smoothstep(0.006, 0.0, reticle);

  vec3 neon = hsv2rgb(vec3(fract(0.55 + hueShift), 0.9, 1.0)) * accentColor.rgb;
  col += neon * plasmaGlow * 1.5;
  col += neon * reticleBeam * 0.8;

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
