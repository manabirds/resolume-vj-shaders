/*{
  "ISFVSN": "2.0",
  "TYPE": "IMAGE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gateWidth", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.1, "MAX": 0.9 },
    { "NAME": "panelDensity", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 16.0 },
    { "NAME": "neonColor", "TYPE": "color", "DEFAULT": [1.0, 0.1, 0.25, 1.0] },
    { "NAME": "rimGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
  float cycle = mod(TIME * speed, 8.0) / 8.0;
  float loopAngle = cycle * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 6.0) * (0.4 + 0.6 * audioBass);
  
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  
  float openAnim = sin(loopAngle) * 0.35 * (1.0 + beat * 0.3);
  float side = sign(uv.x);
  float posX = abs(uv.x) - openAnim;
  
  float panelY = fract(uv.y * panelDensity + cycle * 2.0) - 0.5;
  float rib = smoothstep(0.02, 0.0, abs(panelY) - 0.42);
  
  float dGate = max(posX - gateWidth, abs(uv.y) - 0.85);
  float isGate = step(dGate, 0.0);
  
  vec3 norm = vec3(0.0, 0.0, 1.0);
  norm.x = -side * smoothstep(0.0, 0.08, gateWidth - posX);
  norm.y = sin(panelY * 3.14159) * 0.4;
  norm = normalize(norm);
  
  vec3 lightPos = vec3(cos(loopAngle) * 0.8, sin(loopAngle * 2.0) * 0.6, 0.8 + beat * 0.5);
  vec3 fragPos = vec3(uv, 0.0);
  vec3 lDir = normalize(lightPos - fragPos);
  vec3 vDir = vec3(0.0, 0.0, 1.0);
  vec3 hDir = normalize(lDir + vDir);
  
  float diff = max(dot(norm, lDir), 0.0);
  float spec = pow(max(dot(norm, hDir), 0.0), 32.0);
  
  vec3 metal = vec3(0.12, 0.13, 0.16) * (diff * 0.7 + 0.3) + vec3(spec * 0.65);
  metal += rib * 0.15;
  
  float edge = 1.0 - smoothstep(0.0, 0.035, abs(dGate));
  vec3 nColor = neonColor.rgb;
  if (hueShift > 0.001) {
    nColor = mix(nColor, nColor.gbr, hueShift);
  }
  
  vec3 laserBeam = nColor * (0.015 / (abs(uv.x) + 0.02)) * (1.0 + beat * 1.5);
  vec3 finalColor = mix(laserBeam * 0.4, metal, isGate);
  finalColor += edge * nColor * rimGlow * (1.2 + beat * 1.5);
  
  gl_FragColor = vec4(finalColor, 1.0);
}
