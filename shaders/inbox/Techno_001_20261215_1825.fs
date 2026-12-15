/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Architectural Brutalist Industrial Monoliths & Lasers",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gateOpening", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.1, "MAX": 1.2 },
    { "NAME": "specularPower", "TYPE": "float", "DEFAULT": 32.0, "MIN": 8.0, "MAX": 64.0 },
    { "NAME": "laserGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 1.8 },
    { "NAME": "laserColor", "TYPE": "color", "DEFAULT": [1.0, 0.05, 0.1, 1.0] },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
  float cycle = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 6.0) + audioBass * 0.5;
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  
  float open = (sin(cycle) * 0.5 + 0.5) * gateOpening + beat * 0.1;
  vec2 gateUV = abs(uv);
  gateUV.x -= open * 0.5;
  
  float monolith = max(gateUV.x - 0.25, gateUV.y - 0.8);
  float gradX = smoothstep(-0.02, 0.02, gateUV.x - 0.25);
  
  vec3 norm = normalize(vec3(gradX * 0.8, (fract(gateUV.y * 12.0) - 0.5) * 0.4, 0.5));
  vec3 lightPos = vec3(cos(cycle * 2.0) * 0.8, sin(cycle * 2.0) * 0.8, 0.8);
  vec3 lightDir = normalize(lightPos - vec3(uv, 0.0));
  
  float diff = max(dot(norm, lightDir), 0.0);
  float spec = pow(max(dot(reflect(-lightDir, norm), vec3(0.0, 0.0, 1.0)), 0.0), specularPower);
  
  vec3 metal = vec3(0.12, 0.14, 0.16) * diff + vec3(0.8, 0.85, 0.9) * spec * 0.6;
  float gateMask = step(monolith, 0.0);
  
  float laserBeam = 0.004 / (abs(uv.y) + 0.005);
  laserBeam += 0.004 / (abs(uv.x) + 0.005);
  vec3 laser = laserColor.rgb * laserBeam * laserGlow * (0.8 + beat);
  
  vec3 col = metal * gateMask + laser;
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), alpha);
}
