/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-speed neon cyber-city grid matrix highway",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "gridDensity", "TYPE": "float", "DEFAULT": 15.0, "MIN": 5.0, "MAX": 40.0 },
    { "NAME": "tunnelCurvature", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "strobeFrequency", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float t = TIME * speed * 2.0;
  
  // Perspective Transform / Road projection
  float fov = 0.4;
  vec3 ray = normalize(vec3(uv, fov));
  
  // Add curve motion
  ray.x += sin(t * 0.5) * tunnelCurvature * (ray.z * ray.z);
  
  // Grid raymarching plane intersection
  float horizon = -0.15;
  vec3 color = vec3(0.005);
  
  if (abs(uv.y - horizon) > 0.02) {
    float isFloor = step(uv.y, horizon);
    float planeY = isFloor > 0.5 ? -0.5 : 0.5;
    float distance = planeY / (uv.y - horizon);
    
    if (distance > 0.0) {
      vec2 gridUV = vec2(uv.x * distance, distance + t);
      
      // Grid lines
      vec2 grid = abs(fract(gridUV * (gridDensity * 0.1) - 0.5) - 0.5) / fwidth(gridUV * (gridDensity * 0.1));
      float line = min(grid.x, grid.y);
      float c = 1.0 - min(line, 1.0);
      
      // Horizon fog depth fade
      float fog = exp(-distance * 0.15);
      
      // Dynamic neon hues
      vec3 baseHue = hsv2rgb(vec3(hueShift + distance * 0.02 + t * 0.05, 0.9, 1.0));
      vec3 lineGlow = baseHue * c * 2.0;
      
      // Center laser beam overlay
      float centerBeam = 0.01 / abs(uv.x + sin(distance - t) * tunnelCurvature * 0.2);
      vec3 beamColor = hsv2rgb(vec3(hueShift + 0.3, 0.8, 1.0)) * centerBeam;
      
      color = (lineGlow + beamColor * 0.5) * fog * glowIntensity;
    }
  }
  
  // Safe strobe handling
  if (strobeFrequency > 0.01) {
    float s = step(0.5, fract(TIME * strobeFrequency * 20.0));
    color *= mix(1.0, s, strobeFrequency);
  }
  
  // Soft highlight compression & background clamp
  color = (1.0 - exp(-color * 1.3));
  color = max(color, vec3(0.005));
  
  gl_FragColor = vec4(color, 1.0);
}