/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Vibrant Neon Plasma Vortex & Flowing Aurora",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "warpScale", "TYPE": "float", "DEFAULT": 2.5, "MIN": 1.0, "MAX": 6.0 },
    { "NAME": "vortexTwist", "TYPE": "float", "DEFAULT": 1.6, "MIN": 0.2, "MAX": 3.5 },
    { "NAME": "glowPower", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "colorA", "TYPE": "color", "DEFAULT": [0.0, 0.95, 0.8, 1.0] },
    { "NAME": "colorB", "TYPE": "color", "DEFAULT": [0.95, 0.1, 0.65, 1.0] }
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

  float t = fract(TIME * speed * 0.125 + phase * 0.25) * 6.2831853;
  vec2 tCircle = vec2(cos(t), sin(t));

  vec2 p = uv * warpScale;
  float twist = r * vortexTwist;
  p = mat2(cos(twist), -sin(twist), sin(twist), cos(twist)) * p;

  float v1 = sin(p.x * 2.2 + tCircle.x + cos(p.y * 1.8 + tCircle.y));
  float v2 = cos(p.y * 2.5 - tCircle.y + sin(p.x * 1.9 - tCircle.x));
  float v3 = sin((p.x + p.y) * 1.7 + tCircle.x * 1.5);
  float plasma = (v1 + v2 + v3) * 0.3333333;

  vec3 col = mix(colorA.rgb, colorB.rgb, plasma * 0.5 + 0.5);
  col += 0.35 * cos(6.2831853 * (vec3(0.1, 0.4, 0.7) + plasma + hueShift));
  col *= glowPower * (0.8 + 0.4 * cos(a * 3.0 + t));
  col *= 1.0 + audioBass * 0.4 + audioMed * 0.3;

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
