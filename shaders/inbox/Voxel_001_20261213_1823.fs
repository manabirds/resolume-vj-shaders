/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gridScale", "TYPE": "float", "DEFAULT": 16.0, "MIN": 6.0, "MAX": 32.0 },
    { "NAME": "waveHeight", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.1, "MAX": 0.9 },
    { "NAME": "edgeGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 0.8, 1.0] }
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
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.3 + audioBass * 0.2;

  // 2.5D Isometric Coordinate Transform
  vec2 iso = vec2(uv.x * 1.7320508 + uv.y, -uv.x * 1.7320508 + uv.y) * gridScale;
  vec2 id = floor(iso);
  vec2 f = fract(iso) - 0.5;

  // Height wave mapped to 8s loop
  float h = sin(id.x * 0.35 + tCircle.x * 2.0) * cos(id.y * 0.35 + tCircle.y * 2.0) * waveHeight;
  h += beat * 0.2;

  // Hexagonal boundary for isometric cube top/side faces
  float d = max(abs(f.x), abs(f.y));
  float border = smoothstep(0.48, 0.44, d);
  float edgeLine = smoothstep(0.04, 0.0, abs(d - 0.46));

  // Face shading
  float faceShade = mix(0.9, 0.45, step(f.y, -f.x));
  if (f.y > f.x && f.y > -f.x) faceShade = 1.0; // Top face

  vec3 baseCol = hsv2rgb(vec3(fract(primaryColor.r + hueShift + h * 0.4), 0.85, 1.0));
  vec3 col = baseCol * faceShade * (0.5 + 0.5 * h);
  col += vec3(1.0) * edgeLine * edgeGlow * (1.2 + beat);

  // Soft vignette
  col *= smoothstep(1.3, 0.3, length(uv));
  col = col / (1.0 + col * 0.3);

  gl_FragColor = vec4(col, 1.0);
}
