/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Futuristic Mecha Reactor Core Visual Loop",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "coreGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "gearTeeth", "TYPE": "float", "DEFAULT": 16.0, "MIN": 8.0, "MAX": 32.0 },
    { "NAME": "energyPulse", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "neonColor", "TYPE": "color", "DEFAULT": [0.0, 0.85, 1.0, 1.0] },
    { "NAME": "coreColor", "TYPE": "color", "DEFAULT": [1.0, 0.35, 0.05, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float phi = atan(uv.y, uv.x);

  float t = fract(TIME * speed * 0.125 + phase * 0.25) * 6.2831853;
  float beatHop = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * energyPulse;

  float g1Rot = phi + t;
  float gear1 = smoothstep(0.02, 0.0, abs(r - 0.42 - sin(g1Rot * gearTeeth) * 0.025) - 0.025);
  float g2Rot = phi - t * 0.75;
  float gear2 = smoothstep(0.015, 0.0, abs(r - 0.28 - sin(g2Rot * (gearTeeth * 0.75)) * 0.02) - 0.018);
  float blades = smoothstep(0.03, 0.0, abs(sin(phi * 8.0 + t * 1.5)) * 0.04 - abs(r - 0.2));
  float plasmaRing = smoothstep(0.06, 0.0, abs(r - 0.14 - beatHop * 0.02));
  float lockon = smoothstep(0.015, 0.0, abs(sin(phi * 2.0 - t * 0.5)) * 0.015) * smoothstep(0.48, 0.44, r);

  vec2 n2D = uv / (r + 1e-4);
  vec3 normal = normalize(vec3(n2D * (1.0 - smoothstep(0.0, 0.45, r)), 0.6));
  vec3 lightDir = normalize(vec3(cos(t), sin(t), 0.8));
  float spec = pow(max(dot(normal, lightDir), 0.0), 16.0);

  vec3 metal = vec3(0.12, 0.14, 0.18) * (gear1 + gear2 + blades * 0.8);
  metal += spec * (gear1 + gear2) * 0.4;

  vec3 neon = neonColor.rgb * (gear1 * 0.7 + gear2 * 0.6 + lockon * 0.9);
  vec3 core = coreColor.rgb * (plasmaRing * 1.6 + (0.018 / (r + 0.02)) * coreGlow * (1.0 + beatHop + audioBass));

  vec3 col = metal + neon + core;
  col = hsv2rgb(hsv2rgb(col).xyz + vec3(hueShift, 0.0, 0.0));
  col = mix(col, col * col * 1.8, 0.25);

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
