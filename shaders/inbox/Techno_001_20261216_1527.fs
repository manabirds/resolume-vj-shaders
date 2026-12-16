/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "pillarCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0 },
    { "NAME": "slitGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "metalRoughness", "TYPE": "float", "DEFAULT": 24.0, "MIN": 4.0, "MAX": 64.0 },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [1.0, 0.15, 0.05, 1.0] },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed * 0.785398, 6.2831853);
  vec2 tCirc = vec2(cos(t), sin(t));
  
  // Perspective 3D corridor projection
  float fov = 1.0 / max(abs(uv.y) + 0.15, 0.01);
  vec2 p = vec2(uv.x * fov, fov);
  
  // Periodic monolith pillars
  float cellWidth = 3.14159265 / pillarCount;
  float cellId = floor(p.x / cellWidth);
  float localX = mod(p.x, cellWidth) - cellWidth * 0.5;
  
  // Rhythmic sliding blast motion synced to BPM
  float beatMotion = sin(tCirc.x * 2.0 + cellId * 1.5) * 0.4 * (1.0 + audioBass * 0.4);
  
  // Monolith shape SDF & Normal estimation
  float monolithSDF = abs(localX) - (0.16 + beatMotion * 0.08);
  vec3 n = normalize(vec3(sign(localX) * step(0.0, monolithSDF), (uv.y > 0.0 ? -1.0 : 1.0), 0.4));
  
  // Orbiting industrial point light
  vec3 lightDir = normalize(vec3(tCirc.x * 1.5, -0.4, 1.2));
  vec3 viewDir = normalize(vec3(0.0, uv.y, 1.0));
  vec3 halfVec = normalize(lightDir + viewDir);
  
  float diff = max(dot(n, lightDir), 0.0);
  float spec = pow(max(dot(n, halfVec), 0.0), metalRoughness);
  
  // Brutalist concrete & gunmetal base
  vec3 baseMat = vec3(0.12, 0.13, 0.15) * diff + vec3(0.7) * spec * 0.4;
  
  // Intense laser slit accents between monoliths
  float slit = 0.008 / (abs(monolithSDF) + 0.005);
  vec3 accent = accentColor.rgb;
  if(hueShift > 0.01) {
    accent = 0.5 + 0.5 * cos(hueShift * 6.2831853 + vec3(0.0, 2.094, 4.188));
  }
  
  vec3 col = baseMat + accent * slit * slitGlow * (1.0 + audioHigh * 0.8);
  
  // Floor/ceiling horizon fog falloff
  col *= smoothstep(0.02, 0.65, abs(uv.y));
  
  gl_FragColor = vec4(col, 1.0);
}
