/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "vortexTwist", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 10.0 },
    { "NAME": "colorFlow", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "glowGain", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "coreDetail", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 6.0 }
  ]
}*/
vec3 palette(float t) {
  vec3 a = vec3(0.5, 0.5, 0.5);
  vec3 b = vec3(0.5, 0.5, 0.5);
  vec3 c = vec3(1.0, 1.0, 1.0);
  vec3 d = vec3(0.00, 0.33, 0.67) + hueShift;
  return a + b * cos(6.2831853 * (c * t + d));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float a = atan(uv.y, uv.x);

  float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  vec2 tCircle = vec2(cos(t), sin(t));

  float bass = pow(clamp(audioBass, 0.0, 1.0), 2.0) * 0.4;
  float warp = a * 2.0 + vortexTwist * r - t;
  warp += sin(uv.x * coreDetail + tCircle.x * 2.0) * 0.5;
  warp += cos(uv.y * coreDetail + tCircle.y * 2.0) * 0.5;

  float plasma = sin(warp * 3.0) + sin(r * 12.0 - t * 2.0) + cos(uv.x * 6.0 + uv.y * 6.0 + tCircle.y);
  plasma = plasma * 0.333 + 0.5;

  float energy = smoothstep(0.1, 0.9, plasma) + bass / (r + 0.2) * 0.2;
  vec3 col = palette(energy * colorFlow + r * 0.5 + tCircle.x * 0.1);
  col += vec3(0.9, 0.4, 1.0) * (pow(plasma, 4.0) * glowGain);
  col *= smoothstep(1.3, 0.15, r);

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
