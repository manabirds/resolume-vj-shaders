/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gearTeeth", "TYPE": "float", "DEFAULT": 16.0, "MIN": 8.0, "MAX": 32.0 },
    { "NAME": "plasmaPower", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "specularBoost", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "coreColor", "TYPE": "color", "DEFAULT": [0.0, 0.85, 1.0, 1.0] },
    { "NAME": "laserColor", "TYPE": "color", "DEFAULT": [1.0, 0.2, 0.4, 1.0] }
  ]
}*/
float sdGear(vec2 p, float r1, float r2, float teeth, float t) {
  float a = atan(p.y, p.x) + t;
  float d = length(p);
  float tooth = smoothstep(-0.2, 0.2, sin(a * teeth)) * (r2 - r1);
  return abs(d - (r1 + tooth)) - 0.02;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopTime = mod(TIME * speed, 8.0);
  float t = (loopTime / 8.0) * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.7 + audioBass * 0.6;

  float r = length(uv);
  float g1 = sdGear(uv, 0.55, 0.62, floor(gearTeeth), t);
  float g2 = sdGear(uv, 0.38, 0.43, floor(gearTeeth * 0.75), -t * 1.5);
  float dRings = min(g1, g2);

  // 2.5D normal
  vec2 eps = vec2(0.003, 0.0);
  vec3 n = normalize(vec3(sdGear(uv + eps.xy, 0.55, 0.62, floor(gearTeeth), t) - g1, sdGear(uv + eps.yx, 0.55, 0.62, floor(gearTeeth), t) - g1, 0.04));
  vec3 lightDir = normalize(vec3(cos(t), sin(t), 0.5));
  float diff = max(dot(n, lightDir), 0.0);
  float spec = pow(max(dot(reflect(-lightDir, n), vec3(0.0, 0.0, 1.0)), 0.0), 16.0);

  // Reactor Core Plasma
  float coreFlare = (0.045 / (r + 0.06)) * plasmaPower * (1.2 + beat);
  vec3 col = coreColor.rgb * coreFlare;

  // Gear structure color
  float gearRim = smoothstep(0.03, 0.002, dRings);
  vec3 metalCol = vec3(0.1, 0.12, 0.16) * diff + vec3(0.8, 0.9, 1.0) * spec * specularBoost;
  col += mix(vec3(0.0), metalCol + coreColor.rgb * 0.5, gearRim);

  // Sweeping Lock-on Reticles & Laser Crosshairs
  float sweepAngle = mod(atan(uv.y, uv.x) - t * 2.0, 6.2831853);
  float radarBeam = smoothstep(6.0, 6.28, sweepAngle) * smoothstep(0.7, 0.2, r);
  col += laserColor.rgb * radarBeam * 0.8;

  gl_FragColor = vec4(col, 1.0);
}
