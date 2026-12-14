/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "gateDensity", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 6.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "laserAngle", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.1, "MAX": 1.0 }
  ]
}*/
float sdHexagon(vec2 p, float r) {
  const vec3 k = vec3(-0.8660254, 0.5, 0.57735027);
  p = abs(p);
  p -= 2.0 * min(dot(k.xy, p), 0.0) * k.xy;
  p -= vec2(clamp(p.x, -k.z * r, k.z * r), r);
  return length(p) * sign(p.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv.x = abs(uv.x); // Mirror symmetry
  
  float loopProgress = mod(TIME * speed, 8.0) / 8.0;
  float zTravel = loopProgress * 8.0;
  
  vec3 col = vec3(0.0);
  float fov = 0.6;
  
  for (int i = 0; i < 8; i++) {
    float z = float(i) + mod(-zTravel, 1.0);
    float scale = fov / (z + 0.1);
    vec2 p = uv * (z + 0.5);
    
    float d = abs(sdHexagon(p, 0.8)) - 0.02;
    float beam = smoothstep(0.05, 0.0, d);
    
    vec3 neon = 0.5 + 0.5 * cos(6.28318 * (float(i) * 0.15 + hueShift + vec3(0.0, 0.33, 0.67)));
    col += neon * (0.015 / (abs(d) + 0.005)) * scale * glowIntensity;
  }
  
  // V-shaped concert laser
  float laserD = abs(uv.x - uv.y * laserAngle);
  vec3 laserCol = mix(vec3(1.0, 0.0, 0.5), vec3(0.0, 0.8, 1.0), hueShift);
  col += laserCol * (0.005 / (laserD + 0.002)) * (1.0 + audioBass * 0.8);
  
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
