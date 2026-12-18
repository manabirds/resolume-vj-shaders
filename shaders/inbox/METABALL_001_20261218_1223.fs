/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uBlobCount", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 10.0 },
    { "NAME": "uSmoothness", "TYPE": "float", "DEFAULT": 0.14, "MIN": 0.05, "MAX": 0.35 },
    { "NAME": "uChromeContrast", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 palette(float t) {
  vec3 a = vec3(0.5, 0.5, 0.5);
  vec3 b = vec3(0.5, 0.5, 0.5);
  vec3 c = vec3(1.0, 1.0, 1.0);
  vec3 d = vec3(0.0, 0.33, 0.67) + hueShift;
  return a + b * cos(6.28318 * (c * t + d));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  float audio = pow(clamp(max(uAudioLow, audioBass), 0.0, 1.0), 2.5);

  float pot = 0.0;
  vec2 grad = vec2(0.0);
  int count = int(clamp(uBlobCount, 3.0, 10.0));

  for(int i = 0; i < 10; i++) {
    if(i >= count) break;
    float fi = float(i);
    float ang = t * (0.4 + 0.15 * fi) + fi * 1.256;
    float rad = 0.25 + 0.12 * sin(t * 0.7 + fi * 2.0);
    vec2 c = vec2(cos(ang), sin(ang)) * rad;
    vec2 d = uv - c;
    float r2 = 0.02 + 0.01 * sin(fi * 3.1) + audio * 0.02;
    float denom = dot(d, d) + uSmoothness * 0.05;
    float pVal = r2 / denom;
    pot += pVal;
    grad -= (2.0 * r2 / (denom * denom)) * d;
  }

  float threshold = 0.65;
  float edge = smoothstep(threshold - 0.08, threshold + 0.08, pot);

  vec3 normal = normalize(vec3(grad, 1.2));
  vec3 eye = vec3(0.0, 0.0, 1.0);
  vec3 ref = reflect(-eye, normal);

  float fresnel = pow(1.0 - max(dot(normal, eye), 0.0), 3.0);
  vec3 chrome = palette(ref.x * 0.5 + ref.y * 0.5 + t * 0.1);
  chrome = pow(chrome, vec3(uChromeContrast));

  vec3 rimCol = mix(vec3(0.0, 0.9, 1.0), vec3(1.0, 0.1, 0.7), 0.5 + 0.5 * sin(t));
  vec3 col = chrome * edge + rimCol * (fresnel * edge * (1.8 + audio * 2.0));
  col += vec3(0.02) * (1.0 - edge);

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
