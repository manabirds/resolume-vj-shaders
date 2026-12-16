/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "petals", "TYPE": "float", "DEFAULT": 12.0, "MIN": 6.0, "MAX": 24.0 },
    { "NAME": "ringCount", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 8.0 },
    { "NAME": "lineWidth", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "twist", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 }
  ]
}*/
mat2 rot(float a) {
  float c = cos(a), s = sin(a);
  return mat2(c, -s, s, c);
}

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * speed, 8.0) / 8.0;
  float loopAng = loopProgress * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (1.0 + audioBass * 1.2);

  vec3 col = vec3(0.0);
  float r = length(uv);
  float a = atan(uv.y, uv.x);

  // Kaleidoscopic Fold
  float sector = 6.2831853 / petals;
  float aFold = mod(a + loopAng * 0.2, sector) - 0.5 * sector;
  vec2 p = vec2(cos(aFold), sin(aFold)) * r;

  // Nested Geometric Concentric Patterns
  for (float i = 1.0; i <= 6.0; i += 1.0) {
    if (i > ringCount) break;
    float rad = i * 0.12 + beat * 0.02;
    float spin = (mod(i, 2.0) == 0.0 ? 1.0 : -1.0) * loopAng * (0.3 + i * 0.1);
    vec2 pr = rot(spin + r * twist) * p;
    
    // Geometric Flower Arc SDF
    float dArc = abs(length(pr - vec2(rad * 0.5, 0.0)) - rad * 0.5) - 0.003;
    float dCircle = abs(r - rad) - 0.002;
    
    float beamArc = 0.003 / (dArc + 0.004 * lineWidth);
    float beamCircle = 0.002 / (dCircle + 0.003 * lineWidth);

    vec3 c = hsv2rgb(vec3(fract(hueShift + i * 0.15 + loopProgress), 0.8, 1.0));
    col += c * (beamArc + beamCircle) * glowIntensity;
  }

  // Central Starburst Ring
  float star = abs(sin(a * petals * 0.5 + loopAng)) * 0.06;
  float starCore = 0.005 / (abs(r - (0.08 + star)) + 0.004);
  col += vec3(1.0, 0.9, 0.5) * starCore * glowIntensity;

  col *= smoothstep(1.0, 0.2, r);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
