/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "symmetry", "TYPE": "float", "DEFAULT": 12.0, "MIN": 6.0, "MAX": 24.0 },
    { "NAME": "fractalLayers", "TYPE": "float", "DEFAULT": 4.0, "MIN": 2.0, "MAX": 6.0 },
    { "NAME": "glowGain", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.8 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "ringRadius", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.2, "MAX": 0.9 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = fract(TIME * speed * 0.125) * 6.2831853;
  vec2 tCircle = vec2(cos(t), sin(t));
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.35 + audioBass * 0.25;

  float r = length(uv);
  float a = atan(uv.y, uv.x);

  // Kaleidoscopic fold
  float sector = 6.2831853 / symmetry;
  a = abs(mod(a + 0.5 * sector + t * 0.2, sector) - 0.5 * sector);
  vec2 p = vec2(cos(a), sin(a)) * r;

  vec3 col = vec3(0.0);
  for (int i = 0; i < 5; i++) {
    if (float(i) >= fractalLayers) break;
    float fi = float(i);
    p = abs(p) / clamp(dot(p, p), 0.25, 1.2) - vec2(ringRadius * 0.5);
    p *= mat2(cos(tCircle.x + fi), -sin(tCircle.x + fi), sin(tCircle.x + fi), cos(tCircle.x + fi));
    
    float d = abs(length(p) - (0.3 + 0.05 * fi + beat * 0.1));
    float beam = 0.012 / (d + 0.008);
    vec3 c = hsv2rgb(vec3(fract(hueShift + fi * 0.18 + t * 0.05), 0.9, 1.0));
    col += c * beam;
  }

  // Center Core Flower
  float core = 0.015 / (abs(r - (0.15 + beat * 0.05)) + 0.005);
  col += hsv2rgb(vec3(fract(hueShift + 0.5), 0.8, 1.0)) * core;
  col *= glowGain;
  col = col / (1.0 + col * 0.45);

  gl_FragColor = vec4(col, 1.0);
}
