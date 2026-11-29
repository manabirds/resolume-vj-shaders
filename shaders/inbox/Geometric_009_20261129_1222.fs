/*{
  "DESCRIPTION": "Infinite Glowing Sacred Geometry Mandala Overlay",
  "CREDIT": "VJ Shader Expert",
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "sides", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0 },
    { "NAME": "complexity", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 6.0 },
    { "NAME": "glowThickness", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.003, "MAX": 0.05 },
    { "NAME": "zoomPulse", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "rotationSpeed", "TYPE": "float", "DEFAULT": 0.2, "MIN": -2.0, "MAX": 2.0 }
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
  
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  
  float n = max(3.0, floor(sides + 0.5));
  float tau = 6.28318530718;
  float sector = tau / n;
  
  a = mod(a + TIME * rotationSpeed, sector) - 0.5 * sector;
  a = abs(a);
  
  vec3 finalColor = vec3(0.0);
  float layers = max(1.0, floor(complexity + 0.5));
  
  for (float i = 1.0; i <= 6.0; i++) {
    if (i > layers) break;
    
    float scale = pow(1.4, i);
    float depthOffset = fract(t * 0.3 + i / layers);
    float currentRadius = r * scale * (1.0 + zoomPulse * 0.2 * sin(t * 2.0 + i));
    
    float poly = cos(sector * 0.5) / cos(mod(a, sector) - sector * 0.5) * currentRadius;
    float dEdge = abs(poly - (0.2 * i + depthOffset * 0.3));
    
    float glow = glowThickness / (dEdge + 0.001);
    glow = pow(glow, 1.3);
    
    float hue = fract(hueShift + i * 0.12 + t * 0.05);
    vec3 col = hsv2rgb(vec3(hue, 0.85, 1.0));
    
    finalColor += col * glow * (1.0 - smoothstep(0.0, 1.0, r));
  }
  
  finalColor *= smoothstep(0.02, 0.15, r);
  finalColor *= smoothstep(0.9, 0.3, r);

  float luma = clamp(dot(finalColor, vec3(0.299, 0.587, 0.114)), 0.0, 1.0);
  gl_FragColor = vec4(finalColor, luma);
}