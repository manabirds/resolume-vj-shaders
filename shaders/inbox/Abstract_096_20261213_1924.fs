/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "plasmaScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "swirlTwist", "TYPE": "float", "DEFAULT": 2.2, "MIN": 0.5, "MAX": 5.0 },
    { "NAME": "contrastBoost", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "colorA", "TYPE": "color", "DEFAULT": [0.05, 0.2, 0.9, 1.0] },
    { "NAME": "colorB", "TYPE": "color", "DEFAULT": [1.0, 0.1, 0.5, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProg = fract(TIME * speed / 8.0);
  float tLoop = loopProg * 6.2831853;
  vec2 tCircle = vec2(cos(tLoop), sin(tLoop));
  float beatFlux = (pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) + audioBass) * 0.25;

  // Swirling vortex coordinate transformation
  float r = length(uv);
  float theta = atan(uv.y, uv.x) + r * swirlTwist + tCircle.x * 0.5;
  vec2 p = vec2(cos(theta), sin(theta)) * r * plasmaScale;

  // Multi-frequency cyclic plasma
  float v1 = sin(p.x + tCircle.x);
  float v2 = sin(p.y + tCircle.y);
  float v3 = sin(p.x + p.y + tCircle.x * 1.5);
  float v4 = sin(length(p) + tCircle.y * 2.0 + beatFlux);
  float plasma = (v1 + v2 + v3 + v4) * 0.25;

  // Rich complementary dual-gradient & HSV aurora tint
  vec3 plasmaCol = mix(colorA.rgb, colorB.rgb, plasma * 0.5 + 0.5);
  vec3 auroraSheen = hsv2rgb(vec3(fract(plasma * 0.4 + hueShift + tLoop * 0.05), 0.8, 1.0));
  vec3 col = mix(plasmaCol, auroraSheen, 0.45) * contrastBoost;

  // Soft center vignette so foreground logos remain clear
  float vignette = smoothstep(0.0, 0.75, r);
  col = col * (0.6 + 0.4 * vignette);

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
