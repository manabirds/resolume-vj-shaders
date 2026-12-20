/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Mainstage EDM Festival Neon Gate Tunnel Loop",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gateDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "neonGlow", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.4, "MAX": 2.5 },
    { "NAME": "tunnelTwist", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "colorPair", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
float sdHexagon(vec2 p, float r) {
  const vec3 k = vec3(-0.866025404, 0.5, 0.577350269);
  p = abs(p);
  p -= 2.0 * min(dot(k.xy, p), 0.0) * k.xy;
  p -= vec2(clamp(p.x, -k.z * r, k.z * r), r);
  return length(p) * sign(p.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = (mod(TIME * speed, 8.0) / 8.0);
  float zTravel = t * 4.0;
  
  vec3 col = vec3(0.0);
  float audioPulse = pow(clamp(audioBass, 0.0, 1.0), 2.5) * 1.4;
  
  for (int i = 1; i <= 24; i++) {
    float fi = float(i);
    float z = mod(fi * 0.35 - zTravel, 8.4) + 0.15;
    float pScale = 1.0 / z;
    
    float rot = z * tunnelTwist + t * 6.2831853;
    mat2 R = mat2(cos(rot), -sin(rot), sin(rot), cos(rot));
    vec2 pScreen = uv * z;
    pScreen = R * pScreen;
    
    float hexD = abs(sdHexagon(pScreen, 0.8 * gateDensity));
    float stroke = exp(-hexD * (45.0 + audioPulse * 15.0));
    float bloom = exp(-hexD * 7.0) * neonGlow * 0.4;
    
    float fog = smoothstep(8.4, 1.5, z) * smoothstep(0.15, 0.6, z);
    
    vec3 cCyan = vec3(0.0, 0.95, 1.0);
    vec3 cMagenta = vec3(1.0, 0.05, 0.65);
    vec3 gateCol = (mod(fi, 2.0) < 1.0) ? cCyan : cMagenta;
    
    gateCol = 0.5 + 0.5 * cos(6.28318 * (hueShift + vec3(0.0, 0.33, 0.67) + fi * 0.1));
    col += gateCol * (stroke * 2.5 + bloom) * fog * (1.0 + audioPulse);
  }
  
  col = col / (col + vec3(0.75));
  gl_FragColor = vec4(col, 1.0);
}
