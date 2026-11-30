/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Glowing Sacred Geometry Kaleidoscope Tunnel for Layer 3 Overlay",
  "CREDIT": "Resolume ISF Creator",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "sides",
      "TYPE": "float",
      "DEFAULT": 6.0,
      "MIN": 3.0,
      "MAX": 12.0
    },
    {
      "NAME": "tunnelDepth",
      "TYPE": "float",
      "DEFAULT": 2.5,
      "MIN": 0.5,
      "MAX": 5.0
    },
    {
      "NAME": "twist",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": 0.0,
      "MAX": 2.0
    },
    {
      "NAME": "hueShift",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "glowIntensity",
      "TYPE": "float",
      "DEFAULT": 0.6,
      "MIN": 0.1,
      "MAX": 1.2
    },
    {
      "NAME": "lineWidth",
      "TYPE": "float",
      "DEFAULT": 0.02,
      "MIN": 0.005,
      "MAX": 0.08
    }
  ]
}*/

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float polygonDistance(vec2 p, float n) {
  float a = atan(p.x, p.y) + 3.14159265;
  float r = 6.28318530 / n;
  return cos(floor(0.5 + a / r) * r - a) * length(p);
}

void main() {
  vec2 st = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = TIME * speed;
  
  float r = length(st);
  float angle = atan(st.y, st.x);
  
  // Kaleidoscope symmetry
  float sector = 6.28318530 / floor(sides);
  angle = mod(angle, sector) - 0.5 * sector;
  angle = abs(angle);
  vec2 p = vec2(cos(angle), sin(angle)) * r;
  
  // Tunnel coordinates
  float z = tunnelDepth / (r + 0.05) + t;
  p *= z;
  p = fract(p + vec2(sin(z * 0.2), cos(z * 0.2)) * twist) - 0.5;
  
  // Polygon wireframe
  float d = polygonDistance(p, floor(sides));
  float line = abs(d - 0.25);
  float edge = smoothstep(lineWidth, 0.0, line);
  float glow = (lineWidth / (line + 0.001)) * glowIntensity;
  
  // Soft center fade to retain Layer 3 center focus
  float centerFade = smoothstep(0.05, 0.45, r);
  float intensity = (edge + glow * 0.5) * centerFade;
  
  // Color calculations
  float hue = fract(z * 0.05 + hueShift + r * 0.5);
  vec3 color = hsv2rgb(vec3(hue, 0.8, 1.0)) * intensity;
  
  // Highlight compression
  color = color / (1.0 + color * 0.5);
  
  // Luma-based alpha for Layer 3 Add/Screen blending
  float luma = dot(color, vec3(0.299, 0.587, 0.114));
  
  gl_FragColor = vec4(color, luma);
}