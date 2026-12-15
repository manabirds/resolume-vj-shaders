/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Intricate Sci-Fi Mecha Plasma Reactor & Rotating Gears",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gearTeeth", "TYPE": "float", "DEFAULT": 16.0, "MIN": 8.0, "MAX": 32.0 },
    { "NAME": "reactorPulse", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 2.0 },
    { "NAME": "coreGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "plasmaColor", "TYPE": "color", "DEFAULT": [0.0, 0.85, 1.0, 1.0] },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
  float cycle = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 5.0) * 0.4 + audioBass * 0.5;
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  
  float gear1 = 0.55 + 0.04 * cos(a * gearTeeth + cycle);
  float mask1 = smoothstep(0.01, -0.01, abs(r - gear1) - 0.03);
  
  float gear2 = 0.38 + 0.03 * cos(a * (gearTeeth * 0.75) - cycle * 1.5);
  float mask2 = smoothstep(0.01, -0.01, abs(r - gear2) - 0.025);
  
  vec3 norm = normalize(vec3(cos(a * 4.0), sin(a * 4.0), 0.6));
  vec3 lightDir = normalize(vec3(cos(cycle), sin(cycle), 1.0));
  float spec = pow(max(dot(norm, lightDir), 0.0), 16.0);
  
  vec3 metal = vec3(0.2, 0.25, 0.3) + spec * vec3(0.7, 0.8, 1.0);
  
  float ringGlow = 0.01 / (abs(r - 0.22) + 0.008);
  float core = 0.025 / (r + 0.03) * reactorPulse * (1.0 + beat);
  
  vec3 col = metal * (mask1 + mask2);
  col += plasmaColor.rgb * (ringGlow * 0.6 + core) * coreGlow;
  
  float reticle = smoothstep(0.003, 0.0, abs(abs(uv.x) - abs(uv.y))) * step(r, 0.7) * 0.3;
  col += vec3(0.2, 0.8, 1.0) * reticle;

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
