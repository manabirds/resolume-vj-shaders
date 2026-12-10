/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "coreEnergy", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "metallicRoughness", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.1, "MAX": 1.0 },
    { "NAME": "gearTeeth", "TYPE": "float", "DEFAULT": 12.0, "MIN": 6.0, "MAX": 24.0 },
    { "NAME": "specularGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.1, 0.8, 1.0, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float gearSDF(vec2 p, float r, float teeth, float th) {
  float d = length(p) - r;
  float a = atan(p.y, p.x);
  float tooth = cos(a * teeth) * th;
  return d - tooth;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopT = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + audioBass * 0.7);
  
  float ang1 = loopT;
  float ang2 = -loopT * 0.75;
  mat2 rot1 = mat2(cos(ang1), -sin(ang1), sin(ang1), cos(ang1));
  mat2 rot2 = mat2(cos(ang2), -sin(ang2), sin(ang2), cos(ang2));
  
  vec2 p1 = rot1 * uv;
  vec2 p2 = rot2 * uv;
  
  float g1 = gearSDF(p1, 0.38, gearTeeth, 0.035);
  float g2 = gearSDF(p2, 0.26, gearTeeth * 0.75, 0.025);
  float ring = abs(length(uv) - 0.44) - 0.015;
  float core = length(uv) - (0.12 + beatPulse * 0.04);
  
  float mechaDist = min(max(g1, -g2), max(g2, -core));
  mechaDist = min(mechaDist, ring);
  
  vec3 lightPos = vec3(cos(loopT * 2.0) * 0.6, sin(loopT * 2.0) * 0.6, 0.8);
  vec3 p3d = vec3(uv, clamp(-mechaDist, 0.0, 0.08));
  vec3 N = normalize(vec3(dFdx(p3d.z), dFdy(p3d.z), 0.025));
  vec3 L = normalize(lightPos - p3d);
  vec3 V = vec3(0.0, 0.0, 1.0);
  vec3 H = normalize(L + V);
  
  float diff = max(dot(N, L), 0.0);
  float spec = pow(max(dot(N, H), 0.0), 32.0 / metallicRoughness);
  float rim = pow(1.0 - max(dot(N, V), 0.0), 2.5);
  
  vec3 baseCol = hsv2rgb(vec3(hueShift, 0.8, 0.9)) * primaryColor.rgb;
  vec3 metalCol = vec3(0.12, 0.15, 0.18) + diff * vec3(0.35) + spec * specularGlow * vec3(1.0, 0.95, 0.8);
  
  float gearMask = smoothstep(0.005, -0.005, mechaDist);
  float coreGlow = (0.015 / (abs(core) + 0.01)) * coreEnergy * (1.0 + beatPulse);
  float ringGlow = (0.005 / (abs(ring) + 0.008)) * specularGlow;
  
  vec3 finalCol = metalCol * gearMask;
  finalCol += (coreGlow + rim * 0.6) * baseCol;
  finalCol += ringGlow * vec3(1.0, 0.4, 0.1);
  
  gl_FragColor = vec4(clamp(finalCol, 0.0, 1.0), 1.0);
}
