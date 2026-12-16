/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "gearTeeth", "TYPE": "float", "DEFAULT": 12.0, "MIN": 6.0, "MAX": 24.0 },
    { "NAME": "coreRadius", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.4, "MAX": 1.5 },
    { "NAME": "metallicRoughness", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.1, "MAX": 1.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.85, 1.0, 1.0] },
    { "NAME": "coreEnergyColor", "TYPE": "color", "DEFAULT": [1.0, 0.4, 0.05, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float sdGear(vec2 p, float r, float teeth, float toothDepth) {
  float ang = atan(p.y, p.x);
  float len = length(p);
  float tPattern = cos(ang * teeth) * toothDepth;
  return len - (r + tPattern);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);
  
  vec3 col = vec3(0.02, 0.03, 0.04);
  float len = length(uv);
  
  // Orbiting 3D Point Light for Metallic 2.5D Shading
  vec3 lightPos = vec3(cos(tLoop) * 0.7, sin(tLoop) * 0.7, 0.6);
  vec3 eyePos = vec3(0.0, 0.0, 1.5);
  
  // Outer Gear Assembly (Clockwise)
  float rOuter = 0.55 * coreRadius;
  mat2 rotOut = mat2(cos(tLoop * 0.5), -sin(tLoop * 0.5), sin(tLoop * 0.5), cos(tLoop * 0.5));
  vec2 uvOut = rotOut * uv;
  float dGear1 = abs(sdGear(uvOut, rOuter, gearTeeth, 0.035)) - 0.04;
  
  // Inner Gear Assembly (Counter-Clockwise)
  float rInner = 0.35 * coreRadius;
  mat2 rotIn = mat2(cos(-tLoop * 0.75), -sin(-tLoop * 0.75), sin(-tLoop * 0.75), cos(-tLoop * 0.75));
  vec2 uvIn = rotIn * uv;
  float dGear2 = abs(sdGear(uvIn, rInner, gearTeeth * 0.666, 0.025)) - 0.03;
  
  // Metallic Normal & Shading Computation
  float gearComb = min(dGear1, dGear2);
  if (gearComb < 0.02) {
    vec2 dN = vec2(dGear1 - abs(sdGear(uvOut + vec2(0.003, 0.0), rOuter, gearTeeth, 0.035)),
                   dGear1 - abs(sdGear(uvOut + vec2(0.0, 0.003), rOuter, gearTeeth, 0.035))) / 0.003;
    vec3 N = normalize(vec3(dN, 0.3));
    vec3 P = vec3(uv, 0.0);
    vec3 L = normalize(lightPos - P);
    vec3 V = normalize(eyePos - P);
    vec3 H = normalize(L + V);
    
    float diff = max(dot(N, L), 0.0);
    float spec = pow(max(dot(N, H), 0.0), 32.0 / metallicRoughness);
    float rim = pow(1.0 - max(dot(N, V), 0.0), 2.5);
    
    vec3 metalCol = vec3(0.2, 0.25, 0.3) * (0.3 + 0.7 * diff) + vec3(0.9, 0.95, 1.0) * spec * 0.8 + primaryColor.rgb * rim * 0.6;
    col = mix(col, metalCol, smoothstep(0.01, -0.01, gearComb));
  }
  
  // Glowing Central Plasma Reactor Core
  float coreDist = len / (0.16 * coreRadius + 0.03 * beatPulse);
  float plasma = exp(-coreDist * 2.8) * (1.2 + 1.0 * beatPulse);
  vec3 plasmaCol = mix(coreEnergyColor.rgb, primaryColor.rgb, 0.5 + 0.5 * sin(tLoop + len * 15.0));
  col += plasmaCol * plasma * glowIntensity;
  
  // Sweep Radar & HUD Reticles
  float radAngle = atan(uv.y, uv.x);
  float sweepBlade = pow(max(0.0, cos(radAngle - tLoop * 2.0)), 12.0) * smoothstep(0.7, 0.2, len);
  col += primaryColor.rgb * sweepBlade * 0.6 * glowIntensity;
  
  // High-frequency Ring Grooves
  float rings = smoothstep(0.02, 0.0, abs(sin(len * 40.0 - tLoop * 4.0))) * smoothstep(0.65, 0.25, len);
  col += vec3(0.8, 0.95, 1.0) * rings * 0.25;
  
  col = col / (1.0 + col * 0.4);
  gl_FragColor = vec4(col, 1.0);
}
