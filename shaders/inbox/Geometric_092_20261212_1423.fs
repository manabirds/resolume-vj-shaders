/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "symmetry", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 16.0 },
    { "NAME": "iterations", "TYPE": "float", "DEFAULT": 5.0, "MIN": 3.0, "MAX": 8.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "zoomScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.2, 0.8, 1.0, 1.0] },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [1.0, 0.4, 0.1, 1.0] }
  ]
}*/
vec3 rgb2hsv(vec3 c) {
  vec4 K = vec4(0.0, -1.0 / 3.0, 2.0 / 3.0, -1.0);
  vec4 p = mix(vec4(c.bg, K.wz), vec4(c.gb, K.xy), step(c.b, c.g));
  vec4 q = mix(vec4(p.xyw, c.r), vec4(c.r, p.yzx), step(p.x, c.r));
  float d = q.x - min(q.w, q.y);
  return vec3(abs(q.z + (q.w - q.y) / (6.0 * d + 1e-10)), d / (q.x + 1e-10), q.x);
}

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopT = mod(TIME * speed * 0.125, 1.0) * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.4 + audioBass * 0.5;
  
  uv *= zoomScale;
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  
  // N-fold Kaleidoscope Folding
  float symSeg = 6.2831853 / floor(symmetry);
  a = mod(a, symSeg) - 0.5 * symSeg;
  a = abs(a);
  vec2 p = vec2(cos(a), sin(a)) * r;
  
  vec3 col = vec3(0.0);
  float numIter = floor(iterations);
  
  for (float i = 0.0; i < 8.0; i++) {
    if (i >= numIter) break;
    float rotA = loopT * 0.5 + i * 0.628;
    mat2 rot = mat2(cos(rotA), -sin(rotA), sin(rotA), cos(rotA));
    p = abs(rot * p) - vec2(0.25 + 0.05 * sin(loopT + i), 0.15);
    
    // Geometric polygon rings
    float dist = abs(length(p) - (0.2 + i * 0.1 + beat * 0.05));
    float glow = (0.0035 / (dist + 0.008)) * glowIntensity;
    vec3 c = mix(primaryColor.rgb, accentColor.rgb, sin(i * 0.8 + loopT) * 0.5 + 0.5);
    col += c * glow * (1.0 - i * 0.08);
  }
  
  // Center luminous jewel
  col += primaryColor.rgb * (0.01 / (r + 0.02)) * (0.8 + beat);
  
  vec3 hsv = rgb2hsv(col);
  hsv.x = fract(hsv.x + hueShift);
  col = hsv2rgb(hsv);
  
  gl_FragColor = vec4(col / (1.0 + col * 0.3), 1.0);
}
