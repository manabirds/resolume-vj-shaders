/*{ "ISFVSN": "2.0", "CREDIT": "VJ Shader", "CATEGORIES": [ "Moire" ], "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 28.0, "MIN": 5.0, "MAX": 80.0 }, { "NAME": "uOffset", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uSharpness", "TYPE": "float", "DEFAULT": 12.0, "MIN": 2.0, "MAX": 30.0 }, { "NAME": "uAudioFFT", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  float r = length(uv);
  float wave = sin(r * uDensity - t * 3.1415);
  float grid = sin((uv.x * cos(t) - uv.y * sin(t)) * uDensity);
  float moire = abs(wave * grid);
  float fft = pow(clamp(uAudioFFT, 0.0, 1.0), 2.5);
  float luma = exp(-moire * uSharpness) * (1.0 + fft * 2.0);
  vec3 col = vec3(0.0, 1.0, 0.7) * luma;
  col = max(col - 0.05, 0.0);
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
