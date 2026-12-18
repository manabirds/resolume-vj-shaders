/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uModeN", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 12.0 },
    { "NAME": "uModeM", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 12.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.005, "MAX": 0.1 },
    { "NAME": "uAudioSub", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.1, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 hsl2rgb(float h, float s, float l) {
  vec3 rgb = clamp(abs(mod(h * 6.0 + vec3(0.0, 4.0, 2.0), 6.0) - 3.0) - 1.0, 0.0, 1.0);
  return l + s * (rgb - 0.5) * (1.0 - abs(2.0 * l - 1.0));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float audioKick = pow(clamp(uAudioSub + audioBass * 0.7, 0.0, 1.0), 2.5);
  float tLoop = mod(TIME * uSpeed * 0.125, 1.0) * 6.2831853;

  vec2 p = uv * uScale * 3.14159265;
  float a = cos(tLoop) + audioKick * 0.4;
  float b = sin(tLoop);

  float n = uModeN;
  float m = uModeM;
  float f = a * sin(n * p.x) * sin(m * p.y) + b * sin(m * p.x) * sin(n * p.y);

  vec2 grad = vec2(dFdx(f), dFdy(f));
  float dist = abs(f) / max(length(grad), 0.0001);
  float line = smoothstep(uLineWidth * 30.0, 0.0, dist);
  line += exp(-dist * (1.0 / uLineWidth)) * 0.8;

  vec3 col = hsl2rgb(fract(hueShift + length(uv) * 0.5), 0.9, 0.6) * line;
  col *= smoothstep(0.02, 0.08, max(col.r, max(col.g, col.b)));

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), alpha);
}
