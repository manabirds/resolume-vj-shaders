/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "mandalaSymmetry", "TYPE": "float", "DEFAULT": 12.0, "MIN": 6.0, "MAX": 24.0 },
    { "NAME": "complexity", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 8.0 },
    { "NAME": "wireGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "innerZoom", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= innerZoom;
  float t = fract(TIME * speed / 8.0) * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  float r = length(uv);
  float a = atan(uv.y, uv.x);

  // Angular symmetry folding
  float nSym = max(floor(mandalaSymmetry), 4.0);
  float sector = 6.2831853 / nSym;
  a = mod(a + t * 0.2, sector);
  a = abs(a - sector * 0.5);

  vec2 p = vec2(cos(a), sin(a)) * r;
  vec3 accumCol = vec3(0.0);

  // Recursive sacred fractal rings
  float iters = complexity;
  for (float i = 1.0; i <= 8.0; i += 1.0) {
    if (i > iters) break;
    float ringRad = i * 0.13 * (1.0 + beat * 0.1);
    float dCircle = abs(r - ringRad) - 0.002;

    // Star lattice petals
    vec2 pFold = abs(p - vec2(ringRad * 0.7, 0.0));
    float dPetal = abs(pFold.x + pFold.y - 0.08 * i) - 0.003;
    float d = min(dCircle, dPetal);

    float glow = (0.004 / (abs(d) + 0.003)) * wireGlow;
    vec3 c = hsv2rgb(vec3(fract(hueShift + i * 0.12 + t * 0.1), 0.85, 1.0));
    accumCol += c * glow;
  }

  // Central sacred flower
  float dCenter = abs(r - 0.05 * (1.0 + beat * 0.3)) - 0.002;
  accumCol += vec3(1.0, 0.9, 0.5) * (0.005 / (abs(dCenter) + 0.002));

  accumCol = accumCol / (1.0 + accumCol * 0.7);
  gl_FragColor = vec4(accumCol, 1.0);
}
