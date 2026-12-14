/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "teethCount", "TYPE": "float", "DEFAULT": 12.0, "MIN": 6.0, "MAX": 24.0 },
    { "NAME": "coreRadius", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.1, "MAX": 0.6 },
    { "NAME": "metallicGlow", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = (mod(TIME * speed, 8.0) / 8.0) * 6.2831853;
  
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  
  // Mechanical Gear 1
  float gear1Rot = a + t;
  float teeth1 = sin(gear1Rot * floor(teethCount)) * 0.03;
  float d1 = abs(r - (coreRadius + teeth1)) - 0.02;
  
  // Mechanical Gear 2 (Counter-rotating)
  float gear2Rot = a - t * 1.5;
  float teeth2 = cos(gear2Rot * (floor(teethCount) * 0.75)) * 0.025;
  float d2 = abs(r - (coreRadius * 1.4 + teeth2)) - 0.015;
  
  // Plasma Core Pulse
  float core = smoothstep(coreRadius * 0.7, 0.0, r) * (1.0 + audioBass * 0.5);
  
  vec3 col = vec3(0.0);
  vec3 coreColor = mix(vec3(0.0, 0.8, 1.0), vec3(1.0, 0.2, 0.0), hueShift);
  vec3 metalColor = vec3(0.7, 0.8, 0.9);
  
  col += coreColor * core * 1.5;
  col += metalColor * (0.004 / (abs(d1) + 0.002)) * metallicGlow;
  col += coreColor * (0.003 / (abs(d2) + 0.002)) * metallicGlow;
  
  gl_FragColor = vec4(col, 1.0);
}
