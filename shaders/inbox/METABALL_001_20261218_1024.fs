/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uBlobCount", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 10.0 },
    { "NAME": "uSmoothness", "TYPE": "float", "DEFAULT": 0.14, "MIN": 0.05, "MAX": 0.35 },
    { "NAME": "uChromeContrast", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 palette(float t) {
  vec3 a = vec3(0.5, 0.5, 0.5);
  vec3 b = vec3(0.5, 0.5, 0.5);
  vec3 c = vec3(1.0, 1.0, 1.0);
  vec3 d = vec3(0.1, 0.5, 0.8);
  return a + b * cos(6.2831853 * (c * t + d));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  float bassBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);

  float pot = 0.0;
  vec2 grad = vec2(0.0);
  int count = int(uBlobCount + 0.5);

  for(int i = 0; i < 10; i++) {
    if (i >= count) break;
    float fi = float(i);
    float angle = t + fi * (6.2831853 / float(count));
    float radiusPath = 0.35 + 0.15 * sin(t * 1.5 + fi * 2.0);
    vec2 center = vec2(cos(angle), sin(angle * 1.3)) * radiusPath;
    vec2 d = uv - center;
    float r2 = 0.045 * (1.0 + bassBoost * 0.45);
    float distSq = dot(d, d) + 0.0006;
    float val = r2 / distSq;
    pot += val;
    grad += -2.0 * d * (r2 / (distSq * distSq));
  }

  float threshold = 1.0 / uSmoothness;
  float field = pot - threshold;
  vec3 col = vec3(0.02, 0.02, 0.04);

  if (field > -1.5) {
    vec3 N = normalize(vec3(grad, 1.8));
    vec3 I = normalize(vec3(uv, -1.0));
    vec3 R = reflect(I, N);

    float chrome = pow(0.5 + 0.5 * dot(R, vec3(0.0, 1.0, 0.4)), uChromeContrast * 3.0);
    vec3 env = palette(R.z * 1.5 + chrome);
    float rim = pow(1.0 - max(dot(-I, N), 0.0), 3.0);
    vec3 rimCol = vec3(0.0, 0.9, 1.0) * rim * (1.5 + bassBoost * 1.8);

    float mask = smoothstep(-0.2, 0.2, field);
    col = mix(col, env * chrome + rimCol, mask);
  }

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
