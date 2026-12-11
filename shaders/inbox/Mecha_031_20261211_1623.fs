/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gearTeeth", "TYPE": "float", "DEFAULT": 16.0, "MIN": 8.0, "MAX": 32.0 },
    { "NAME": "metallicShine", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "plasmaGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "coreRadius", "TYPE": "float", "DEFAULT": 0.32, "MIN": 0.1, "MAX": 0.6 },
    { "NAME": "coreColor", "TYPE": "color", "DEFAULT": [0.0, 0.85, 1.0, 1.0] },
    { "NAME": "hazardColor", "TYPE": "color", "DEFAULT": [1.0, 0.45, 0.0, 1.0] }
  ]
}*/
float sdGear(vec2 p, float r, float teeth, float rot) {
  float a = atan(p.y, p.x) + rot;
  float rad = length(p);
  float tooth = smoothstep(-0.2, 0.2, sin(a * teeth)) * 0.05;
  return abs(rad - (r + tooth)) - 0.03;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);
  
  float r = length(uv);
  
  // Multiple interlocking counter-rotating mechanical gears
  float g1 = sdGear(uv, 0.7, gearTeeth, t);
  float g2 = sdGear(uv, 0.52, gearTeeth * 0.75, -t * 1.333);
  float g3 = sdGear(uv, 0.38, gearTeeth * 0.5, t * 2.0);
  
  // Turbine blades SDF
  float angle = atan(uv.y, uv.x);
  float blades = abs(sin(angle * 8.0 + t * 3.0)) * 0.06;
  float turbine = max(abs(r - 0.26) - 0.02, step(blades, 0.02));
  
  float gearSDF = min(min(g1, g2), min(g3, turbine));
  
  // 2.5D Analytical Normal & Specular Lighting
  vec2 eps = vec2(0.003, 0.0);
  float d1 = min(sdGear(uv + eps.xy, 0.52, gearTeeth * 0.75, -t * 1.333), sdGear(uv + eps.xy, 0.7, gearTeeth, t));
  float d2 = min(sdGear(uv - eps.xy, 0.52, gearTeeth * 0.75, -t * 1.333), sdGear(uv - eps.xy, 0.7, gearTeeth, t));
  float d3 = min(sdGear(uv + eps.yx, 0.52, gearTeeth * 0.75, -t * 1.333), sdGear(uv + eps.yx, 0.7, gearTeeth, t));
  float d4 = min(sdGear(uv - eps.yx, 0.52, gearTeeth * 0.75, -t * 1.333), sdGear(uv - eps.yx, 0.7, gearTeeth, t));
  
  vec3 N = normalize(vec3((d1 - d2), (d3 - d4), 0.015));
  vec3 L = normalize(vec3(cos(t * 2.0), sin(t * 2.0), 0.7));
  vec3 V = vec3(0.0, 0.0, 1.0);
  vec3 H = normalize(L + V);
  
  float diff = max(dot(N, L), 0.1);
  float spec = pow(max(dot(N, H), 0.0), 32.0) * metallicShine;
  
  // Base gunmetal mech color
  vec3 mechCol = vec3(0.12, 0.14, 0.16) * diff + vec3(0.8, 0.9, 1.0) * spec;
  float mechMask = smoothstep(0.015, 0.0, gearSDF);
  
  // Central Plasma Reactor Ring
  float plasmaRing = 0.01 / (abs(r - (coreRadius + beat * 0.06)) + 0.012);
  vec3 plasmaCol = mix(coreColor.rgb, hazardColor.rgb, sin(t + r * 10.0) * 0.5 + 0.5) * plasmaRing * plasmaGlow;
  
  vec3 finalColor = mechCol * mechMask + plasmaCol;
  finalColor += coreColor.rgb * (0.02 / (r + 0.08)) * plasmaGlow; // Center glow
  
  gl_FragColor = vec4(clamp(finalColor, 0.0, 1.0), 1.0);
}
