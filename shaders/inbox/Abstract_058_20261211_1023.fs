/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "swirlDensity", "TYPE": "float", "DEFAULT": 3.2, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "warpStrength", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "contrast", "TYPE": "float", "DEFAULT": 1.25, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.95, 0.1, 0.65, 1.0] },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [0.0, 1.0, 0.85, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * speed, 8.0) / 8.0;
  float tLoop = loopProgress * 6.2831853;
  vec2 tCircle = vec2(cos(tLoop), sin(tLoop));

  float r = length(uv) + 0.001;
  float a = atan(uv.y, uv.x);

  float beatBoost = (0.3 + 0.7 * audioBass) * pow(0.5 + 0.5 * cos(phase * 6.2831853), 3.0);
  float spiral = a * swirlDensity + (2.0 / (r + 0.15)) + tLoop;

  vec2 q = vec2(
    sin(spiral + tCircle.x * 1.5) * warpStrength,
    cos(spiral * 1.3 - tCircle.y * 1.5) * warpStrength
  );

  vec2 p = uv * 3.0 + q;
  float f1 = sin(p.x * 2.1 + tCircle.y) * cos(p.y * 1.9 + tCircle.x);
  float f2 = sin(p.y * 3.2 - tCircle.x * 2.0 + f1 * 2.0);
  float field = 0.5 + 0.5 * sin(f1 * 4.0 + f2 * 3.0 + tLoop + beatBoost * 1.5);

  float ribbons = pow(field, 2.2) * (1.0 + beatBoost * 0.5);
  float core = smoothstep(0.8, 0.0, r) * 0.3;

  vec3 baseTone = mix(primaryColor.rgb, accentColor.rgb, 0.5 + 0.5 * sin(spiral * 0.5 + tLoop));
  vec3 rainbow = hsv2rgb(vec3(fract(hueShift + field * 0.8 + loopProgress), 0.85, 1.0));
  vec3 finalMix = mix(baseTone, rainbow, 0.65);

  vec3 col = finalMix * ribbons * glowIntensity;
  col += pow(field, 6.0) * vec3(1.0, 0.95, 0.8) * 1.1;
  col += core * accentColor.rgb;

  col = (col - 0.5) * contrast + 0.5;
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
