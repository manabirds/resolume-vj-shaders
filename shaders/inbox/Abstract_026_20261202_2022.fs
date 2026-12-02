/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Vibrant swirling neon plasma vortex with rich color domain warping.",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "twist", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "detail", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 6.0 },
    { "NAME": "saturation", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 }
  ]
}*/

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float map(vec3 p, float t) {
  for (int i = 0; i < 4; i++) {
    p.xy = vec2(p.x * cos(twist) - p.y * sin(twist), p.x * sin(twist) + p.y * cos(twist));
    p = abs(p) - 1.2;
    p.xy = vec2(p.x * cos(t) - p.y * sin(t), p.x * sin(t) + p.y * cos(t));
  }
  return length(p.xy) - 0.1;
}

void main() {
  vec2 st = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = TIME * speed * 0.4;
  
  float len = length(st);
  float angle = atan(st.y, st.x);
  
  // Domain Warping
  vec2 q = vec2(sin(len * detail - t), cos(angle * detail + t));
  vec2 r = vec2(sin(q.x * twist + t * 0.5), cos(q.y * twist - t * 0.5));
  
  vec3 p = vec3(st * (2.5 + sin(t * 0.2)), t);
  float wave1 = sin(st.x * detail + r.x * 4.0 + t);
  float wave2 = cos(st.y * detail + r.y * 4.0 - t);
  float plasma = sin((wave1 + wave2 + len * 5.0) * 0.5);
  
  // Color Calculation
  float hue = fract(angle / 6.28318 + plasma * 0.2 + t * 0.1 + hueShift);
  vec3 baseColor = hsv2rgb(vec3(hue, saturation, 1.0));
  
  float shape = smoothstep(0.8, 0.0, abs(plasma));
  shape *= smoothstep(1.5, 0.1, len);
  
  vec3 finalColor = baseColor * shape * glowIntensity;
  
  // Subtle center core glow
  finalColor += hsv2rgb(vec3(fract(hue + 0.5), 0.8, 1.0)) * (0.05 / (len + 0.1)) * glowIntensity;
  
  // Soft Highlight Compression
  finalColor = finalColor / (1.0 + finalColor * 0.5);
  
  gl_FragColor = vec4(finalColor, 1.0);
}