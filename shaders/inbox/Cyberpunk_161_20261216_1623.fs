/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-Speed EDM Neon Hexagon Gate Perspective Tunnel",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "gateSpacing", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "laserRed", "TYPE": "color", "DEFAULT": [1.0, 0.0, 0.4, 1.0] },
    { "NAME": "cyanGlow", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float sdHexagon(vec2 p, float r) {
  const vec3 k = vec3(-0.8660254, 0.5, 0.57735027);
  p = abs(p);
  p -= 2.0 * min(dot(k.xy, p), 0.0) * k.xy;
  p -= vec2(clamp(p.x, -k.z * r, k.z * r), r);
  return length(p) * sign(p.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tau = 6.2831853;
  float loopT = mod(TIME * speed, 8.0) / 8.0;
  float zTravel = loopT * 12.0 + phase * 2.0;
  
  vec3 col = vec3(0.01, 0.0, 0.03);
  
  for (int i = 0; i < 12; i++) {
    float z = float(i) * gateSpacing - mod(zTravel, gateSpacing);
    if (z <= 0.1) continue;
    
    vec2 projUV = uv * (3.0 / z);
    float rotA = z * 0.2 + sin(loopT * tau) * 0.5;
    mat2 rot = mat2(cos(rotA), -sin(rotA), sin(rotA), cos(rotA));
    projUV = rot * projUV;
    
    float d = abs(sdHexagon(projUV, 1.2)) - 0.05;
    float beam = 0.02 / (abs(d) + 0.005) * (1.0 / z);
    
    vec3 gateCol = mix(laserRed.rgb, cyanGlow.rgb, sin(float(i) * 0.5 + hueShift * tau) * 0.5 + 0.5);
    col += gateCol * beam * glowIntensity * (1.0 + audioBass * 0.5);
  }
  
  float centerGlow = 0.05 / (length(uv) + 0.05);
  col += hsv2rgb(vec3(fract(hueShift + 0.8), 0.9, 1.0)) * centerGlow * (0.8 + audioMed);
  
  gl_FragColor = vec4(col, 1.0);
}
