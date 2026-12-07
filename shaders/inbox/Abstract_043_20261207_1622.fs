/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "scale", "TYPE": "float", "DEFAULT": 2.2, "MIN": 0.5, "MAX": 6.0 },
    { "NAME": "twist", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "warpStrength", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "centerClear", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

mat2 rot(float a) {
  float s = sin(a), c = cos(a);
  return mat2(c, -s, s, c);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  
  float t = TIME * speed * 0.4 + phase * 0.5;
  float bassPulse = audioBass * 0.35 + pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.15;
  
  // Swirling vortex coordinate warp
  float angle = atan(uv.y, uv.x);
  angle += twist * (1.0 / (r + 0.35)) + t * 0.3;
  vec2 p = vec2(cos(angle), sin(angle)) * r * scale;
  
  // Iterative domain warping for liquid plasma ribbons
  vec2 q = p;
  for(int i = 1; i <= 3; i++) {
    float fi = float(i);
    q = rot(t * 0.15 + fi) * q;
    p.x += (warpStrength / fi) * sin(fi * q.y + t * 0.8 + bassPulse);
    p.y += (warpStrength / fi) * cos(fi * q.x - t * 0.6 + bassPulse);
  }
  
  // Dynamic ribbon layers
  float v1 = sin(p.x * 2.0 + p.y * 1.5 + t);
  float v2 = cos(p.y * 2.5 - p.x * 1.2 - t * 1.2);
  float plasma = 0.5 + 0.5 * (v1 * 0.6 + v2 * 0.4);
  
  // Neon iridescent coloration
  float hue = fract(plasma * 0.7 + r * 0.25 + t * 0.08 + hueShift + audioMed * 0.1);
  vec3 col = hsv2rgb(vec3(hue, 0.85, 1.0));
  
  // Shading, specular edge, and rich contrast
  float edge = pow(abs(sin(plasma * 3.14159)), 6.0);
  col += vec3(edge * 0.7);
  col *= (0.2 + 0.8 * plasma);
  col *= glowIntensity * (1.0 + audioHigh * 0.4);
  
  // Subdued center for clean foreground / logo readability
  float centerMask = smoothstep(0.05, 0.75, r / (centerClear + 0.001));
  col *= mix(0.15, 1.0, centerMask);
  
  // Soft highlight compression & dark ambient background
  col = col / (1.0 + col * 0.6);
  col = max(col, vec3(0.015, 0.01, 0.025));
  
  gl_FragColor = vec4(col, 1.0);
}