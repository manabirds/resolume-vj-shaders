/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uModeN", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 12.0 },
    { "NAME": "uModeM", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 12.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.005, "MAX": 0.1 },
    { "NAME": "uAudioSub", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  float audio = pow(clamp(max(uAudioSub, audioBass), 0.0, 1.0), 2.5);

  vec2 p = uv * (uScale * 3.14159265);
  float a = cos(t);
  float b = sin(t);
  float n = floor(uModeN);
  float m = floor(uModeM);

  float f = a * sin(n * p.x) * sin(m * p.y) + b * sin(m * p.x) * sin(n * p.y);

  float dfdx = a * n * cos(n * p.x) * sin(m * p.y) + b * m * cos(m * p.x) * sin(n * p.y);
  float dfdy = a * m * sin(n * p.x) * cos(m * p.y) + b * n * sin(m * p.x) * cos(n * p.y);
  vec2 grad = vec2(dfdx, dfdy);

  float d = abs(f) / max(length(grad), 0.0001);
  float width = uLineWidth * (1.0 + audio * 1.5);
  float line = smoothstep(width, 0.0, d);
  float glow = exp(-d * (35.0 / (width * 30.0 + 1.0))) * 0.7;

  vec3 colCyan = vec3(0.0, 0.95, 1.0);
  vec3 colAmber = vec3(1.0, 0.45, 0.1);
  vec3 resonanceCol = mix(colCyan, colAmber, 0.5 + 0.5 * sin(t + length(uv) * 4.0 + hueShift * 6.28318));

  vec3 col = resonanceCol * (line * 1.5 + glow);
  col += vec3(0.9, 0.95, 1.0) * pow(line, 3.0);

  float luma = max(col.r, max(col.g, col.b));
  col = mix(vec3(0.0), col, smoothstep(0.02, 0.08, luma));

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
