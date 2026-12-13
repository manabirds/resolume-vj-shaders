/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Vibrant Neon Fluid Vortex Loop",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "swirlTwist", "TYPE": "float", "DEFAULT": 2.2, "MIN": 0.5, "MAX": 5.0 },
    { "NAME": "saturation", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "glowBoost", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.95, 1.0, 1.0] },
    { "NAME": "secondaryColor", "TYPE": "color", "DEFAULT": [1.0, 0.1, 0.6, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  vec2 tCirc = vec2(cos(t), sin(t));
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 3.0) * (0.3 + 0.7 * audioBass);

  float r = length(uv);
  float a = atan(uv.y, uv.x);

  // Vortex spiral coordinate distortion
  float theta = a + swirlTwist / (r + 0.2) + tCirc.x * 0.4;
  vec2 p = vec2(cos(theta), sin(theta)) * r;

  // Iterative plasma domain warping (seamless using circular time)
  for (int i = 1; i < 4; i++) {
    float fi = float(i);
    p += vec2(
      sin(p.y * 3.0 + tCirc.x * fi + beat * 0.5),
      cos(p.x * 3.0 + tCirc.y * fi + beat * 0.5)
    ) * (0.35 / fi);
  }

  float v1 = sin(p.x * 4.0 + tCirc.y * 2.0);
  float v2 = cos(p.y * 4.0 + tCirc.x * 2.0);
  float plasma = 0.5 + 0.5 * (v1 * v2);

  vec3 colA = primaryColor.rgb * (0.6 + 0.4 * sin(p.x * 3.0 + t));
  vec3 colB = secondaryColor.rgb * (0.6 + 0.4 * cos(p.y * 3.0 - t));
  vec3 colC = vec3(0.9, 0.8, 0.2) * (0.5 + 0.5 * sin(r * 12.0 - t * 2.0));

  vec3 col = mix(colA, colB, plasma);
  col = mix(col, colC, pow(plasma, 3.0) * 0.6);
  col += vec3(0.1, 0.4, 0.9) * (1.0 / (r * 3.0 + 0.4)) * glowBoost;

  vec3 hsv = vec3(fract(hueShift + plasma * 0.3), saturation, length(col) * 0.8);
  col = mix(col, hsv2rgb(hsv), 0.45);
  col = clamp(col / (1.0 + col * 0.25), 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
