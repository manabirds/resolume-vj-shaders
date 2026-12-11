/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "gridScale", "TYPE": "float", "DEFAULT": 16.0, "MIN": 6.0, "MAX": 32.0 },
    { "NAME": "waveHeight", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "edgeWidth", "TYPE": "float", "DEFAULT": 0.08, "MIN": 0.02, "MAX": 0.2 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [1.0, 0.15, 0.65, 1.0] }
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
  float beatHop = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  vec2 iso = vec2(uv.x * 1.7320508 - uv.y, uv.x * 1.7320508 + uv.y) * gridScale * 0.5;
  vec2 cellId = floor(iso);
  vec2 f = fract(iso);

  vec2 waveCoord = cellId / gridScale;
  float wave = sin(length(waveCoord) * 6.0 - tLoop) * cos(atan(waveCoord.y, waveCoord.x) * 3.0 + tLoop * 0.5);
  wave += beatHop * 0.6;

  float d1 = abs(f.x - f.y);
  float d2 = min(f.x, min(1.0 - f.x, min(f.y, 1.0 - f.y)));
  float edge = smoothstep(edgeWidth, 0.0, min(d1, d2));

  vec3 faceShade = vec3(0.12, 0.14, 0.18);
  if (f.x > f.y && (f.x + f.y) < 1.0) {
    faceShade = vec3(0.42, 0.46, 0.52); // Top
  } else if (f.x < f.y) {
    faceShade = vec3(0.22, 0.25, 0.30); // Left
  } else {
    faceShade = vec3(0.08, 0.09, 0.12); // Right
  }

  float hColor = fract(hueShift + length(waveCoord) * 0.3 + loopProgress);
  vec3 neonCol = mix(primaryColor.rgb, accentColor.rgb, 0.5 + 0.5 * sin(wave * waveHeight * 3.14159));
  neonCol = mix(neonCol, hsv2rgb(vec3(hColor, 0.8, 1.0)), 0.35);

  vec3 col = faceShade * (0.8 + 0.4 * wave);
  col += edge * neonCol * 1.6 * glowIntensity;

  float depthFade = smoothstep(1.3, 0.3, length(uv));
  col *= depthFade;
  col = mix(vec3(0.01, 0.015, 0.025), col, depthFade);

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
