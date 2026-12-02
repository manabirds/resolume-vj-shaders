/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Intricate 2.5D Cyber Machine Core with interlocking gears and pistons",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "gearCount", "TYPE": "float", "DEFAULT": 12.0, "MIN": 6.0, "MAX": 24.0 },
    { "NAME": "coreRadius", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.1, "MAX": 0.8 },
    { "NAME": "pistonPulsation", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "neonGlow", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 }
  ]
}*/

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float sdGear(vec2 p, float r, float teeth, float t) {
  float d = length(p) - r;
  float angle = atan(p.y, p.x) + t;
  float tooth = sin(angle * teeth) * 0.04;
  return d - tooth;
}

void main() {
  vec2 st = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = TIME * speed;
  
  vec3 finalColor = vec3(0.01, 0.02, 0.04);
  
  // Base background grid / circuit lines
  vec2 gv = fract(st * 10.0) - 0.5;
  float grid = smoothstep(0.48, 0.5, max(abs(gv.x), abs(gv.y)));
  finalColor += vec3(0.0, 0.15, 0.25) * grid * 0.3;
  
  // Layer 1: Outer Counter-Rotating Gear
  float gear1 = sdGear(st, 0.65, gearCount, -t * 0.5);
  float gear1Edge = smoothstep(0.01, 0.0, abs(gear1) - 0.015);
  vec3 gear1Col = hsv2rgb(vec3(hueShift + 0.55, 0.8, 1.0)) * gear1Edge;
  
  // Layer 2: Hydraulic Pistons (Radial)
  float angle = atan(st.y, st.x);
  float dist = length(st);
  float pistonNum = 8.0;
  float sector = floor((angle / 6.28318 + 0.5) * pistonNum);
  float pistonAnim = sin(t * 3.0 + sector) * 0.08 * pistonPulsation;
  float pistonLine = smoothstep(0.02, 0.0, abs(fract((angle / 6.28318 + 0.5) * pistonNum) - 0.5) - 0.05);
  float pistonLen = smoothstep(0.01, 0.0, abs(dist - (0.45 + pistonAnim)) - 0.08);
  vec3 pistonCol = vec3(0.7, 0.8, 0.9) * pistonLine * pistonLen;
  
  // Layer 3: Inner Fast Interlocking Gear
  float gear2 = sdGear(st, 0.38, gearCount * 0.75, t * 1.0);
  float gear2Fill = smoothstep(0.01, 0.0, gear2);
  float gear2Edge = smoothstep(0.01, 0.0, abs(gear2) - 0.008);
  vec3 gear2Col = mix(vec3(0.05, 0.07, 0.1), hsv2rgb(vec3(hueShift + 0.9, 0.9, 1.0)), gear2Edge);
  gear2Col *= (1.0 - gear2Fill);
  
  // Layer 4: Glowing Reactor Core Ring
  float coreD = length(st) - coreRadius;
  float coreGlow = 0.015 / (abs(coreD) + 0.01) * neonGlow;
  float corePulse = 0.8 + 0.2 * sin(t * 5.0);
  vec3 coreCol = hsv2rgb(vec3(hueShift + 0.05, 0.85, 1.0)) * coreGlow * corePulse;
  
  // Core Center Specular Sheen
  float center = smoothstep(0.12, 0.0, length(st));
  vec3 centerCol = vec3(1.0) * center * (0.5 + 0.5 * sin(t * 2.0));
  
  // Composition
  finalColor += gear1Col;
  finalColor += pistonCol * 0.8;
  finalColor = mix(finalColor, gear2Col + gear2Edge * hsv2rgb(vec3(hueShift + 0.9, 0.8, 1.0)), 1.0 - gear2Fill);
  finalColor += coreCol;
  finalColor += centerCol;
  
  // Anti-whiteout highlight compression
  finalColor = finalColor / (1.0 + finalColor * 0.2);
  
  gl_FragColor = vec4(finalColor, 1.0);
}