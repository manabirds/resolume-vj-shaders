/*{ "ISFVSN": "2.0", "CREDIT": "VJ Shader", "CATEGORIES": [ "Lissajous" ], "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uFreqA", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 7.0 }, { "NAME": "uFreqB", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.008, "MIN": 0.002, "MAX": 0.025 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  vec3 col = vec3(0.0);
  float mid = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
  for (int i = 0; i < 48; i++) {
    float ft = float(i) / 48.0 * 6.2831853 + t;
    vec2 curve = vec2(sin(uFreqA * ft), sin(uFreqB * ft + 1.57)) * 0.4;
    float d = length(uv - curve);
    float trail = smoothstep(uGlow + mid * 0.005, 0.0, d);
    col += vec3(0.0, 1.0, 0.8) * trail * (1.0 - float(i)/48.0);
  }
  col = max(col - 0.05, 0.0);
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
