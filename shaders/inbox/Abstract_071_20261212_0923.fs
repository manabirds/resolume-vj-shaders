/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "warpScale", "TYPE": "float", "DEFAULT": 2.8, "MIN": 1.0, "MAX": 6.0 },
    { "NAME": "swirlTwist", "TYPE": "float", "DEFAULT": 3.5, "MIN": 0.5, "MAX": 8.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "saturation", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.2, "MAX": 1.0 }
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
  vec2 tCircle = vec2(cos(t), sin(t));

  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0);
  float r = length(uv);
  float a = atan(uv.y, uv.x);

  float twist = a + r * swirlTwist + tCircle.x * 0.5;
  vec2 p = vec2(cos(twist), sin(twist)) * r * warpScale;

  vec2 q = vec2(
    sin(p.x * 1.5 + tCircle.y * 1.2 + audioBass * 0.5),
    cos(p.y * 1.5 + tCircle.x * 1.2 + audioMed * 0.5)
  );
  vec2 warp = vec2(
    sin(p.x + q.x * 2.0 + tCircle.x),
    cos(p.y + q.y * 2.0 + tCircle.y)
  );

  float plasma = sin(warp.x * 3.14159 + warp.y * 3.14159 + tCircle.y * 2.0);
  float ribbons = abs(sin(warp.y * 4.0 + tCircle.x * 3.0));
  ribbons = pow(1.0 - ribbons, 3.0);

  float colPhase = fract(plasma * 0.4 + r * 0.3 + hueShift + tCircle.x * 0.1);
  vec3 colA = hsv2rgb(vec3(colPhase, saturation, 0.95));
  vec3 colB = hsv2rgb(vec3(fract(colPhase + 0.35), saturation, 1.0));

  vec3 col = mix(colA, colB, ribbons * 0.7);
  col += vec3(0.9, 0.95, 1.0) * pow(ribbons, 4.0) * (0.8 + beat * 0.6);
  col *= (0.4 / (r + 0.35)) * glowIntensity;
  col = col / (1.0 + col * 0.2);

  gl_FragColor = vec4(col, 1.0);
}
