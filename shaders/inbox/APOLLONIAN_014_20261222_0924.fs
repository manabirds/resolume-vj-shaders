/*{ "ISFVSN": "2.0", "CREDIT": "VJ Shader", "CATEGORIES": [ "Apollonian" ], "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.5 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uFoldOffset", "TYPE": "float", "DEFAULT": 0.0, "MIN": -0.5, "MAX": 0.5 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.004, "MAX": 0.04 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  vec2 p = uv * uScale;
  float s = 1.0;
  for (int i = 0; i < 6; i++) {
    p = abs(p - floor(p + 0.5 + uFoldOffset));
    float dotp = max(dot(p, p), 0.0001);
    p /= dotp;
    s *= 1.0 / dotp;
  }
  float d = length(p) / s;
  float audioVal = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  float luma = smoothstep(uGlow + audioVal * 0.01, 0.0, abs(d - 0.1));
  vec3 col = vec3(0.0, 0.8, 1.0) * luma + vec3(1.0, 0.8, 0.2) * smoothstep(0.005, 0.0, d);
  col = max(col - 0.05, 0.0);
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
