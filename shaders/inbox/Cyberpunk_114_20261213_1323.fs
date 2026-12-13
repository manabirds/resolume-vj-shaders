/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "gateDensity", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "laserGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "pulseStrength", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "neonColor1", "TYPE": "color", "DEFAULT": [0.0, 0.95, 1.0, 1.0] },
    { "NAME": "neonColor2", "TYPE": "color", "DEFAULT": [1.0, 0.08, 0.65, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float angle = atan(uv.y, uv.x);
  
  float tLoop = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * pulseStrength + audioBass * 0.5;
  
  float z = 1.0 / max(r, 0.04);
  float travel = mod(z * 0.35 - tLoop * (8.0 / 6.2831853), 1.0);
  
  float hexAng = mod(angle, 1.0471975) - 0.5235987;
  float hexD = abs(cos(hexAng) * r) * (z * 0.15);
  float gateLine = abs(fract(hexD * gateDensity + travel) - 0.5);
  float gateGlow = 0.035 / (gateLine + 0.02);
  
  float laser1 = 0.012 / (abs(abs(uv.x) - abs(uv.y) * 1.5 - 0.05 * sin(tLoop + r * 6.0)) + 0.01);
  float laser2 = 0.010 / (abs(abs(uv.x * 1.8) - abs(uv.y) + 0.08 * cos(tLoop)) + 0.015);
  
  vec3 c1 = hsv2rgb(vec3(hueShift + 0.52, 0.9, 1.0)) * neonColor1.rgb;
  vec3 c2 = hsv2rgb(vec3(hueShift + 0.92, 0.95, 1.0)) * neonColor2.rgb;
  
  vec3 col = vec3(0.0);
  col += c1 * gateGlow * laserGlow * smoothstep(2.5, 0.2, r);
  col += c2 * (laser1 + laser2) * laserGlow * (1.0 + beat * 1.2);
  col += mix(c1, c2, 0.5 + 0.5 * sin(angle * 3.0 + tLoop)) * (0.015 / (r + 0.03));
  
  col = col / (1.0 + col * 0.35);
  gl_FragColor = vec4(col, 1.0);
}
