/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "symmetry", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 16.0 },
    { "NAME": "rings", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "twist", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.0, "MAX": 1.0 }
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
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.2 + 0.8 * audioBass);

  float r = length(uv);
  float a = atan(uv.y, uv.x) + t * 0.25;
  float segment = 6.2831853 / symmetry;
  a = mod(a, segment) - segment * 0.5;
  a = abs(a);
  vec2 p = vec2(cos(a), sin(a)) * r;

  vec3 col = vec3(0.0);
  for (float i = 1.0; i <= 8.0; i += 1.0) {
    if (i > rings) break;
    float rad = i * 0.12 + beat * 0.03;
    float shapeD = abs(p.x - rad * 0.5) + abs(p.y - rad * 0.5) - 0.015;
    float ringD = abs(length(p) - rad) - 0.01;
    float d = min(shapeD, ringD);
    
    float beam = 0.005 / (max(d, 0.0001) + 0.005);
    vec3 cCol = hsv2rgb(vec3(fract(i * 0.15 + hueShift + t * 0.05), 0.85, 1.0));
    col += cCol * beam * glowIntensity;
  }

  col += hsv2rgb(vec3(hueShift + 0.5, 0.7, 0.9)) * (0.015 / (r + 0.08)) * (0.5 + 0.5 * audioMed);
  col = col / (1.0 + col * 0.35);
  gl_FragColor = vec4(col, 1.0);
}
