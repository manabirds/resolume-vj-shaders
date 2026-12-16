/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "symmetry", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "complexity", "TYPE": "float", "DEFAULT": 4.0, "MIN": 2.0, "MAX": 7.0 },
    { "NAME": "lineGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [0.2, 0.8, 1.0, 1.0] },
    { "NAME": "audioReactive", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * audioReactive * (0.3 + 0.7 * audioBass);
  float tLoop = mod(TIME * speed, 8.0) * 0.78539816;

  // Polar kaleidoscope folding
  float r = length(uv);
  float a = atan(uv.y, uv.x) + tLoop * 0.25;
  float sector = 6.2831853 / floor(symmetry);
  a = mod(a, sector) - 0.5 * sector;
  vec2 p = vec2(cos(a), sin(a)) * r;

  vec3 col = vec3(0.0);
  float iters = floor(complexity);
  for (float i = 1.0; i <= 6.0; i++) {
    if (i > iters) break;
    
    // Recursive fractal fold
    p = abs(p) - vec2(0.22 + 0.04 * beat, 0.18 + 0.03 * sin(tLoop));
    float rotAng = tLoop * 0.5 + i * 0.628;
    p = mat2(cos(rotAng), -sin(rotAng), sin(rotAng), cos(rotAng)) * p;

    float shapeDist = abs(dot(p, vec2(0.7071, 0.7071))) - 0.02 * i;
    float line = (0.007 * lineGlow) / (abs(shapeDist) + 0.006);
    
    vec3 layerCol = hsv2rgb(vec3(fract(hueShift + i * 0.18 + tLoop * 0.1), 0.85, 1.0));
    col += mix(layerCol, accentColor.rgb, 0.4) * line;
  }

  // Central sacred ring
  float ring = abs(r - (0.45 + beat * 0.08)) - 0.01;
  col += accentColor.rgb * ((0.008 * lineGlow) / (abs(ring) + 0.005));
  col *= smoothstep(1.3, 0.15, r);
  col = col / (1.0 + col * 0.5); // Soft compression

  gl_FragColor = vec4(col, 1.0);
}
