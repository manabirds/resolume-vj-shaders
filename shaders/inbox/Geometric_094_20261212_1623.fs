/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "symmetry", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "layers", "TYPE": "float", "DEFAULT": 4.0, "MIN": 2.0, "MAX": 7.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "paletteMix", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "lineThickness", "TYPE": "float", "DEFAULT": 0.003, "MIN": 0.001, "MAX": 0.01 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float a = atan(uv.y, uv.x);

  float loopAngle = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  // Kaleidoscopic polar folding
  float sector = 6.2831853 / symmetry;
  a = mod(a + loopAngle * 0.25, sector) - 0.5 * sector;
  a = abs(a);
  vec2 p = vec2(cos(a), sin(a)) * r;

  vec3 accCol = vec3(0.0);
  for (float i = 1.0; i <= 6.0; i += 1.0) {
    if (i > layers) break;
    float scale = i * 0.18 + beat * 0.03;
    float rot = loopAngle * (mod(i, 2.0) == 0.0 ? 1.0 : -1.0) * 0.5;
    mat2 rotM = mat2(cos(rot), -sin(rot), sin(rot), cos(rot));
    vec2 q = rotM * (p - vec2(scale, 0.0));

    // Geometric star / polygon SDF
    float dPoly = abs(max(abs(q.x) * 0.866025 + abs(q.y) * 0.5, abs(q.y)) - 0.12);
    float dCircle = abs(length(q) - 0.09);
    float d = min(dPoly, dCircle);

    float glow = lineThickness / (d + lineThickness * 1.5);
    vec3 c = hsv2rgb(vec3(fract(i * 0.15 + hueShift + paletteMix * 0.3), 0.85, 1.0));
    accCol += c * glow;
  }

  // Central sacred gem node
  float centerGlow = 0.005 / (r + 0.02) * (1.0 + beat * 1.5);
  accCol += hsv2rgb(vec3(fract(0.55 + hueShift), 0.8, 1.0)) * centerGlow;

  accCol *= glowIntensity;
  accCol = accCol / (1.0 + accCol * 0.4);
  float alpha = clamp(max(accCol.r, max(accCol.g, accCol.b)) * 1.35, 0.0, 1.0);
  gl_FragColor = vec4(accCol, alpha);
}
