/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gearTeeth", "TYPE": "float", "DEFAULT": 16.0, "MIN": 8.0, "MAX": 32.0 },
    { "NAME": "metallicReflect", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "coreGlow", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "coreColor", "TYPE": "color", "DEFAULT": [0.0, 0.85, 1.0, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopT = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.6 + 0.4 * audioBass);

  float r = length(uv);
  float a = atan(uv.y, uv.x);

  float teeth1 = sin(a * gearTeeth + loopT * 2.0) * 0.025;
  float dGear1 = abs(r - (0.55 + teeth1)) - 0.04;

  float teeth2 = sin(a * (gearTeeth * 0.75) - loopT * 2.5) * 0.02;
  float dGear2 = abs(r - (0.38 + teeth2)) - 0.03;

  float dCore = r - (0.18 + beat * 0.04);

  vec3 norm = normalize(vec3(uv * 2.0, 0.5));
  vec3 light = normalize(vec3(cos(loopT), sin(loopT), 0.8));
  vec3 view = vec3(0.0, 0.0, 1.0);

  float diff = max(dot(norm, light), 0.0);
  float spec = pow(max(dot(reflect(-light, norm), view), 0.0), 24.0) * metallicReflect;

  vec3 col = vec3(0.02, 0.02, 0.03);
  if (dGear1 < 0.0 || dGear2 < 0.0) {
    col = vec3(0.25, 0.28, 0.32) * (diff + 0.3) + vec3(spec);
  }

  float coreIntensity = 0.008 / (max(abs(dCore), 0.002) * 8.0) * coreGlow * (1.2 + beat * 0.8);
  vec3 coreRGB = mix(coreColor.rgb, hsv2rgb(vec3(hueShift + 0.55, 0.85, 1.0)), 0.3);

  col += coreRGB * coreIntensity;
  float laserRing = smoothstep(0.015, 0.0, abs(r - 0.46));
  col += coreRGB * laserRing * 0.8;

  float spokes = step(0.92, cos(a * 8.0 + loopT));
  col += vec3(0.3) * spokes * step(r, 0.52) * step(0.2, r);

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
