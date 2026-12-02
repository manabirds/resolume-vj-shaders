/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "laserDensity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "gridSpeed", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.1, "MAX": 4.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 1.5 },
    { "NAME": "laserSweep", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "colorSpread", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float t = TIME * speed;
  
  // Perspective grid setup
  vec3 ray = normalize(vec3(uv, 0.5));
  float groundY = -0.35;
  float tGround = groundY / (ray.y + 0.0001);
  
  vec3 finalColor = vec3(0.0);
  
  if (tGround > 0.0 && ray.y < 0.0) {
    vec3 p = ray * tGround;
    p.z += t * gridSpeed;
    
    // High-speed cyber grid lines
    vec2 g = abs(fract(p.xz) - 0.5) / fwidth(p.xz);
    float line = min(g.x, g.y);
    float grid = 1.0 - min(line, 1.0);
    
    // Fade grid into horizon
    float fog = exp(-tGround * 0.15);
    vec3 gridCol = hsv2rgb(vec3(hueShift + p.z * 0.05 * colorSpread, 0.8, 0.9));
    finalColor += gridCol * grid * fog * glowIntensity;
  }
  
  // Volumetric Laser Beams
  vec2 laserUV = uv;
  laserUV.y -= 0.1;
  float angle = atan(laserUV.y, laserUV.x);
  float dist = length(laserUV);
  
  float beams = 0.0;
  for (float i = 1.0; i <= 4.0; i += 1.0) {
    float sweep = sin(t * 2.0 + i * 1.57 + laserSweep * 3.14) * 0.8;
    float beamAngle = angle + sweep;
    float beam = sin(beamAngle * (4.0 + laserDensity * 2.0));
    beam = smoothstep(0.95, 1.0, beam);
    
    // Cone intensity fade
    beam *= smoothstep(0.0, 0.2, dist);
    beams += beam * (1.2 / i);
  }
  
  vec3 laserCol = hsv2rgb(vec3(hueShift + 0.3 + dist * 0.2 * colorSpread, 0.9, 1.0));
  finalColor += laserCol * beams * glowIntensity;
  
  // Center glowing energy pulse
  float core = 0.03 / (dist + 0.05);
  vec3 coreCol = hsv2rgb(vec3(hueShift + 0.5, 0.5, 1.0));
  finalColor += coreCol * core * glowIntensity;
  
  // Soft highlight compression to prevent whiteout
  finalColor = finalColor / (1.0 + finalColor * 0.5);
  
  gl_FragColor = vec4(finalColor, 1.0);
}