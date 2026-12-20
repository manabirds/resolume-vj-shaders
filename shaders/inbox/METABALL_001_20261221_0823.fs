/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Liquid Chrome Metaballs with Neon Rim Lighting",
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
  vec3 d = vec3(0.0, 0.33, 0.67);
  return a + b * cos(6.28318 * (c * t + d));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  float kick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  float radiusBoost = 1.0 + kick * 0.45;

  float phi = 0.0;
  vec2 grad = vec2(0.0);
  int maxB = int(uBlobCount + 0.5);

  for (int i = 0; i < 10; i++) {
    if (i >= maxB) break;
    float fi = float(i);
    float pOffset = fi * 1.2566;
    vec2 center = vec2(
      sin(t + pOffset) * 0.38 + cos(t * 0.5 + fi) * 0.15,
      cos(t * 1.3 + pOffset * 0.7) * 0.32 + sin(t * 0.7 + fi) * 0.12
    );
    float r = (0.12 + 0.03 * sin(fi * 2.0)) * radiusBoost;
    vec2 d = uv - center;
    float d2 = dot(d, d) + 0.0001;
    float r2 = r * r;
    float p = r2 / d2;
    phi += p;
    grad -= (2.0 * r2 / (d2 * d2)) * d;
  }

  float edge = smoothstep(1.0 - uSmoothness, 1.0 + uSmoothness, phi);
  vec3 col = vec3(0.015, 0.01, 0.025);

  if (edge > 0.001) {
    vec3 N = normalize(vec3(grad * 0.035, 1.0));
    vec3 V = vec3(0.0, 0.0, 1.0);
    vec3 R = reflect(-V, N);
    float rim = pow(1.0 - max(dot(N, V), 0.0), 2.2);
    float spec = pow(max(dot(R, normalize(vec3(0.4, 0.7, 0.6))), 0.0), 24.0);
    
    vec3 chrome = palette(R.y * 1.5 + R.x * 0.8 + 0.2);
    chrome = pow(chrome, vec3(uChromeContrast));
    vec3 neonRim = mix(vec3(0.0, 0.9, 1.0), vec3(1.0, 0.1, 0.8), sin(R.x * 2.0 + t) * 0.5 + 0.5);
    
    vec3 blobCol = chrome + neonRim * rim * (2.0 + kick * 3.0) + vec3(spec * 1.8);
    col = mix(col, blobCol, edge);
  }

  gl_FragColor = vec4(col, 1.0);
}
