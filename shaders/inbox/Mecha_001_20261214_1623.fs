/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Sci-Fi Mecha Reactor Core Gears",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "gearTeeth", "TYPE": "float", "DEFAULT": 12.0, "MIN": 6.0, "MAX": 24.0 },
    { "NAME": "corePulse", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tau = 6.2831853;
  float loopProgress = mod(TIME * speed, 8.0) / 8.0;
  float t = loopProgress * tau;
  
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  
  // Gear 1 (Outer)
  float gear1A = a + t * 0.5;
  float teeth1 = sin(gear1A * gearTeeth) * 0.03;
  float shape1 = smoothstep(0.01, 0.0, abs(r - (0.6 + teeth1)) - 0.05);
  
  // Gear 2 (Inner counter-rotating)
  float gear2A = a - t * 0.8;
  float teeth2 = sin(gear2A * (gearTeeth * 0.75)) * 0.02;
  float shape2 = smoothstep(0.01, 0.0, abs(r - (0.35 + teeth2)) - 0.03);
  
  // Glowing Core
  float pulse = pow(0.5 + 0.5 * sin(t * 2.0), 2.0) * corePulse;
  float core = smoothstep(0.2 + pulse * 0.05, 0.0, r);
  
  vec3 metalCol = vec3(0.5, 0.6, 0.7);
  vec3 coreCol = 0.5 + 0.5 * cos(vec3(0.0, 1.5, 3.0) + t + hueShift * tau);
  coreCol *= 2.0;
  
  vec3 finalCol = (shape1 + shape2) * metalCol + core * coreCol * glowIntensity;
  gl_FragColor = vec4(finalCol, 1.0);
}
