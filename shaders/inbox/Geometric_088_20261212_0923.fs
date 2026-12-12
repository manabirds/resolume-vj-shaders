/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "symmetryFold", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "zoomDepth", "TYPE": "float", "DEFAULT": 3.2, "MIN": 1.0, "MAX": 6.0 },
    { "NAME": "lineWidth", "TYPE": "float", "DEFAULT": 0.012, "MIN": 0.005, "MAX": 0.03 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float cycle = mod(TIME * speed, 8.0) / 8.0;
  float t = cycle * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0);

  float r = length(uv);
  float a = atan(uv.y, uv.x) + t * 0.1;
  float sector = 6.2831853 / symmetryFold;
  a = abs(mod(a, sector) - sector * 0.5);

  vec2 p = vec2(cos(a), sin(a)) * r;
  float acc = 0.0;
  float scale = zoomDepth;

  for (int i = 0; i < 4; i++) {
    p = abs(p) - vec2(0.25, 0.18);
    float rot = t * 0.2 + float(i) * 0.4;
    mat2 m = mat2(cos(rot), -sin(rot), sin(rot), cos(rot));
    p = m * p;
    float d = abs(length(p) - 0.22) - lineWidth;
    acc += (0.008 / (abs(d) + 0.008)) * (1.0 / float(i + 1));
    p *= 1.4;
  }

  acc *= glowIntensity * (1.0 + beat * 0.5 + audioBass * 0.4);
  vec3 colorA = hsv2rgb(vec3(fract(0.48 + hueShift + r * 0.2), 0.9, 1.0));
  vec3 colorB = hsv2rgb(vec3(fract(0.8 + hueShift + t * 0.05), 0.85, 1.0));
  vec3 col = mix(colorA, colorB, sin(r * 10.0 - t) * 0.5 + 0.5) * acc;
  col = col / (1.0 + col * 0.25);

  gl_FragColor = vec4(col, 1.0);
}
