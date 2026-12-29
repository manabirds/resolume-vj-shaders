/*{ "ISFVSN": "2.0", "CATEGORIES": [ "LISSAJOUS" ], "CREDIT": "Expert VJ", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Lissajous Parametric Curve with Afterglow Trail Overlay", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uFreqA", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 7.0 }, { "NAME": "uFreqB", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.008, "MIN": 0.002, "MAX": 0.025 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
precision mediump float;
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed * 0.3, 8.0) / 8.0 * 6.28318;
  vec3 col = vec3(0.0);
  float audioMod = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
  for(int i=0; i<48; i++) {
    float fi = float(i) / 48.0;
    float pt = t - fi * 1.5;
    vec2 curve = vec2(sin(uFreqA * pt + 1.57), sin(uFreqB * pt)) * 0.4;
    float d = length(uv - curve);
    float intensity = (uGlow + audioMod * 0.005) / (d + 0.002);
    col += vec3(0.0, 1.0, 0.8) * intensity * (1.0 - fi);
  }
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);
  col = (1.0 - exp(-col * 1.3));
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
