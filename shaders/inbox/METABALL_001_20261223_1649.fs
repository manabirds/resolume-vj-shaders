/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Liquid chrome metaballs with analytical normals",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uBlobCount", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 10.0 },
    { "NAME": "uSmoothness", "TYPE": "float", "DEFAULT": 0.14, "MIN": 0.05, "MAX": 0.35 },
    { "NAME": "uChromeContrast", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);

  float pot = 0.0;
  vec2 grad = vec2(0.0);
  float kick = shapeAudio(uAudioLow) * 0.12;
  int maxBlobs = int(clamp(uBlobCount, 3.0, 10.0) + 0.5);

  for (int i = 0; i < 10; i++) {
    if (i >= maxBlobs) break;
    float fi = float(i);
    float pPhase = fi * 1.2566;
    vec2 bPos = vec2(sin(t + pPhase), cos(t * 0.8 + pPhase * 1.5)) * 0.38;
    vec2 d = uv - bPos;
    float d2 = dot(d, d) + 0.003;
    float r2 = (0.022 + kick * 0.015);
    float pVal = r2 / d2;
    pot += pVal;
    grad -= (2.0 * r2 / (d2 * d2)) * d;
  }

  vec3 col = vec3(0.015, 0.02, 0.04);
  float iso = pot - 1.0;
  if (iso > -uSmoothness) {
    vec3 N = normalize(vec3(grad * 0.04, 1.0));
    vec3 ref = reflect(vec3(0.0, 0.0, -1.0), N);
    vec3 studio = 0.5 + 0.5 * cos(ref.y * 6.28 + vec3(0.0, 1.2, 2.5));
    float fres = pow(1.0 - max(dot(N, vec3(0.0, 0.0, 1.0)), 0.0), 2.5);
    vec3 neonRim = vec3(0.1, 0.9, 1.0) * fres * 2.0 + vec3(0.9, 0.2, 1.0) * pow(fres, 4.0) * 1.5;
    float alphaMask = smoothstep(-uSmoothness, 0.0, iso);
    vec3 chrome = pow(studio, vec3(uChromeContrast)) * 1.3 + neonRim;
    col = mix(col, chrome, alphaMask);
  }

  col = col / (col + vec3(0.85));
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
