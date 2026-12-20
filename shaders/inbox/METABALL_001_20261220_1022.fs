/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Glossy liquid-chrome metaballs with neon rim lighting.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uBlobCount", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 10.0 }, { "NAME": "uSmoothness", "TYPE": "float", "DEFAULT": 0.14, "MIN": 0.05, "MAX": 0.35 }, { "NAME": "uChromeContrast", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  float low = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  float phi = 0.0;
  for (int i = 0; i < 10; i++) {
    if (float(i) < uBlobCount) {
      float fi = float(i);
      vec2 center = vec2(sin(t * 0.7 + fi * 1.2), cos(t * 0.5 + fi * 0.9)) * 0.3;
      float r2 = 0.05 * (1.0 + low);
      vec2 d = uv - center;
      phi += r2 / (dot(d, d) + 0.01);
    }
  }
  float blob = smoothstep(1.0 - uSmoothness, 1.0 + uSmoothness, phi);
  vec3 col = mix(vec3(0.0), vec3(0.0, 0.8, 1.0) * uChromeContrast, blob);
  gl_FragColor = vec4(col, 1.0);
}
