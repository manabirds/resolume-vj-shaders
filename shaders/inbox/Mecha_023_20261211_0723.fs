/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Sci-Fi Mecha Reactor Core with 2.5D metallic normals and energy surges",
  "CREDIT": "VJ Shader Expert",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gearCount", "TYPE": "float", "DEFAULT": 12.0, "MIN": 6.0, "MAX": 24.0 },
    { "NAME": "metallicRoughness", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.1, "MAX": 1.0 },
    { "NAME": "coreRadius", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.1, "MAX": 0.7 },
    { "NAME": "laserGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "coreColor", "TYPE": "color", "DEFAULT": [0.0, 0.85, 1.0, 1.0] },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [1.0, 0.2, 0.4, 1.0] },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float sdGear(vec2 p, float r, float teeth, float th) {
  float a = atan(p.y, p.x);
  float d = length(p);
  float wave = sin(a * teeth) * 0.04;
  return abs(d - (r + wave)) - th;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float cycle = mod(TIME * speed, 8.0) / 8.0;
  float t = cycle * 6.2831853;
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.15 + 0.25 * audioBass);
  
  float dCore = length(uv) - (coreRadius + beatPulse * 0.1);
  float ang = atan(uv.y, uv.x);
  
  mat2 rot1 = mat2(cos(t), -sin(t), sin(t), cos(t));
  mat2 rot2 = mat2(cos(-t * 1.3), -sin(-t * 1.3), sin(-t * 1.3), cos(-t * 1.3));
  
  vec2 p1 = rot1 * uv;
  vec2 p2 = rot2 * uv;
  
  float g1 = sdGear(p1, 0.55, gearCount, 0.025);
  float g2 = sdGear(p2, 0.72, gearCount * 1.5, 0.02);
  
  vec3 n = vec3(0.0, 0.0, 1.0);
  float eps = 0.005;
  n.x = (sdGear(rot1 * (uv + vec2(eps, 0.0)), 0.55, gearCount, 0.025) - g1) / eps;
  n.y = (sdGear(rot1 * (uv + vec2(0.0, eps)), 0.55, gearCount, 0.025) - g1) / eps;
  n = normalize(n);
  
  vec3 lightDir = normalize(vec3(cos(t), sin(t), 0.8));
  float diff = max(dot(n, lightDir), 0.0);
  float spec = pow(max(dot(reflect(-lightDir, n), vec3(0.0, 0.0, 1.0)), 0.0), 32.0 / metallicRoughness);
  
  float gearMask1 = smoothstep(0.015, 0.0, g1);
  float gearMask2 = smoothstep(0.012, 0.0, g2);
  
  vec3 metalCol = vec3(0.3, 0.35, 0.4) * (diff + 0.25) + vec3(0.9, 0.95, 1.0) * spec;
  
  float coreGlow = 0.04 / (abs(dCore) + 0.02) * laserGlow;
  float spokes = pow(abs(cos(ang * 4.0 + t)), 8.0) * smoothstep(0.8, 0.2, length(uv));
  
  vec3 baseCore = mix(coreColor.rgb, accentColor.rgb, 0.5 + 0.5 * sin(t + length(uv) * 4.0));
  baseCore = hsv2rgb(fract(vec3(hueShift, 0.0, 0.0) + vec3(0.0, 0.85, 1.0)) * vec3(1.0, 1.0, 1.0)) * baseCore;
  
  vec3 finalCol = vec3(0.0);
  finalCol += metalCol * gearMask1;
  finalCol += metalCol * 0.8 * gearMask2;
  finalCol += baseCore * coreGlow;
  finalCol += accentColor.rgb * spokes * (0.8 + audioMed * 0.6);
  
  float reticle = smoothstep(0.005, 0.0, abs(length(uv) - 0.25)) * (0.6 + 0.4 * sin(ang * 16.0 + t * 2.0));
  finalCol += vec3(0.9, 1.0, 1.0) * reticle;
  
  float alpha = clamp(max(finalCol.r, max(finalCol.g, finalCol.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(finalCol, alpha);
}
