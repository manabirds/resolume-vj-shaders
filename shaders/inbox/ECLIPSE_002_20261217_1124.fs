/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uRadius", "TYPE": "float", "DEFAULT": 0.28, "MIN": 0.1, "MAX": 0.5 },
    { "NAME": "uSwirl", "TYPE": "float", "DEFAULT": 1.8, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uCorona", "TYPE": "float", "DEFAULT": 7.5, "MIN": 2.0, "MAX": 20.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float hash(float n) { return fract(sin(n) * 43758.5453123); }

float noise1(float x) {
  float i = floor(x); float f = fract(x);
  return mix(hash(i), hash(i + 1.0), f * f * (3.0 - 2.0 * f));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float theta = atan(uv.y, uv.x);

  float tLoop = fract(TIME * uSpeed / 8.0) * 6.2831853;
  float bass = pow(clamp(max(uAudioLow, audioBass), 0.0, 1.0), 2.5);

  float swirlTheta = theta + uSwirl / max(r, 0.04) - tLoop;
  float filaments = noise1(swirlTheta * 3.0) * 0.5 + noise1(swirlTheta * 7.0 + r * 10.0) * 0.5;

  float horizonMask = smoothstep(uRadius, uRadius + 0.02, r);
  float diskFalloff = exp(-abs(r - uRadius) * uCorona / (1.0 + bass * 0.6));

  vec3 plasmaCol = mix(vec3(0.05, 0.7, 1.0), vec3(1.0, 0.7, 0.2), sin(swirlTheta) * 0.5 + 0.5);
  vec3 col = plasmaCol * (diskFalloff * 2.5 + filaments * diskFalloff * 1.8) * horizonMask;
  col += vec3(0.9, 0.95, 1.0) * exp(-abs(r - uRadius) * 40.0) * horizonMask * (1.2 + bass);

  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
