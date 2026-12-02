/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Sacred Geometry Polygonal Tunnel Overlay",
  "CREDIT": "VJ Shader Programmer",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "sides", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0 },
    { "NAME": "zoomSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.1, "MAX": 3.0 },
    { "NAME": "wireWidth", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.005, "MAX": 0.1 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "rotation", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/

#define PI 3.14159265359

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float sdPolygon(vec2 p, float n) {
  float a = atan(p.x, p.y) + PI;
  float r = 2.0 * PI / n;
  return cos(floor(0.5 + a / r) * r - a) * length(p);
}

void main() {
  vec2 st = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = TIME * speed;
  
  // Rotation
  float angle = t * rotation * 0.2;
  mat2 rot = mat2(cos(angle), -sin(angle), sin(angle), cos(angle));
  st = rot * st;
  
  float dist = length(st);
  float logDist = log(dist + 0.0001) * 0.5 - t * zoomSpeed * 0.5;
  
  // Kaleidoscope / Polygonal Tiling
  float sector = floor(sides);
  float poly = sdPolygon(st, sector);
  
  // Infinite Depth Rings
  float rings = abs(sin(logDist * 8.0 + poly * 10.0));
  float linePattern = smoothstep(wireWidth, 0.0, abs(rings - 0.5));
  
  // Outer falloff for clean center-focused layering
  float vignette = smoothstep(0.8, 0.2, dist);
  
  // Color Calculation
  float hue = fract(logDist * 0.15 + hueShift + poly * 0.2);
  vec3 baseColor = hsv2rgb(vec3(hue, 0.8, 1.0));
  
  // Glow and Intensity
  vec3 finalColor = baseColor * linePattern * glowIntensity * vignette;
  finalColor += baseColor * pow(linePattern, 3.0) * glowIntensity * 0.5;
  
  // Highlight compression to prevent whiteout
  finalColor = finalColor / (1.0 + finalColor);
  
  // Luma key for Layer 3 Overlay
  float alpha = clamp(max(max(finalColor.r, finalColor.g), finalColor.b), 0.0, 1.0);
  
  gl_FragColor = vec4(finalColor, alpha);
}