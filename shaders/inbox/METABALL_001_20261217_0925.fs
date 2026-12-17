/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uBlobCount", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 10.0 },
    { "NAME": "uSmoothness", "TYPE": "float", "DEFAULT": 0.14, "MIN": 0.05, "MAX": 0.35 },
    { "NAME": "uChromeContrast", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 studioEnv(vec3 r, float hue) {
  vec3 a = vec3(0.5, 0.5, 0.5);
  vec3 b = vec3(0.5, 0.5, 0.5);
  vec3 c = vec3(1.0, 1.0, 1.0);
  vec3 d = vec3(0.0, 0.33, 0.67) + hue;
  return a + b * cos(6.2831853 * (c * (r.y * 0.5 + 0.5) + d));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProg = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = loopProg * 6.2831853;

  float audioBoost = pow(clamp(uAudioLow + audioBass, 0.0, 1.0), 2.5) * 0.08;
  float pot = 0.0;
  vec2 grad = vec2(0.0);
  int nBlobs = int(uBlobCount + 0.5);

  for (int i = 0; i < 10; i++) {
    if (i >= nBlobs) break;
    float fi = float(i);
    float phaseOff = fi * 6.2831853 / float(nBlobs);
    vec2 center = vec2(sin(t + phaseOff) * 0.35, cos(t * 1.5 + phaseOff * 2.0) * 0.28);
    vec2 d = uv - center;
    float r2 = dot(d, d) + 0.003;
    float rad = 0.045 + 0.015 * sin(t + fi) + audioBoost;
    float contrib = rad / r2;
    pot += contrib;
    grad -= (2.0 * rad / (r2 * r2)) * d;
  }

  float mask = smoothstep(1.0 - uSmoothness, 1.0 + uSmoothness, pot);
  vec3 col = vec3(0.02, 0.02, 0.03);

  if (mask > 0.01) {
    vec3 N = normalize(vec3(grad * 0.1, 1.0));
    vec3 V = vec3(0.0, 0.0, 1.0);
    vec3 R = reflect(-V, N);
    vec3 chrome = studioEnv(R, hueShift);
    chrome = pow(chrome, vec3(uChromeContrast));
    float rim = pow(1.0 - max(dot(N, V), 0.0), 3.0);
    vec3 neonRim = vec3(0.0, 0.9, 1.0) * rim * (1.5 + audioBoost * 4.0);
    col = mix(col, chrome + neonRim, mask);
  }

  col = col / (1.0 + col * 0.5);
  gl_FragColor = vec4(col, 1.0);
}
